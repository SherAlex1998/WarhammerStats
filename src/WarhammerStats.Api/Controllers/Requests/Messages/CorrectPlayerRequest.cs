namespace WarhammerStats.Api.Controllers.Requests.Messages;

public sealed record CorrectPlayerRequest
{
    public long? AccountId { get; init; }
    public string? Name { get; init; }
    public string? FactionId { get; init; }
}
