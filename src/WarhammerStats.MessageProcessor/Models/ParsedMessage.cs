namespace WarhammerStats.MessageProcessor.Models;

public sealed record ParsedMessage
{
    public List<ParsedRegistration>? Registrations { get; init; }
}

public sealed record ParsedRegistration
{
    public int? Table { get; init; }
    public string? System { get; init; }
    public int? Points { get; init; }
    public List<ParsedPlayer>? Players { get; init; }
}

public sealed record ParsedPlayer
{
    public required string Name { get; init; }

    public string? FactionQuote { get; init; }

    public string? Faction { get; init; }
    public int? Side { get; init; }
}
