using WarhammerStats.Api.Controllers.Requests.Messages;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Games;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.UseCases.Messages;

public sealed class CorrectGame
{
    private readonly MessageRepository _messages;
    private readonly GameDayRepository _gameDays;
    private readonly ClubTableRepository _tables;
    private readonly BookingRules _rules;
    private readonly PlayerFinder _playerFinder;
    private readonly ILogger<CorrectGame> _logger;

    public CorrectGame(
        MessageRepository messages,
        GameDayRepository gameDays,
        ClubTableRepository tables,
        BookingRules rules,
        PlayerFinder playerFinder,
        ILogger<CorrectGame> logger)
    {
        _messages = messages;
        _gameDays = gameDays;
        _tables = tables;
        _rules = rules;
        _playerFinder = playerFinder;
        _logger = logger;
    }

    public async Task<ReviewOutcome> ExecuteAsync(
        long messageId, long? gameId, CorrectGameRequest request, CancellationToken cancellationToken)
    {
        var message = await _messages.FindAsync(messageId, cancellationToken);
        if (message is null) return ReviewOutcome.MessageNotFound;

        var gameDay = await _gameDays.FindAsync(request.GameDate, cancellationToken);
        if (gameDay is null) return ReviewOutcome.DayNotFound;

        var table = await _tables.FindAsync(request.TableNumber, cancellationToken);
        if (table is null) return ReviewOutcome.TableNotFound;

        var isGameCorrect = await IsGameCorrectAsync(request, cancellationToken);
        if (!isGameCorrect) return ReviewOutcome.GameIsWrong;

        var hasAuthor = message.AuthorTelegramId is not null;
        var hosts = await _playerFinder.FindCorrectedAsync(request.Hosts, 1, hasAuthor, cancellationToken);
        var opponents = await _playerFinder.FindCorrectedAsync(request.Opponents, 2, hasAuthor, cancellationToken);
        if (hosts is null || opponents is null) return ReviewOutcome.PlayerNotFound;

        var players = hosts.Concat(opponents).ToList();
        if (GameBooking.HasRepeatedPlayer(players)) return ReviewOutcome.PlayerIsRepeated;

        var outcome = await _messages.SaveCorrectedGameAsync(ToGame(message, gameId, request), players, cancellationToken);
        if (outcome == ReviewOutcome.Done) _logger.LogInformation("Message {Id}: game corrected by admin", messageId);
        return outcome;
    }

    private async Task<bool> IsGameCorrectAsync(CorrectGameRequest request, CancellationToken cancellationToken)
    {
        var areNumbersCorrect = BookingRules.AreNumbersCorrect(
            request.Points, request.Hosts.Count, request.OpponentsNeeded, request.Opponents.Count);
        if (!areNumbersCorrect) return false;

        if (request.SystemId is not null)
        {
            var isSystemCorrect = await _rules.IsSystemCorrectAsync(
                request.SystemId, request.Points, request.Hosts.Count, request.OpponentsNeeded, cancellationToken);
            if (!isSystemCorrect) return false;
        }

        var factionIds = request.Hosts.Concat(request.Opponents).Select(player => player.FactionId).ToList();
        return await _rules.AreFactionsCorrectAsync(request.SystemId, factionIds, cancellationToken);
    }

    private static GameEntity ToGame(MessageEntity message, long? gameId, CorrectGameRequest request)
    {
        return new GameEntity
        {
            Id = gameId ?? 0,
            MessageId = message.Id,
            Status = GameStatus.NeedsReview,
            BookedAt = message.SentAt ?? message.ReceivedAt,
            GameDate = request.GameDate,
            TableNumber = request.TableNumber,
            SystemId = request.SystemId,
            Points = request.Points,
            OpponentsNeeded = request.OpponentsNeeded,
            IsCorrected = true,
        };
    }
}
