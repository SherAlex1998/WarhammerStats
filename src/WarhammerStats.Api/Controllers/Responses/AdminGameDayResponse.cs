namespace WarhammerStats.Api.Controllers.Responses;

public sealed record AdminGameDayResponse
{
    public required GameDayResponse Day { get; init; }
    public required int GameCount { get; init; }
}
