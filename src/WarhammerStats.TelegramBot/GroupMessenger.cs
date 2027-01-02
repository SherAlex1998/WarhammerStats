using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;
using WarhammerStats.TelegramBot.Models;
using WarhammerStats.TelegramBot.Texts;

namespace WarhammerStats.TelegramBot;

public sealed class GroupMessenger
{
    private static readonly TimeSpan SendTimeout = TimeSpan.FromSeconds(5);

    private readonly TelegramSettings _settings;
    private readonly ITelegramBotClient? _telegram;
    private readonly ILogger<GroupMessenger> _logger;

    public GroupMessenger(TelegramSettings settings, ILogger<GroupMessenger> logger)
    {
        _settings = settings;
        _logger = logger;

        var hasBot = settings.BotToken.Length > 0;
        if (hasBot) _telegram = new TelegramBotClient(new TelegramBotClientOptions(settings.BotToken, settings.ApiAddress));
    }

    public async Task SendNewGameAsync(ClubGame game)
    {
        await SendAsync(GroupText.DescribeNewGame(game), null);
    }

    public async Task SendCancelledGameAsync(ClubGame game)
    {
        await SendAsync(GroupText.DescribeCancelledGame(game), null);
    }

    public async Task ReplyTableIsTakenAsync(long telegramMessageId, int tableNumber, List<int> freeTables)
    {
        var reply = new ReplyParameters { MessageId = (int)telegramMessageId, AllowSendingWithoutReply = true };
        await SendAsync(GroupText.DescribeTakenTable(tableNumber, freeTables), reply);
    }

    private async Task SendAsync(string text, ReplyParameters? reply)
    {
        if (_telegram is null)
        {
            _logger.LogInformation("Bot token is not set, the group gets no message");
            return;
        }

        using var timeout = new CancellationTokenSource(SendTimeout);
        try
        {
            await _telegram.SendMessage(
                _settings.GroupId,
                text,
                replyParameters: reply,
                messageThreadId: _settings.TopicId,
                cancellationToken: timeout.Token);
            _logger.LogInformation("Message sent to the group");
        }
        catch (Exception e)
        {
            _logger.LogWarning("Message to the group is lost. {Error}", e.Message);
        }
    }
}
