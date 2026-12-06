namespace Messages.Database.Entities;

/// <summary>
/// A line of the table's transcription (AddSessionTranscript): what was heard on the call where the session is recorded
/// (<c>voz</c>) or a note taken from it (<c>nota</c>), sent from outside the app while the session is played. Only the GM of the
/// campaign reads and writes them, in the «Transcripción» tab of the GM screen; deleted with the campaign.
/// </summary>
public class SessionTranscriptLineEntity
{
    public long Id { get; set; }
    public long CampaignId { get; set; }
    /// <summary>When it was said (UTC), as the call's transcript gives it.</summary>
    public DateTime En { get; set; }
    /// <summary><c>voz</c> (heard on the call) or <c>nota</c> (taken from what was heard).</summary>
    public required string Tipo { get; set; }
    /// <summary>Speaker label of a heard line, '' when unknown.</summary>
    public string Quien { get; set; } = "";
    /// <summary>Tag of a note («Pista», «PNJ»…), ''.</summary>
    public string Etiqueta { get; set; } = "";
    public required string Texto { get; set; }
    /// <summary>A note: <c>pendiente</c>, <c>bitacora</c> (the director took it to the log) or <c>descartada</c>. A heard line: ''.</summary>
    public string Estado { get; set; } = "";
    /// <summary>Key given by the sender (the call and the line), so sending the same line twice adds it once; <c>null</c> = none.</summary>
    public string? Clave { get; set; }
    public DateTime CreadaEn { get; set; } = DateTime.UtcNow;

    public CampaignEntity Campaign { get; set; } = null!;
}
