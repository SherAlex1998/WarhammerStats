namespace WarhammerStats.Database.ReferenceData;

public sealed class FactionAliasEntity
{
    public int Id { get; set; }
    public string FactionId { get; set; } = "";
    public string Alias { get; set; } = "";
}
