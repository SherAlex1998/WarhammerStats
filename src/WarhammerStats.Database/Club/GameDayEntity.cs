namespace WarhammerStats.Database.Club;

public sealed class GameDayEntity
{
    public DateOnly Date { get; set; }

    public bool IsCancelled { get; set; }

    public string? Comment { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public bool IsBookingOpen { get; set; } = true;
}
