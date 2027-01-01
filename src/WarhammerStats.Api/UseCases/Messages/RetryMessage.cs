using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.UseCases.Messages;

public sealed class RetryMessage
{
    private static readonly List<MessageStatus> CanBeRetried = [MessageStatus.NeedsReview, MessageStatus.Failed];

    private readonly MessageRepository _messages;
    private readonly ILogger<RetryMessage> _logger;

    public RetryMessage(MessageRepository messages, ILogger<RetryMessage> logger)
    {
        _messages = messages;
        _logger = logger;
    }

    public async Task<ReviewOutcome> ExecuteAsync(long messageId, CancellationToken cancellationToken)
    {
        var isChanged = await _messages.TryReturnToQueueAsync(messageId, CanBeRetried, cancellationToken);
        if (isChanged)
        {
            _logger.LogInformation("Message {Id}: sent for reprocessing by admin", messageId);
            return ReviewOutcome.Done;
        }

        var exists = await _messages.ExistsAsync(messageId, cancellationToken);
        return exists ? ReviewOutcome.WrongStatus : ReviewOutcome.MessageNotFound;
    }
}
