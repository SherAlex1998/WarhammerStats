using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;
using WarhammerStats.Database.Accounts;
using WarhammerStats.Database.Games;
using WarhammerStats.Database.Messages;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Infrastructure.Database;

public sealed class PostgresMessageStore : IMessageStore
{
    private static readonly TimeSpan StuckAfter = TimeSpan.FromMinutes(10);

    private readonly DbContextOptions<StatsDbContext> _options;

    public PostgresMessageStore(DbContextOptions<StatsDbContext> options)
    {
        _options = options;
    }

    public async Task<QueuedMessage?> TakeNextAsync(CancellationToken cancellationToken)
    {
        await using var db = new StatsDbContext(_options);

        var received = nameof(MessageStatus.Received);
        var processing = nameof(MessageStatus.Processing);
        var stuckBefore = DateTime.UtcNow - StuckAfter;

        var rows = await db.Messages
            .FromSqlInterpolated($"""
                UPDATE messages
                SET status = {processing}, processing_started_at = now(), attempts = attempts + 1
                WHERE id = (
                    SELECT id FROM messages
                    WHERE status = {received} OR (status = {processing} AND processing_started_at < {stuckBefore})
                    ORDER BY id
                    LIMIT 1
                    FOR UPDATE SKIP LOCKED)
                RETURNING *
                """)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (rows.Count == 0) return null;
        return ToQueuedMessage(rows[0]);
    }

    public async Task<List<string>> FindBookingProblemsAsync(ProcessingResult result, CancellationToken cancellationToken)
    {
        var problems = new List<string>();
        var registrations = result.Answer?.Registrations ?? [];
        if (registrations.Count == 0) return problems;

        await using var db = new StatsDbContext(_options);

        var gameDay = await db.GameDays.AsNoTracking().SingleOrDefaultAsync(row => row.Date == result.GameDate, cancellationToken);
        if (gameDay is not null)
        {
            if (gameDay.IsCancelled) problems.Add("day_cancelled");
            else if (!gameDay.IsBookingOpen) problems.Add("booking_closed");
        }

        var tables = GetTables(registrations);
        var openTables = await db.ClubTables
            .Where(row => !row.IsHidden && tables.Contains(row.Number))
            .Select(row => row.Number)
            .ToListAsync(cancellationToken);
        problems.AddRange(tables.Except(openTables).Select(table => $"unknown_table:{table}"));

        return problems;
    }

    public async Task<List<int>> FindTakenTablesAsync(
        QueuedMessage queued, ProcessingResult result, CancellationToken cancellationToken)
    {
        var takenTables = new List<int>();
        var registrations = result.Answer?.Registrations ?? [];
        if (registrations.Count == 0) return takenTables;

        await using var db = new StatsDbContext(_options);
        var booking = new GameBooking(db, new PlayerAccounts(db));
        var message = await db.Messages.AsNoTracking().SingleAsync(row => row.Id == queued.Id, cancellationToken);

        foreach (var registration in registrations)
        {
            if (registration.Table is null || takenTables.Contains(registration.Table.Value)) continue;

            var playerNames = (registration.Players ?? []).Select(player => player.Name).ToList();
            var isTaken = await booking.IsTakenByOthersAsync(
                result.GameDate, registration.Table.Value, playerNames, message, cancellationToken);
            if (isTaken) takenTables.Add(registration.Table.Value);
        }
        return takenTables;
    }

