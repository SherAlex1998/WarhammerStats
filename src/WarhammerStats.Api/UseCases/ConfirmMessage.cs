using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database;

namespace WarhammerStats.Api.UseCases;

public sealed class ConfirmMessage
{
    private static readonly List<MessageStatus> CanBeConfirmed = [MessageStatus.NeedsReview];

    private readonly MessageRepository _messages;
    private readonly ILogger<ConfirmMessage> _logger;

    public ConfirmMessage(MessageRepository messages, ILogger<ConfirmMessage> logger)
    {
        _messages = messages;
        _logger = logger;
    }

    public async Task<ReviewOutcome> ExecuteAsync(long messageId, CancellationToken cancellationToken)
    {
        var isChanged = await _messages.TryChangeStatusAsync(messageId, CanBeConfirmed, MessageStatus.Confirmed, cancellationToken);
        if (isChanged)
        {
            _logger.LogInformation("Message {Id}: confirmed by admin", messageId);
            return ReviewOutcome.Done;
        }

        var exists = await _messages.ExistsAsync(messageId, cancellationToken);
        return exists ? ReviewOutcome.WrongStatus : ReviewOutcome.MessageNotFound;
    }
}
