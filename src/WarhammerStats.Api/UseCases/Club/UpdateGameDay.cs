using WarhammerStats.Api.Controllers.Requests.Club;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Club;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class UpdateGameDay
{
    private readonly GameDayRepository _gameDays;
    private readonly ILogger<UpdateGameDay> _logger;

    public UpdateGameDay(GameDayRepository gameDays, ILogger<UpdateGameDay> logger)
    {
        _gameDays = gameDays;
        _logger = logger;
    }

    public async Task<SaveGameDayOutcome> ExecuteAsync(
        DateOnly date, UpdateGameDayRequest request, CancellationToken cancellationToken)
    {
        var gameDay = new GameDayEntity
        {
            Date = date,
            IsCancelled = request.IsCancelled,
            Comment = request.Comment,
            Title = request.Title,
            Description = request.Description,
            IsBookingOpen = request.IsBookingOpen,
        };

        var isUpdated = await _gameDays.TryUpdateAsync(gameDay, cancellationToken);
        if (!isUpdated) return SaveGameDayOutcome.DayNotFound;

        _logger.LogInformation(
            "Game day {Date:yyyy-MM-dd}: changed by admin, cancelled: {IsCancelled}, booking open: {IsBookingOpen}",
            date, gameDay.IsCancelled, gameDay.IsBookingOpen);
        return SaveGameDayOutcome.Done;
    }
}
