using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using WarhammerStats.Bot.Services;
using WarhammerStats.Bot.UseCases;
using WarhammerStats.TelegramBot;

namespace WarhammerStats.Bot;

public sealed class Worker : BackgroundService
{
    private const int WaitForUpdatesSeconds = 50;

    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);
    private static readonly UpdateType[] NeededUpdates = [UpdateType.Message, UpdateType.EditedMessage];

    private readonly ITelegramBotClient _telegram;
    private readonly ForwardMessage _forwardMessage;
    private readonly ShowRegistrations _showRegistrations;
    private readonly TelegramSettings _settings;
    private readonly ILogger<Worker> _logger;

    public Worker(
        ITelegramBotClient telegram,
        ForwardMessage forwardMessage,
        ShowRegistrations showRegistrations,
        TelegramSettings settings,
        ILogger<Worker> logger)
    {
        _telegram = telegram;
        _forwardMessage = forwardMessage;
        _showRegistrations = showRegistrations;
        _settings = settings;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var bot = await RepeatUntilDoneAsync("Telegram", () => _telegram.GetMe(stoppingToken), stoppingToken);
        ReportStart(bot);
        await RepeatUntilDoneAsync("Telegram", () => RegisterCommandsAsync(stoppingToken), stoppingToken);

        var nextUpdateId = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            var updates = await RepeatUntilDoneAsync(
                "Telegram",
                () => _telegram.GetUpdates(
                    offset: nextUpdateId,
                    timeout: WaitForUpdatesSeconds,
                    allowedUpdates: NeededUpdates,
                    cancellationToken: stoppingToken),
                stoppingToken);

            foreach (var update in updates)
            {
                await RepeatUntilDoneAsync("API", () => HandleAsync(update, bot.Username, stoppingToken), stoppingToken);
                nextUpdateId = update.Id + 1;
            }
        }
    }

    private async Task<bool> RegisterCommandsAsync(CancellationToken cancellationToken)
    {
        BotCommand[] commands = [new BotCommand(GamesCommand.Name, GamesCommand.Description)];
        await _telegram.SetMyCommands(commands, cancellationToken: cancellationToken);
        return true;
    }

    private async Task<bool> HandleAsync(Update update, string? botUsername, CancellationToken cancellationToken)
    {
        var message = update.Message ?? update.EditedMessage;
        if (message is null) return false;

        if (GamesCommand.IsWrittenIn(message.Text, botUsername))
        {
            var isEdited = update.EditedMessage is not null;
            if (isEdited) return false;

            return await _showRegistrations.ExecuteAsync(message, cancellationToken);
        }

        return await _forwardMessage.ExecuteAsync(message, cancellationToken);
    }

    private async Task<T> RepeatUntilDoneAsync<T>(string otherSide, Func<Task<T>> action, CancellationToken cancellationToken)
    {
        var hasFailed = false;
        while (true)
        {
            try
            {
                var result = await action();
                if (hasFailed) _logger.LogInformation("{OtherSide} is responding again", otherSide);
                return result;
            }
            catch (Exception e) when (!cancellationToken.IsCancellationRequested)
            {
                if (!hasFailed)
                {
                    _logger.LogWarning(
                        "{OtherSide} is not responding, retrying every {Seconds} s. {Error}",
                        otherSide, RetryDelay.TotalSeconds, e.Message);
                }
                hasFailed = true;
            }

            await Task.Delay(RetryDelay, cancellationToken);
        }
    }

    private void ReportStart(BotFullInfo bot)
    {
        _logger.LogInformation("Bot @{Username} started", bot.Username);
        _logger.LogInformation(
            "Reading group {GroupId}, topic: {TopicId}", _settings.GroupId, _settings.TopicId?.ToString() ?? "all");

        if (bot.CanReadAllGroupMessages) return;

        _logger.LogWarning(
            "Group Privacy is enabled: the bot will see group messages only if it is an admin of the group");
    }
}
