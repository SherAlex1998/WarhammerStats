namespace WarhammerStats.MessageProcessor.Models;

public sealed record ReferenceData
{
    public required List<Faction> Factions { get; init; }
    public required List<GameSystem> Systems { get; init; }
    public required List<GameWeekday> Weekdays { get; init; }
}

public sealed record Faction
{
    public required string Id { get; init; }
    public required string SystemId { get; init; }
    public required string Name { get; init; }
    public required string Group { get; init; }
    public string? Parent { get; init; }
    public required List<string> Aliases { get; init; }
}

public sealed record GameSystem
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required List<string> Aliases { get; init; }
}

public sealed record GameWeekday
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required List<string> Aliases { get; init; }
}
