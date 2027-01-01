namespace WarhammerStats.Api.Controllers.Requests;

public sealed record JoinGameRequest
{
    public string? FactionId { get; init; }
    public PlayerRequest? Partner { get; init; }
}
