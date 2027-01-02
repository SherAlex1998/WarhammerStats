using WarhammerStats.Api.Controllers.Requests.Games;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.UseCases.Games;

public sealed class BookGame
{
    private readonly GameRepository _games;
    private readonly BookingRules _rules;
    private readonly PlayerFinder _playerFinder;
    private readonly GameAnnouncer _announcer;
    private readonly ILogger<BookGame> _logger;

    public BookGame(
        GameRepository games,
        BookingRules rules,
        PlayerFinder playerFinder,
        GameAnnouncer announcer,
        ILogger<BookGame> logger)
    {
        _games = games;
        _rules = rules;
        _playerFinder = playerFinder;
        _announcer = announcer;
        _logger = logger;
    }

    public async Task<BookingOutcome> ExecuteAsync(
        long accountId, BookGameRequest request, CancellationToken cancellationToken)
    {
        var isDayOpen = await _rules.IsDayOpenAsync(request.GameDate, cancellationToken);
        if (!isDayOpen) return BookingOutcome.DayIsClosed;

        var isTableOpen = await _rules.IsTableOpenAsync(request.TableNumber, cancellationToken);
        if (!isTableOpen) return BookingOutcome.TableIsClosed;

        var hosts = new List<PlayerRequest> { new() { AccountId = accountId, FactionId = request.FactionId } };
        if (request.Partner is not null) hosts.Add(request.Partner);

        var factionIds = hosts.Concat(request.Opponents).Select(player => player.FactionId).ToList();
        var isGameCorrect = BookingRules.AreNumbersCorrect(
                request.Points, hosts.Count, request.OpponentsNeeded, request.Opponents.Count)
            && await _rules.IsSystemCorrectAsync(
                request.SystemId, request.Points, hosts.Count, request.OpponentsNeeded, cancellationToken)
            && await _rules.AreFactionsCorrectAsync(request.SystemId, factionIds, cancellationToken);
        if (!isGameCorrect) return BookingOutcome.GameIsWrong;

        var isTaken = await _games.IsTableTakenAsync(request.GameDate, request.TableNumber, cancellationToken);
        if (isTaken) return BookingOutcome.TableIsTaken;

        var hostPlayers = await _playerFinder.FindAsync(hosts, 1, cancellationToken);
        var opponentPlayers = await _playerFinder.FindAsync(request.Opponents, 2, cancellationToken);
        if (hostPlayers is null || opponentPlayers is null) return BookingOutcome.PlayerNotFound;

        var players = hostPlayers.Concat(opponentPlayers).ToList();
        if (GameBooking.HasRepeatedPlayer(players)) return BookingOutcome.PlayerIsRepeated;

        var game = ToGame(accountId, request);
        var isAdded = await _games.TryAddAsync(game, players, cancellationToken);
        if (!isAdded) return BookingOutcome.TableIsTaken;

        _logger.LogInformation(
            "Game {Id}: table {Table} on {Date:yyyy-MM-dd} booked by account {AccountId}",
            game.Id, game.TableNumber, game.GameDate, accountId);

        var hasOpponents = opponentPlayers.Count > 0;
        if (hasOpponents) await _announcer.AnnounceNewGameAsync(game, cancellationToken);
        return BookingOutcome.Done;
    }

    private static GameEntity ToGame(long accountId, BookGameRequest request)
    {
        return new GameEntity
        {
            CreatedByAccountId = accountId,
            Status = GameStatus.Active,
            BookedAt = DateTime.UtcNow,
            GameDate = request.GameDate,
            TableNumber = request.TableNumber,
            SystemId = request.SystemId,
            Points = request.Points,
            OpponentsNeeded = request.OpponentsNeeded,
        };
    }
}
