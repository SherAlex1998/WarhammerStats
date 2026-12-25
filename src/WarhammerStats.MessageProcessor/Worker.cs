using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WarhammerStats.MessageProcessor.Models;
using WarhammerStats.MessageProcessor.UseCases;

namespace WarhammerStats.MessageProcessor;

public sealed class Worker : BackgroundService
{
    private readonly ProcessNextMessage _processNextMessage;
    private readonly ProcessorSettings _settings;
    private readonly ILogger<Worker> _logger;

    private bool _isModelReady = true;

    public Worker(ProcessNextMessage processNextMessage, ProcessorSettings settings, ILogger<Worker> logger)
    {
        _processNextMessage = processNextMessage;
        _settings = settings;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Processor started");

        while (!stoppingToken.IsCancellationRequested)
        {
            var hasMoreWork = await RunTurnAsync(stoppingToken);
            if (hasMoreWork) continue;

            await Task.Delay(TimeSpan.FromSeconds(_settings.PollIntervalSeconds), stoppingToken);
        }
    }

    private async Task<bool> RunTurnAsync(CancellationToken stoppingToken)
    {
        try
        {
            var result = await _processNextMessage.ExecuteAsync(stoppingToken);
            ReportModelState(result != TurnResult.ModelIsNotReady);
            return result == TurnResult.MessageProcessed;
        }
        catch (Exception e) when (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogError(e, "Failed to process the queue, retrying in {Seconds} s", _settings.PollIntervalSeconds);
            return false;
        }
    }

    private void ReportModelState(bool isReady)
    {
        if (isReady == _isModelReady) return;

        _isModelReady = isReady;
        if (isReady) _logger.LogInformation("Model is ready, processing resumes");
        else _logger.LogWarning("Model is unavailable, messages are waiting in the queue");
    }
}
