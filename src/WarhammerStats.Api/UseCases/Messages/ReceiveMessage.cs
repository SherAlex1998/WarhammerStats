using WarhammerStats.Api.Controllers.Requests.Messages;
using WarhammerStats.Api.Controllers.Responses.Messages;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.UseCases.Messages;

public sealed class ReceiveMessage
{
    private readonly MessageRepository _messages;
    private readonly ILogger<ReceiveMessage> _logger;

    public ReceiveMessage(MessageRepository messages, ILogger<ReceiveMessage> logger)
    {
        _messages = messages;
        _logger = logger;
    }

    public async Task<ReceiveMessageResponse> ExecuteAsync(ReceiveMessageRequest request, CancellationToken cancellationToken)
    {
        var outcome = await SaveAsync(request, cancellationToken);

        var messageId = await _messages.GetIdByTelegramIdAsync(request.TelegramMessageId, cancellationToken);

        _logger.LogInformation(
            "Message {Id} (Telegram {TelegramMessageId}): {Outcome}", messageId, request.TelegramMessageId, outcome);

        return new ReceiveMessageResponse { Id = messageId, Outcome = outcome };
    }

    private async Task<ReceiveOutcome> SaveAsync(ReceiveMessageRequest request, CancellationToken cancellationToken)
    {
        var isAdded = await _messages.TryAddAsync(ToNewMessage(request), cancellationToken);
        if (isAdded) return ReceiveOutcome.Added;

        var isEdited = await _messages.TryReplaceTextAsync(request.TelegramMessageId, request.Text, cancellationToken);
        if (isEdited) return ReceiveOutcome.Edited;

        return ReceiveOutcome.Unchanged;
    }

    private static MessageEntity ToNewMessage(ReceiveMessageRequest request)
    {
        return new MessageEntity
        {
            TelegramMessageId = request.TelegramMessageId,
            AuthorTelegramId = request.AuthorTelegramId,
            AuthorName = request.AuthorName,
            AuthorUsername = request.AuthorUsername,
            SentAt = request.SentAt?.UtcDateTime,
            Text = request.Text,
            Status = MessageStatus.Received,
        };
    }
}
