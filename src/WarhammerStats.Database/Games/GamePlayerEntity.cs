namespace WarhammerStats.Database.Games;

public sealed class GamePlayerEntity
{
    public long Id { get; set; }
    public long GameId { get; set; }
    public long? AccountId { get; set; }

    public string Name { get; set; } = "";

    public int? Side { get; set; }

    public string? FactionId { get; set; }

    public string? FactionQuote { get; set; }
}
