using Infrastructure.Data;
using Messages.Database.Entities;
using Messages.Transcripcion.In;
using Messages.Transcripcion.Out;
using Microsoft.EntityFrameworkCore;

namespace Services.Transcripcion;

public interface ITranscripcionService
{
    /// <summary>The lines after <paramref name="despuesDe"/> (an id), oldest first; without it, the last <see cref="TranscripcionService.MaxListadas"/>.</summary>
    Task<List<TranscriptLineResponse>> ListAsync(long campaignId, long userId, long? despuesDe);
    Task<AddTranscriptLinesResponse> AddAsync(long campaignId, AddTranscriptLinesRequest request, long userId);
    Task<TranscriptLineResponse> SetEstadoAsync(long campaignId, long lineId, UpdateTranscriptLineRequest request, long userId);
    /// <summary>Deletes every line of the campaign; returns how many.</summary>
    Task<int> ClearAsync(long campaignId, long userId);
}

/// <summary>
/// «Transcripción» of the GM screen: the lines heard on the call where the session is recorded and the notes taken from them,
/// sent from outside the app while the table plays. GM only, like the screen itself.
/// </summary>
public class TranscripcionService(CosmereContext db) : ITranscripcionService
{
    public const int MaxListadas = 3000;
    public const int MaxPorEnvio = 500;
    public const int MaxTexto = 4000;

    private static readonly string[] Tipos = ["voz", "nota"];
    private static readonly string[] EstadosNota = ["pendiente", "bitacora", "descartada"];

    public async Task<List<TranscriptLineResponse>> ListAsync(long campaignId, long userId, long? despuesDe)
    {
        await EnsureGmAsync(campaignId, userId);

        var q = db.SessionTranscriptLines.AsNoTracking().Where(l => l.CampaignId == campaignId);
        if (despuesDe is { } id)
            return await q.Where(l => l.Id > id).OrderBy(l => l.Id).Take(MaxListadas).Select(Map).ToListAsync();

        var ultimas = await q.OrderByDescending(l => l.Id).Take(MaxListadas).Select(Map).ToListAsync();
        ultimas.Reverse();
        return ultimas;
    }

    public async Task<AddTranscriptLinesResponse> AddAsync(long campaignId, AddTranscriptLinesRequest request, long userId)
    {
        await EnsureGmAsync(campaignId, userId);

        if (request.Lineas.Count == 0) return new AddTranscriptLinesResponse();
        if (request.Lineas.Count > MaxPorEnvio)
            throw new ArgumentException($"At most {MaxPorEnvio} lines per request.");

        var nuevas = new List<SessionTranscriptLineEntity>();
        foreach (var l in request.Lineas)
        {
            var tipo = l.Tipo.Trim().ToLowerInvariant();
            if (!Tipos.Contains(tipo)) throw new ArgumentException("Tipo must be «voz» or «nota».");
            var texto = l.Texto.Trim();
            if (texto.Length == 0) throw new ArgumentException("A line needs a text.");
            nuevas.Add(new SessionTranscriptLineEntity
            {
                CampaignId = campaignId,
                En = (l.En ?? DateTime.UtcNow).ToUniversalTime(),
                Tipo = tipo,
                Quien = Corta(l.Quien, 80),
                Etiqueta = Corta(l.Etiqueta, 40),
                Texto = Corta(texto, MaxTexto),
                Estado = tipo == "nota" ? "pendiente" : "",
                Clave = string.IsNullOrWhiteSpace(l.Clave) ? null : Corta(l.Clave, 120),
            });
        }

        // A key already stored, or repeated in this same request, adds nothing: resending a stretch of the call is harmless
        var claves = nuevas.Where(n => n.Clave is not null).Select(n => n.Clave!).Distinct().ToList();
        var guardadas = claves.Count == 0
            ? []
            : (await db.SessionTranscriptLines
                .Where(x => x.CampaignId == campaignId && x.Clave != null && claves.Contains(x.Clave))
                .Select(x => x.Clave!)
                .ToListAsync()).ToHashSet();
        var vistas = new HashSet<string>(guardadas);
        var aGuardar = nuevas.Where(n => n.Clave is null || vistas.Add(n.Clave)).ToList();

        db.SessionTranscriptLines.AddRange(aGuardar);
        await db.SaveChangesAsync();
        return new AddTranscriptLinesResponse { Anadidas = aGuardar.Count, Repetidas = nuevas.Count - aGuardar.Count };
    }

    public async Task<TranscriptLineResponse> SetEstadoAsync(long campaignId, long lineId, UpdateTranscriptLineRequest request, long userId)
    {
        await EnsureGmAsync(campaignId, userId);

        var estado = request.Estado.Trim().ToLowerInvariant();
        if (!EstadosNota.Contains(estado)) throw new ArgumentException("Estado must be «pendiente», «bitacora» or «descartada».");
        var linea = await db.SessionTranscriptLines.FirstOrDefaultAsync(l => l.Id == lineId && l.CampaignId == campaignId)
            ?? throw new KeyNotFoundException("Line not found.");
        if (linea.Tipo != "nota") throw new ArgumentException("Only a note has a state.");

        linea.Estado = estado;
        await db.SaveChangesAsync();
        return MapFn(linea);
    }

    public async Task<int> ClearAsync(long campaignId, long userId)
    {
        await EnsureGmAsync(campaignId, userId);
        return await db.SessionTranscriptLines.Where(l => l.CampaignId == campaignId).ExecuteDeleteAsync();
    }

    private static string Corta(string? s, int max)
    {
        var t = (s ?? "").Trim();
        return t.Length > max ? t[..max] : t;
    }

    private static readonly System.Linq.Expressions.Expression<Func<SessionTranscriptLineEntity, TranscriptLineResponse>> Map = l => new TranscriptLineResponse
    {
        Id = l.Id,
        En = l.En,
        Tipo = l.Tipo,
        Quien = l.Quien,
        Etiqueta = l.Etiqueta,
        Texto = l.Texto,
        Estado = l.Estado,
    };
    private static readonly Func<SessionTranscriptLineEntity, TranscriptLineResponse> MapFn = Map.Compile();

    private async Task EnsureGmAsync(long campaignId, long userId)
    {
        var role = await db.CampaignMembers
            .Where(m => m.CampaignId == campaignId && m.UserId == userId)
            .Select(m => m.Role)
            .FirstOrDefaultAsync();

        if (role is null)
            throw new KeyNotFoundException("Campaign not found.");
        if (role != "gm")
            throw new UnauthorizedAccessException("Only the GM can perform this action.");
    }
}
