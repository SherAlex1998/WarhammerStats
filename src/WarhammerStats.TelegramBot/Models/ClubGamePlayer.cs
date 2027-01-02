namespace WarhammerStats.TelegramBot.Models;

public sealed record ClubGamePlayer
{
    public required string Name { get; init; }
    public int? Side { get; init; }
    public string? FactionName { get; init; }
}
