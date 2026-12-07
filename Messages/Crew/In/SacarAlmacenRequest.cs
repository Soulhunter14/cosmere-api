namespace Messages.Crew.In;

/// <summary>
/// A character takes units of a lot out of the crew's store: they go to their inventory and leave the store together. The whole lot
/// closes; part of it stays open with the units left, and the units taken stay in the history as a closed lot of their own.
/// </summary>
public class SacarAlmacenRequest
{
    /// <summary>The character who takes it, and whose inventory it goes to.</summary>
    public long CharacterId { get; set; }
    /// <summary>Ledger text (the web writes it); at most 200 characters.</summary>
    public string Motivo { get; set; } = "";
    /// <summary>Units taken, 1..the lot's; null = the whole lot (what a web before this field sends).</summary>
    public int? Cantidad { get; set; }
    /// <summary>Id the web gave the closed lot of the units taken, when only part leaves; ignored if taken (the server makes one).</summary>
    public string? LoteNuevoId { get; set; }
}
