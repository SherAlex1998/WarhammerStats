using WarhammerStats.TelegramBot.Models;

namespace WarhammerStats.Bot.Models;

public sealed record UpcomingRegistrations
{
    public required List<ClubGame> Accepted { get; init; }
    public required List<ClubGame> NeedsReview { get; init; }
}
