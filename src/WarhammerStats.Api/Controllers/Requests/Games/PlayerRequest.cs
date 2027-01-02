namespace WarhammerStats.Api.Controllers.Requests.Games;

public sealed record PlayerRequest
{
    public long? AccountId { get; init; }
    public string? Nickname { get; init; }
    public string? FactionId { get; init; }
}
