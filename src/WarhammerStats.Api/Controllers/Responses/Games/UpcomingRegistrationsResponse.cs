namespace WarhammerStats.Api.Controllers.Responses.Games;

public sealed record UpcomingRegistrationsResponse
{
    public required List<GameResponse> Accepted { get; init; }
    public required List<GameResponse> NeedsReview { get; init; }
}
