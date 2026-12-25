namespace WarhammerStats.MessageProcessor.Models;

public sealed record Player
{
    public required string Name { get; init; }
    public string? Faction { get; init; }
    public int? Side { get; init; }
}

public sealed record Registration
{
    public int? Table { get; init; }
    public string? System { get; init; }
    public int? Points { get; init; }
    public required List<Player> Players { get; init; }
}
