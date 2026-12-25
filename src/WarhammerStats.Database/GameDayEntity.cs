namespace WarhammerStats.Database;

public sealed class GameDayEntity
{
    public DateOnly Date { get; set; }

    public bool IsCancelled { get; set; }

    public string? Comment { get; set; }
}
