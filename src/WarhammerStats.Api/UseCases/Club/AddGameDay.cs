using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.UseCases.Club;

public sealed class AddGameDay
{
    private readonly GameDayRepository _gameDays;
    private readonly ILogger<AddGameDay> _logger;

    public AddGameDay(GameDayRepository gameDays, ILogger<AddGameDay> logger)
    {
        _gameDays = gameDays;
        _logger = logger;
    }

    public async Task<SaveGameDayOutcome> ExecuteAsync(DateOnly date, CancellationToken cancellationToken)
    {
        if (date < ClubCalendar.GetToday()) return SaveGameDayOutcome.DayIsPast;

        var isAdded = await _gameDays.TryAddAsync(date, cancellationToken);
        if (!isAdded) return SaveGameDayOutcome.DayExists;

        _logger.LogInformation("Game day {Date:yyyy-MM-dd}: added by admin", date);
        return SaveGameDayOutcome.Done;
    }
}
