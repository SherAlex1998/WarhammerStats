using WarhammerStats.Api.UseCases.Club;

namespace WarhammerStats.Api;

public sealed class GameDayWorker : BackgroundService
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromHours(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<GameDayWorker> _logger;

    public GameDayWorker(IServiceScopeFactory scopeFactory, ILogger<GameDayWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await AddMissingGameDaysAsync(stoppingToken);
            await Task.Delay(CheckInterval, stoppingToken);
        }
    }

    private async Task AddMissingGameDaysAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var addMissingGameDays = scope.ServiceProvider.GetRequiredService<AddMissingGameDays>();
            await addMissingGameDays.ExecuteAsync(stoppingToken);
        }
        catch (Exception e) when (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogError(e, "Failed to add game days, retrying in {Minutes} min", CheckInterval.TotalMinutes);
        }
    }
}
