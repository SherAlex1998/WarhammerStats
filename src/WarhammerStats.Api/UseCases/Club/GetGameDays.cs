using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Club;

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

        return gameDays.Select(gameDay => GameDayResponse.FromEntity(gameDay)).ToList();
    }
}
