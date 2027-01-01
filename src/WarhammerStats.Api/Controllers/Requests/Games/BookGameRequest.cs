namespace WarhammerStats.Api.Controllers.Requests.Games;

public sealed record BookGameRequest
{
    public required DateOnly GameDate { get; init; }
    public required int TableNumber { get; init; }

    public required string SystemId { get; init; }
    public int? Points { get; init; }
    public required int OpponentsNeeded { get; init; }

    public string? FactionId { get; init; }
    public PlayerRequest? Partner { get; init; }
    public required List<PlayerRequest> Opponents { get; init; }
}
