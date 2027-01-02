namespace WarhammerStats.Api.Controllers.Responses.Accounts;

public sealed record PlayerOptionResponse
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required bool IsRegistered { get; init; }
}
