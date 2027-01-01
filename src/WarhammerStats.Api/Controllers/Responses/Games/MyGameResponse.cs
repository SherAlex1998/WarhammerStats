namespace WarhammerStats.Api.Controllers.Responses.Games;

public sealed record MyGameResponse
{
    public required GameResponse Game { get; init; }
    public required bool IsDayCancelled { get; init; }
    public required string? CancelReason { get; init; }
}
