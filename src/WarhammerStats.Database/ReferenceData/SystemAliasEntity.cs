namespace WarhammerStats.Database.ReferenceData;

public sealed class SystemAliasEntity
{
    public int Id { get; set; }
    public string SystemId { get; set; } = "";
    public string Alias { get; set; } = "";
}
