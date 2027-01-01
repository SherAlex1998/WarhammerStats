using System.ComponentModel.DataAnnotations;

namespace WarhammerStats.Api.Controllers.Requests.Club;

public sealed record UpdateGameDayRequest
{
    public required bool IsCancelled { get; init; }

    [MaxLength(100)]
    public string? Comment { get; init; }

    [MaxLength(40)]
    public string? Title { get; init; }

    [MaxLength(1000)]
    public string? Description { get; init; }

    public required bool IsBookingOpen { get; init; }
}
