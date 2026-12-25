using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;
using WarhammerStats.Bot.Infrastructure;
using WarhammerStats.Bot.Models;

namespace WarhammerStats.Bot.UseCases;

public sealed class ForwardMessage
{
    private readonly TelegramSettings _settings;
    private readonly StatsApiClient _statsApi;
    private readonly ILogger<ForwardMessage> _logger;

    public ForwardMessage(TelegramSettings settings, StatsApiClient statsApi, ILogger<ForwardMessage> logger)
    {
        _settings = settings;
        _statsApi = statsApi;
        _logger = logger;
    }

    public async Task<bool> ExecuteAsync(Message message, CancellationToken cancellationToken)
    {
        if (message.Chat.Id != _settings.GroupId)
        {
            _logger.LogInformation(
                "Skipped message from another chat {ChatId}, topic {TopicId}", message.Chat.Id, message.MessageThreadId);
            return false;
        }
        if (!IsFromNeededTopic(message)) return false;

        var text = message.Text ?? message.Caption;
        if (string.IsNullOrWhiteSpace(text)) return false;

        var refusal = await _statsApi.SendMessageAsync(ToTopicMessage(message, text), cancellationToken);
        if (refusal is null)
        {
            _logger.LogInformation("Message {MessageId} sent to API", message.Id);
            return true;
        }

        _logger.LogError("API rejected message {MessageId}: {Refusal}", message.Id, refusal);
        return false;
    }

    private bool IsFromNeededTopic(Message message)
    {
        if (_settings.TopicId is null) return true;
        return message.MessageThreadId == _settings.TopicId;
    }

    private static TopicMessage ToTopicMessage(Message message, string text)
    {
        var isSentByChat = message.SenderChat is not null;

        return new TopicMessage
        {
            TelegramMessageId = message.Id,
            AuthorTelegramId = isSentByChat ? null : message.From?.Id,
            AuthorName = isSentByChat ? message.SenderChat?.Title : GetFullName(message.From),
            AuthorUsername = isSentByChat ? null : message.From?.Username,
            SentAt = message.Date,
            Text = text,
        };
    }

    private static string? GetFullName(User? user)
    {
        if (user is null) return null;
        return $"{user.FirstName} {user.LastName}".Trim();
    }
}
