namespace WarhammerStats.Api.Models;

public sealed record PlayedGameFilter
{
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public string? SystemId { get; init; }
    public long? AccountId { get; init; }
}
