using Microsoft.Extensions.Logging;
using WarhammerStats.MessageProcessor.Infrastructure;
using WarhammerStats.MessageProcessor.Models;
using WarhammerStats.MessageProcessor.Services;

namespace WarhammerStats.MessageProcessor.UseCases;

public sealed class ProcessNextMessage
{
    private const int MaxAttempts = 3;

    private readonly IMessageStore _messageStore;
    private readonly IRegistrationModel _model;
    private readonly RegistrationParser _registrationParser;
    private readonly ILogger<ProcessNextMessage> _logger;

    public ProcessNextMessage(
        IMessageStore messageStore,
        IRegistrationModel model,
        RegistrationParser registrationParser,
        ILogger<ProcessNextMessage> logger)
    {
        _messageStore = messageStore;
        _model = model;
        _registrationParser = registrationParser;
        _logger = logger;
    }

    public async Task<TurnResult> ExecuteAsync(CancellationToken cancellationToken)
    {
        if (!await _model.IsReadyAsync(cancellationToken)) return TurnResult.ModelIsNotReady;

        var queued = await _messageStore.TakeNextAsync(cancellationToken);
        if (queued is null) return TurnResult.QueueIsEmpty;
        _logger.LogInformation("Message {Id}: processing started, attempt {Attempt}", queued.Id, queued.Attempt);

        ProcessingResult result;
        try
        {
            result = await _registrationParser.ParseAsync(queued.Message, cancellationToken);
        }
        catch (Exception) when (cancellationToken.IsCancellationRequested)
        {
            await _messageStore.ReturnToQueueAsync(queued, "Processor stopped", CancellationToken.None);
            _logger.LogInformation("Message {Id}: returned to queue, processor is stopping", queued.Id);
            throw;
        }
        catch (Exception e)
        {
            await HandleFailureAsync(queued, e.Message, cancellationToken);
            return TurnResult.MessageFailed;
        }

        if (result.Status == ProcessingStatus.Failed)
        {
            await HandleFailureAsync(queued, DescribeFailure(result), cancellationToken);
            return TurnResult.MessageFailed;
        }

        var bookingProblems = await _messageStore.FindBookingProblemsAsync(result, cancellationToken);
        if (bookingProblems.Count > 0)
        {
            result.Problems.AddRange(bookingProblems);
            result = result with { Status = ProcessingStatus.NeedsReview };
        }

        var isSaved = await _messageStore.SaveResultAsync(queued, result, CancellationToken.None);
        if (isSaved) LogResult(queued.Id, result);
        else LogOutdated(queued.Id);
        return TurnResult.MessageProcessed;
    }

    private async Task HandleFailureAsync(QueuedMessage queued, string error, CancellationToken cancellationToken)
    {
        if (queued.Attempt < MaxAttempts)
        {
            var isReturned = await _messageStore.ReturnToQueueAsync(queued, error, cancellationToken);
            if (isReturned) _logger.LogWarning("Message {Id}: processing failed, returned to queue. {Error}", queued.Id, error);
            else LogOutdated(queued.Id);
        }
        else
        {
            var isMarked = await _messageStore.MarkFailedAsync(queued, error, cancellationToken);
            if (isMarked) _logger.LogError("Message {Id}: processing failed after {Attempts} attempts. {Error}", queued.Id, queued.Attempt, error);
            else LogOutdated(queued.Id);
        }
    }

    private void LogOutdated(long messageId)
    {
        _logger.LogInformation("Message {Id}: changed during processing, old result discarded", messageId);
    }

    private void LogResult(long messageId, ProcessingResult result)
    {
        var gameCount = result.Answer?.Registrations?.Count ?? 0;
        var problems = result.Problems.Count == 0 ? "none" : string.Join("; ", result.Problems);
        _logger.LogInformation(
            "Message {Id}: {Status}, games: {GameCount}, problems: {Problems}", messageId, result.Status, gameCount, problems);
    }

    private static string DescribeFailure(ProcessingResult result)
    {
        var errors = result.Calls
            .Select(call => call.Error)
            .Where(error => error is not null)
            .Distinct();

        return string.Join("; ", errors);
    }
}
