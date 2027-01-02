namespace WarhammerStats.TelegramBot.Models;

public sealed record ClubGame
{
    public required DateOnly GameDate { get; init; }
    public int? TableNumber { get; init; }
    public string? SystemName { get; init; }
    public int? Points { get; init; }
    public required List<ClubGamePlayer> Players { get; init; }
}
