namespace WarhammerStats.Api.Controllers.Responses.Stats;

public sealed record PlayerNameResponse
{
    public required long AccountId { get; init; }
    public required string Name { get; init; }
    public required bool IsRegistered { get; init; }
}
