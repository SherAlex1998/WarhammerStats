using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.UseCases.Messages;

public sealed class RejectMessage
{
    private static readonly List<MessageStatus> CanBeRejected = [MessageStatus.NeedsReview, MessageStatus.Processed, MessageStatus.Failed];

    private readonly MessageRepository _messages;
    private readonly ILogger<RejectMessage> _logger;

    public RejectMessage(MessageRepository messages, ILogger<RejectMessage> logger)
    {
        _messages = messages;
        _logger = logger;
    }

    public async Task<ReviewOutcome> ExecuteAsync(long messageId, CancellationToken cancellationToken)
    {
        var isChanged = await _messages.TryRejectAsync(messageId, CanBeRejected, cancellationToken);
        if (isChanged)
        {
            _logger.LogInformation("Message {Id}: rejected by admin", messageId);
            return ReviewOutcome.Done;
        }

        var exists = await _messages.ExistsAsync(messageId, cancellationToken);
        return exists ? ReviewOutcome.WrongStatus : ReviewOutcome.MessageNotFound;
    }
}
