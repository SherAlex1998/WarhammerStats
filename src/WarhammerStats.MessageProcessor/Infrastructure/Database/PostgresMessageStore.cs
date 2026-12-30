using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;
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

        await db.Registrations.Where(row => row.MessageId == queued.Id).ExecuteDeleteAsync(cancellationToken);

        var registrations = result.Answer?.Registrations ?? [];
        if (registrations.Count > 0) await AddGameDayAsync(db, result.GameDate, cancellationToken);

        foreach (var registration in registrations)
        {
            await AddRegistrationAsync(db, queued.Id, result.GameDate, registration, cancellationToken);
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

    private static async Task AddRegistrationAsync(
        StatsDbContext db, long messageId, DateOnly gameDate, ParsedRegistration registration, CancellationToken cancellationToken)
    {
        var players = registration.Players ?? [];
        var opponents = players.Count(player => player.Side == 2);

        var registrationRow = new RegistrationEntity
        {
            MessageId = messageId,
            GameDate = gameDate,
            TableNumber = registration.Table,
            SystemId = registration.System,
            Points = registration.Points,
            OpponentsNeeded = opponents > 0 ? opponents : null,
        };
        db.Registrations.Add(registrationRow);

        await db.SaveChangesAsync(cancellationToken);

        foreach (var player in players)
        {
            db.RegistrationPlayers.Add(new RegistrationPlayerEntity
            {
                RegistrationId = registrationRow.Id,
                Name = player.Name,
                Side = player.Side,
                FactionId = player.Faction,
                FactionQuote = player.FactionQuote,
            });
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    private static QueuedMessage ToQueuedMessage(MessageEntity row)
    {
        return new QueuedMessage
        {
            Id = row.Id,
            Attempt = row.Attempts,
            TakenAt = row.ProcessingStartedAt!.Value,
            Message = new IncomingMessage
            {
                Text = row.Text,
                TelegramMessageId = row.TelegramMessageId,
                AuthorUsername = row.AuthorUsername,
                SentAt = row.SentAt ?? row.ReceivedAt,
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
            default:
                return MessageStatus.Failed;
        }
    }
}
