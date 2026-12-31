namespace WarhammerStats.Api.Models;

public sealed record ExternalIdentity
{
    public required string Method { get; init; }
    public required string ExternalId { get; init; }
    public string? Nick { get; init; }
    public string Name { get; init; } = "";
}
