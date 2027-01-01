namespace WarhammerStats.Api.Controllers.Responses;

public sealed record UpcomingRegistrationsResponse
{
    public required List<GameResponse> Accepted { get; init; }
    public required List<GameResponse> NeedsReview { get; init; }
}
