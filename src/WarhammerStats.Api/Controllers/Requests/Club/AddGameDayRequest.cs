namespace WarhammerStats.Api.Controllers.Requests.Club;

public sealed record AddGameDayRequest
{
    public required DateOnly Date { get; init; }
}
