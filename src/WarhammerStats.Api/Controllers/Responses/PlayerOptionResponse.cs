namespace WarhammerStats.Api.Controllers.Responses;

public sealed record PlayerOptionResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required bool IsRegistered { get; init; }
}
