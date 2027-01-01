namespace WarhammerStats.Database.ReferenceData;

public sealed class FactionEntity
{
    public string Id { get; set; } = "";
    public string SystemId { get; set; } = "";
    public string Name { get; set; } = "";

    public string Group { get; set; } = "";

    public string? ParentId { get; set; }

    public int SortOrder { get; set; }
}
