namespace WarhammerStats.Database.ReferenceData;

public sealed class GameSystemEntity
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";

    public int SortOrder { get; set; }

    public bool HasTeams { get; set; }
    public bool HasPoints { get; set; }
}
