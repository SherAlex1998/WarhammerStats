using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using WarhammerStats.Bot.Infrastructure;
using WarhammerStats.Bot.Services;
using WarhammerStats.TelegramBot;

namespace WarhammerStats.Bot.UseCases;

public sealed class ShowRegistrations
{
    private readonly TelegramSettings _settings;
    private readonly StatsApiClient _statsApi;
    private readonly ITelegramBotClient _telegram;
    private readonly ILogger<ShowRegistrations> _logger;

    public ShowRegistrations(
        TelegramSettings settings,
        StatsApiClient statsApi,
        ITelegramBotClient telegram,
        ILogger<ShowRegistrations> logger)
    {
        _settings = settings;
        _statsApi = statsApi;
        _telegram = telegram;
        _logger = logger;
    }

    public async Task<bool> ExecuteAsync(Message message, CancellationToken cancellationToken)
    {
        var isPrivate = message.Chat.Type == ChatType.Private;
        if (!isPrivate && message.Chat.Id != _settings.GroupId) return false;

        try
        {
            if (isPrivate && !await IsGroupMemberAsync(message.From, cancellationToken))
            {
                await ReplyAsync(message, "Список игр могут смотреть только участники группы.", cancellationToken);
                return false;
            }

            var registrations = await _statsApi.GetUpcomingRegistrationsAsync(cancellationToken);
            foreach (var text in RegistrationListText.Build(registrations))
            {
                await ReplyAsync(message, text, cancellationToken);
            }
        }
        catch (ApiRequestException e)
        {
            _logger.LogError("Telegram rejected the list of games: {Error}", e.Message);
            return false;
        }

        _logger.LogInformation("List of games sent");
        return true;
    }

    private async Task<bool> IsGroupMemberAsync(User? user, CancellationToken cancellationToken)
    {
        if (user is null) return false;

        try
        {
            var member = await _telegram.GetChatMember(_settings.GroupId, user.Id, cancellationToken);
            return member.IsInChat;
        }
        catch (ApiRequestException e)
        {
            _logger.LogWarning("Cannot check that the user is in the group: {Error}", e.Message);
            return false;
        }
    }

    private async Task ReplyAsync(Message message, string text, CancellationToken cancellationToken)
    {
        var topicId = message.IsTopicMessage ? message.MessageThreadId : null;
        await _telegram.SendMessage(
            message.Chat.Id, text, messageThreadId: topicId, cancellationToken: cancellationToken);
    }
}
