namespace Messages.Transcripcion.Out;

public class TranscriptLineResponse
{
    public long Id { get; set; }
    public DateTime En { get; set; }
    public string Tipo { get; set; } = "";
    public string Quien { get; set; } = "";
    public string Etiqueta { get; set; } = "";
    public string Texto { get; set; } = "";
    public string Estado { get; set; } = "";
}

/// <summary>What a send added: how many lines were new and how many were skipped (their key was already there).</summary>
public class AddTranscriptLinesResponse
{
    public int Anadidas { get; set; }
    public int Repetidas { get; set; }
}
