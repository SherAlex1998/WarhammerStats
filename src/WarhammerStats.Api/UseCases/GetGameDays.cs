using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases;

public sealed class GetGameDays
{
    private readonly GameDayRepository _gameDays;

    public GetGameDays(GameDayRepository gameDays)
    {
        _gameDays = gameDays;
    }

    public async Task<List<GameDayResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var gameDays = await _gameDays.GetActiveFromDateAsync(ClubCalendar.GetToday(), cancellationToken);

        return gameDays
            .Select(gameDay => new GameDayResponse
            {
                Date = gameDay.Date,
                IsCancelled = gameDay.IsCancelled,
                Comment = gameDay.Comment,
                Title = gameDay.Title,
                Description = gameDay.Description,
                IsBookingOpen = gameDay.IsBookingOpen,
            })
            .ToList();
    }
}
