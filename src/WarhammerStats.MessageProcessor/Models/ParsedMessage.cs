namespace WarhammerStats.MessageProcessor.Models;

public sealed record ParsedMessage
{
    public List<ParsedRegistration>? Registrations { get; init; }

    public List<Registration> ToRegistrations()
    {
        var result = new List<Registration>();
        foreach (var registration in Registrations ?? [])
        {
            result.Add(new Registration
            {
                Table = registration.Table,
                System = registration.System,
                Points = registration.Points,
                Players = ToPlayers(registration.Players ?? []),
            });
        }
        return result;
    }

    private static List<Player> ToPlayers(List<ParsedPlayer> parsedPlayers)
    {
        var players = new List<Player>();
        foreach (var parsedPlayer in parsedPlayers)
        {
            players.Add(new Player
            {
                Name = parsedPlayer.Name,
                Faction = parsedPlayer.Faction,
                Side = parsedPlayer.Side,
            });
        }
        return players;
    }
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
