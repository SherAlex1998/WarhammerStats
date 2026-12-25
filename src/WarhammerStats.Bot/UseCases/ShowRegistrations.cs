using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using WarhammerStats.Bot.Infrastructure;
using WarhammerStats.Bot.Services;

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
        if (message.Chat.Id != _settings.GroupId) return false;

        var registrations = await _statsApi.GetUpcomingRegistrationsAsync(cancellationToken);
        var topicId = message.IsTopicMessage ? message.MessageThreadId : null;

        try
        {
            foreach (var text in RegistrationListText.Build(registrations))
            {
                await _telegram.SendMessage(
                    message.Chat.Id, text, messageThreadId: topicId, cancellationToken: cancellationToken);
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
}