    public async Task<List<int>> GetFreeTablesAsync(DateOnly date, CancellationToken cancellationToken)
    {
        await using var db = new StatsDbContext(_options);
        var takenTables = db.Games
            .Where(row => row.Status == GameStatus.Active && row.GameDate == date)
            .Select(row => row.TableNumber);

        return await db.ClubTables
            .Where(row => !row.IsHidden && !takenTables.Contains(row.Number))
            .Select(row => row.Number)
            .Order()
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SaveResultAsync(QueuedMessage queued, ProcessingResult result, CancellationToken cancellationToken)
    {
        await using var db = new StatsDbContext(_options);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var status = ToMessageStatus(result.Status);
        var modelAnswers = JsonSerializer.Serialize(result.Calls, Json.Options);
        var changedRows = await FindTaken(db, queued)
            .ExecuteUpdateAsync(update => update
                .SetProperty(row => row.Status, status)
                .SetProperty(row => row.Problems, result.Problems)
                .SetProperty(row => row.ModelAnswers, modelAnswers)
                .SetProperty(row => row.Error, (string?)null)
                .SetProperty(row => row.ProcessedAt, DateTime.UtcNow), cancellationToken);

        if (changedRows == 0) return false;

        await db.Games.Where(row => row.MessageId == queued.Id).ExecuteDeleteAsync(cancellationToken);

        var registrations = result.Answer?.Registrations ?? [];
        if (registrations.Count > 0) await AddGameDayAsync(db, result.GameDate, cancellationToken);

        var message = await db.Messages.AsNoTracking().SingleAsync(row => row.Id == queued.Id, cancellationToken);
        foreach (var registration in registrations)
        {
            var isAccepted = result.Status == ProcessingStatus.Processed;
            await AddGameAsync(db, message, result.GameDate, registration, isAccepted, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ReturnToQueueAsync(QueuedMessage queued, string error, CancellationToken cancellationToken)
    {
        await using var db = new StatsDbContext(_options);
        var changedRows = await FindTaken(db, queued)
            .ExecuteUpdateAsync(update => update
                .SetProperty(row => row.Status, MessageStatus.Received)
                .SetProperty(row => row.Error, error), cancellationToken);

        return changedRows > 0;
    }

    public async Task<bool> MarkFailedAsync(QueuedMessage queued, string error, CancellationToken cancellationToken)
    {
        await using var db = new StatsDbContext(_options);
        var changedRows = await FindTaken(db, queued)
            .ExecuteUpdateAsync(update => update
                .SetProperty(row => row.Status, MessageStatus.Failed)
                .SetProperty(row => row.Error, error)
                .SetProperty(row => row.ProcessedAt, DateTime.UtcNow), cancellationToken);

        return changedRows > 0;
    }

    private static IQueryable<MessageEntity> FindTaken(StatsDbContext db, QueuedMessage queued)
    {
        return db.Messages.Where(row => row.Id == queued.Id
            && row.Status == MessageStatus.Processing
            && row.ProcessingStartedAt == queued.TakenAt);
    }

    private static async Task AddGameDayAsync(StatsDbContext db, DateOnly gameDate, CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO game_days (date) VALUES ({gameDate}) ON CONFLICT (date) DO NOTHING", cancellationToken);
    }

    private static async Task AddGameAsync(
        StatsDbContext db,
        MessageEntity message,
        DateOnly gameDate,
        ParsedRegistration registration,
        bool isAccepted,
        CancellationToken cancellationToken)
    {
        var game = ToGame(message, gameDate, registration);
        var players = (registration.Players ?? []).Select(player => ToGamePlayer(player)).ToList();
        if (isAccepted) await TakeTableAsync(db, message, game, players, cancellationToken);

        db.Games.Add(game);
        await db.SaveChangesAsync(cancellationToken);

        foreach (var player in players)
        {
            player.GameId = game.Id;
            db.GamePlayers.Add(player);
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task TakeTableAsync(
        StatsDbContext db, MessageEntity message, GameEntity game, List<GamePlayerEntity> players, CancellationToken cancellationToken)
    {
        var booking = new GameBooking(db, new PlayerAccounts(db));

        var areLinked = await booking.TryLinkAccountsAsync(game, players, message, cancellationToken);
        if (!areLinked) throw new AppException($"Message {message.Id}: a player has no account");

        // A message can be edited after a later one has taken its table.
        var tableTakenAt = await booking.FindTableTakenAtAsync(game, cancellationToken);
        if (tableTakenAt > game.BookedAt)
        {
            game.Status = GameStatus.Replaced;
            return;
        }

        await booking.FreeTableAsync(game, cancellationToken);
        game.Status = GameStatus.Active;
    }

    private static List<int> GetTables(List<ParsedRegistration> registrations)
    {
        var tables = new List<int>();
        foreach (var registration in registrations)
        {
            if (registration.Table is not null) tables.Add(registration.Table.Value);
        }
        return tables.Distinct().ToList();
    }

    private static GameEntity ToGame(MessageEntity message, DateOnly gameDate, ParsedRegistration registration)
    {
        var opponents = (registration.Players ?? []).Count(player => player.Side == 2);

        return new GameEntity
        {
            MessageId = message.Id,
            Status = GameStatus.NeedsReview,
            BookedAt = message.SentAt ?? message.ReceivedAt,
            GameDate = gameDate,
            TableNumber = registration.Table,
            SystemId = registration.System,
            Points = registration.Points,
            OpponentsNeeded = opponents > 0 ? opponents : null,
        };
    }

    private static GamePlayerEntity ToGamePlayer(ParsedPlayer player)
    {
        return new GamePlayerEntity
        {
            Name = player.Name,
            Side = player.Side,
            FactionId = player.Faction,
            FactionQuote = player.FactionQuote,
        };
    }

    private static QueuedMessage ToQueuedMessage(MessageEntity row)
    {
        return new QueuedMessage
        {
            Id = row.Id,
            TelegramMessageId = row.TelegramMessageId,
            Attempt = row.Attempts,
            TakenAt = row.ProcessingStartedAt!.Value,
            Message = new IncomingMessage
            {
                Text = row.Text,
                SentAt = row.SentAt ?? row.ReceivedAt,
                HasAuthor = row.AuthorTelegramId is not null,
            },
        };
    }

    private static MessageStatus ToMessageStatus(ProcessingStatus status)
    {
        switch (status)
        {
            case ProcessingStatus.Processed:
                return MessageStatus.Processed;
            case ProcessingStatus.NeedsReview:
                return MessageStatus.NeedsReview;
            case ProcessingStatus.NotRegistration:
                return MessageStatus.NotRegistration;
            case ProcessingStatus.TableTaken:
                return MessageStatus.TableTaken;
            default:
                return MessageStatus.Failed;
        }
    }
}
