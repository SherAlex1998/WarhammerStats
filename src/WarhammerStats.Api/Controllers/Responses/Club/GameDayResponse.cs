using WarhammerStats.Database.Club;

namespace WarhammerStats.Api.Controllers.Responses.Club;

public sealed record GameDayResponse
{
    public required DateOnly Date { get; init; }
    public required bool IsCancelled { get; init; }
    public required string? Comment { get; init; }
    public required string? Title { get; init; }
    public required string? Description { get; init; }
    public required bool IsBookingOpen { get; init; }

    public static GameDayResponse FromEntity(GameDayEntity row)
    {
        return new GameDayResponse
        {
            Date = row.Date,
            IsCancelled = row.IsCancelled,
            Comment = row.Comment,
            Title = row.Title,
            Description = row.Description,
            IsBookingOpen = row.IsBookingOpen,
        };
    }
}
