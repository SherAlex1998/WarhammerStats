namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record GameDayCountResponse
{
    public required DateOnly Date { get; init; }
    public required int GameCount { get; init; }
}
