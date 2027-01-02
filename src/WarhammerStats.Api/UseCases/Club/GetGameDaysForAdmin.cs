using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class GetGameDaysForAdmin
{
    private readonly GameDayRepository _gameDays;
    private readonly GameRepository _games;

    public GetGameDaysForAdmin(GameDayRepository gameDays, GameRepository games)
    {
        _gameDays = gameDays;
        _games = games;
    }

    public async Task<List<AdminGameDayResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var today = ClubCalendar.GetToday();
        var gameDays = await _gameDays.GetFromDateAsync(today, cancellationToken);
        var gameCounts = await _games.CountActiveByDateAsync(today, cancellationToken);

        return gameDays
            .Select(gameDay => new AdminGameDayResponse
            {
                Day = GameDayResponse.FromEntity(gameDay),
                GameCount = gameCounts.GetValueOrDefault(gameDay.Date),
            })
            .ToList();
    }
}
