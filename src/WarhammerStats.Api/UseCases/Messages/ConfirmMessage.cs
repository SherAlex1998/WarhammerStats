using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.UseCases.Messages;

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
        var exists = await _messages.ExistsAsync(messageId, cancellationToken);
        if (!exists) return ReviewOutcome.MessageNotFound;

        var outcome = await _messages.ConfirmAsync(messageId, CanBeConfirmed, cancellationToken);
        if (outcome == ReviewOutcome.Done) _logger.LogInformation("Message {Id}: confirmed by admin", messageId);
        return outcome;
    }
}
