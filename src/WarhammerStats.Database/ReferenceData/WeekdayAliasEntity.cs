namespace WarhammerStats.Database.ReferenceData;

public sealed class WeekdayAliasEntity
{
    public int Id { get; set; }
    public string WeekdayId { get; set; } = "";
    public string Alias { get; set; } = "";
}
