using System.ComponentModel.DataAnnotations;

namespace WarhammerStats.Api.Controllers.Requests.Stats;

public sealed record StatsSummaryRequest
{
    [Required]
    public string SystemId { get; init; } = "";

    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
}
