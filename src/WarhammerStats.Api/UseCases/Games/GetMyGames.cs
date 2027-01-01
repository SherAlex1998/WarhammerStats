using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Games;

public sealed class GetMyGames
{
    private readonly GameRepository _games;
    private readonly GameDayRepository _gameDays;
    private readonly GameResponseBuilder _responseBuilder;

    public GetMyGames(GameRepository games, GameDayRepository gameDays, GameResponseBuilder responseBuilder)
    {
        _games = games;
        _gameDays = gameDays;
        _responseBuilder = responseBuilder;
    }

    public async Task<List<MyGameResponse>> ExecuteAsync(long accountId, CancellationToken cancellationToken)
    {
        var today = ClubCalendar.GetToday();
        var games = await _games.GetByAccountAsync(accountId, today, cancellationToken);
        var cancelledDays = await _gameDays.GetCancelledFromDateAsync(today, cancellationToken);

        var responses = new List<MyGameResponse>();
        foreach (var game in await _responseBuilder.BuildAsync(games, cancellationToken))
        {
            var cancelledDay = cancelledDays.Find(day => day.Date == game.GameDate);
            responses.Add(new MyGameResponse
            {
                Game = game,
                IsDayCancelled = cancelledDay is not null,
                CancelReason = cancelledDay?.Comment,
            });
        }
        return responses;
    }
}
