namespace Messages.Transcripcion.In;

/// <summary>Lines to add to the campaign's transcription, in the order they were said.</summary>
public class AddTranscriptLinesRequest
{
    public List<TranscriptLineInput> Lineas { get; set; } = [];
}

public class TranscriptLineInput
{
    /// <summary>When it was said; absent = now.</summary>
    public DateTime? En { get; set; }
    /// <summary><c>voz</c> or <c>nota</c>.</summary>
    public string Tipo { get; set; } = "";
    public string? Quien { get; set; }
    public string? Etiqueta { get; set; }
    public string Texto { get; set; } = "";
    /// <summary>Optional key (the call and the line): a line whose key the campaign already has is skipped.</summary>
    public string? Clave { get; set; }
}

/// <summary>New state of a note: <c>pendiente</c>, <c>bitacora</c> or <c>descartada</c>.</summary>
public class UpdateTranscriptLineRequest
{
    public string Estado { get; set; } = "";
}
