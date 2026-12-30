namespace WarhammerStats.Api.Controllers.Responses;

public sealed record SystemResponse
{
    public required string Id { get; init; }
    public required string Name { get; init; }
}
