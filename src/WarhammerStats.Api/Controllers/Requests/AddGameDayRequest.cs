namespace WarhammerStats.Api.Controllers.Requests;

public sealed record AddGameDayRequest
{
    public required DateOnly Date { get; init; }
}
