namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record FactionCountResponse
{
    public required string FactionId { get; init; }
    public required int PlayerCount { get; init; }
    public required int GameCount { get; init; }
}
