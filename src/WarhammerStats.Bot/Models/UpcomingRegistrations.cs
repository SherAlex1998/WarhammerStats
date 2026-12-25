namespace WarhammerStats.Bot.Models;

public sealed record UpcomingRegistrations
{
    public required List<Registration> Accepted { get; init; }
    public required List<Registration> NeedsReview { get; init; }
}

public sealed record Registration
{
    public required DateOnly GameDate { get; init; }
    public int? TableNumber { get; init; }
    public string? SystemName { get; init; }
    public int? Points { get; init; }
    public required List<Player> Players { get; init; }
}

public sealed record Player
{
    public required string Name { get; init; }
    public int? Side { get; init; }
    public string? FactionName { get; init; }
}
