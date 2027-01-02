namespace WarhammerStats.Api.Controllers.Requests.Messages;

public sealed record CorrectGameRequest
{
    public required DateOnly GameDate { get; init; }
    public required int TableNumber { get; init; }

    public string? SystemId { get; init; }
    public int? Points { get; init; }
    public required int OpponentsNeeded { get; init; }

    public required List<CorrectPlayerRequest> Hosts { get; init; }
    public required List<CorrectPlayerRequest> Opponents { get; init; }
}
