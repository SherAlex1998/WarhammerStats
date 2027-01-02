using System.ComponentModel.DataAnnotations;

namespace WarhammerStats.Api.Controllers.Requests.Stats;

public sealed record PlayedGamesRequest
{
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }

    [MaxLength(100)]
    public string? Query { get; init; }

    public int Page { get; init; } = 1;
}
