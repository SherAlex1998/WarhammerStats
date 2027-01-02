namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record MatchupResponse
{
    public required string FirstFactionId { get; init; }
    public required string SecondFactionId { get; init; }
    public required int GameCount { get; init; }
}
