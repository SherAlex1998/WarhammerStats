namespace WarhammerStats.Api.Controllers.Responses;

public sealed record GameDayResponse
{
    public required DateOnly Date { get; init; }
    public required bool IsCancelled { get; init; }
    public required string? Comment { get; init; }
    public required string? Title { get; init; }
    public required string? Description { get; init; }
    public required bool IsBookingOpen { get; init; }
}
