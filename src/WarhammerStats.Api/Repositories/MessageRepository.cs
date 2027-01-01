using Microsoft.EntityFrameworkCore;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Database;
using WarhammerStats.Database.Games;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Api.Repositories;

public sealed class MessageRepository
{
    private readonly StatsDbContext _db;
    private readonly GameBooking _booking;

    public MessageRepository(StatsDbContext db, GameBooking booking)
    {
        _db = db;
        _booking = booking;
    }

    public async Task<MessageEntity?> FindAsync(long messageId, CancellationToken cancellationToken)
    {
        return await _db.Messages
            .AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == messageId, cancellationToken);
    }

    public async Task<long> GetIdByTelegramIdAsync(long telegramMessageId, CancellationToken cancellationToken)
    {
        return await _db.Messages
            .Where(row => row.TelegramMessageId == telegramMessageId)
            .Select(row => row.Id)
            .SingleAsync(cancellationToken);
    }

    public async Task<Dictionary<long, string?>> GetAuthorNamesByIdAsync(
        List<long> messageIds, CancellationToken cancellationToken)
    {
        return await _db.Messages
            .Where(row => messageIds.Contains(row.Id))
            .ToDictionaryAsync(
                row => row.Id,
                row => row.AuthorUsername is null ? row.AuthorName : $"@{row.AuthorUsername}",
                cancellationToken);
    }

    public async Task<bool> ExistsAsync(long messageId, CancellationToken cancellationToken)
    {
        return await _db.Messages.AnyAsync(row => row.Id == messageId, cancellationToken);
    }

    public async Task<int> CountByStatusAsync(MessageStatus status, CancellationToken cancellationToken)
    {
        return await _db.Messages.CountAsync(row => row.Status == status, cancellationToken);
    }

    public async Task<List<MessageEntity>> GetPageByStatusAsync(
        MessageStatus status, int page, int pageSize, CancellationToken cancellationToken)
    {
        return await _db.Messages
            .AsNoTracking()
            .Where(row => row.Status == status)
            .OrderBy(row => row.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> TryAddAsync(MessageEntity message, CancellationToken cancellationToken)
    {
        var status = message.Status.ToString();

        var addedRows = await _db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO messages (
                telegram_message_id, author_telegram_id, author_name, author_username,
                sent_at, text, status, attempts, problems)
            VALUES (
                {message.TelegramMessageId}, {message.AuthorTelegramId}, {message.AuthorName}, {message.AuthorUsername},
                {message.SentAt}, {message.Text}, {status}, 0, ARRAY[]::text[])
            ON CONFLICT (telegram_message_id) DO NOTHING
            """, cancellationToken);

        return addedRows > 0;
    }

    public async Task<bool> TryReplaceTextAsync(long telegramMessageId, string text, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var changedRows = await _db.Messages
            .Where(row => row.TelegramMessageId == telegramMessageId && row.Text != text)
            .ExecuteUpdateAsync(update => update
                .SetProperty(row => row.Text, text)
                .SetProperty(row => row.Status, MessageStatus.Received)
                .SetProperty(row => row.Attempts, 0)
                .SetProperty(row => row.Problems, new List<string>())
                .SetProperty(row => row.ModelAnswers, (string?)null)
                .SetProperty(row => row.Error, (string?)null)
                .SetProperty(row => row.ProcessingStartedAt, (DateTime?)null)
                .SetProperty(row => row.ProcessedAt, (DateTime?)null), cancellationToken);

        if (changedRows == 0) return false;

        var messageIds = _db.Messages
            .Where(row => row.TelegramMessageId == telegramMessageId)
            .Select(row => row.Id);
        await _db.Games
            .Where(row => row.MessageId != null && messageIds.Contains(row.MessageId.Value))
            .ExecuteDeleteAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> TryRejectAsync(
        long messageId, List<MessageStatus> allowedStatuses, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var isChanged = await TryChangeStatusAsync(messageId, allowedStatuses, MessageStatus.Rejected, cancellationToken);
        if (!isChanged) return false;

        await _db.Games
            .Where(row => row.MessageId == messageId)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Status, GameStatus.Cancelled), cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<ReviewOutcome> ConfirmAsync(
        long messageId, List<MessageStatus> allowedStatuses, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var isChanged = await TryChangeStatusAsync(messageId, allowedStatuses, MessageStatus.Confirmed, cancellationToken);
        if (!isChanged) return ReviewOutcome.WrongStatus;

        var message = await _db.Messages.AsNoTracking().SingleAsync(row => row.Id == messageId, cancellationToken);
        var games = await _db.Games.Where(row => row.MessageId == messageId).ToListAsync(cancellationToken);

        if (games.Count == 0) return ReviewOutcome.GameNotFound;
        if (HasRepeatedTable(games)) return ReviewOutcome.TableIsRepeated;

        foreach (var game in games)
        {
            var outcome = await BookAsync(game, message, cancellationToken);
            if (outcome != ReviewOutcome.Done) return outcome;
        }

        await transaction.CommitAsync(cancellationToken);
        return ReviewOutcome.Done;
    }

    public async Task<ReviewOutcome> SaveCorrectedGameAsync(
        GameEntity game, List<GamePlayerEntity> players, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var isLocked = await TryChangeStatusAsync(
            game.MessageId!.Value, [MessageStatus.NeedsReview], MessageStatus.NeedsReview, cancellationToken);
        if (!isLocked) return ReviewOutcome.WrongStatus;

        var isNew = game.Id == 0;
        if (isNew)
        {
            _db.Games.Add(game);
        }
        else
        {
            var exists = await _db.Games.AnyAsync(
                row => row.Id == game.Id && row.MessageId == game.MessageId, cancellationToken);
            if (!exists) return ReviewOutcome.GameNotFound;

            _db.Games.Update(game);
            await _db.GamePlayers.Where(row => row.GameId == game.Id).ExecuteDeleteAsync(cancellationToken);
        }
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var player in players)
        {
            player.GameId = game.Id;
            _db.GamePlayers.Add(player);
        }
        await _db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return ReviewOutcome.Done;
    }

    public async Task<bool> TryReturnToQueueAsync(
        long messageId, List<MessageStatus> allowedStatuses, CancellationToken cancellationToken)
    {
        var changedRows = await _db.Messages
            .Where(row => row.Id == messageId && allowedStatuses.Contains(row.Status))
            .ExecuteUpdateAsync(update => update
                .SetProperty(row => row.Status, MessageStatus.Received)
                .SetProperty(row => row.Attempts, 0), cancellationToken);

        return changedRows > 0;
    }

    private static bool HasRepeatedTable(List<GameEntity> games)
    {
        var tables = new HashSet<(DateOnly Date, int Number)>();
        foreach (var game in games)
        {
            if (game.TableNumber is null) continue;

            var isNew = tables.Add((game.GameDate, game.TableNumber.Value));
            if (!isNew) return true;
        }
        return false;
    }

    private static bool AreSidesCorrect(List<GamePlayerEntity> players)
    {
        var hosts = players.Count(player => player.Side == 1);
        var opponents = players.Count(player => player.Side == 2);
        if (hosts + opponents != players.Count) return false;
        return hosts >= 1 && hosts <= 2 && opponents <= 2;
    }

    private async Task<bool> TryChangeStatusAsync(
        long messageId, List<MessageStatus> allowedStatuses, MessageStatus newStatus, CancellationToken cancellationToken)
    {
        var changedRows = await _db.Messages
            .Where(row => row.Id == messageId && allowedStatuses.Contains(row.Status))
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Status, newStatus), cancellationToken);

        return changedRows > 0;
    }

    private async Task<ReviewOutcome> BookAsync(GameEntity game, MessageEntity message, CancellationToken cancellationToken)
    {
        var hasTable = await _db.ClubTables.AnyAsync(row => row.Number == game.TableNumber, cancellationToken);
        if (!hasTable) return ReviewOutcome.TableNotFound;

        var players = await _db.GamePlayers.Where(row => row.GameId == game.Id).ToListAsync(cancellationToken);
        if (!AreSidesCorrect(players)) return ReviewOutcome.SidesAreWrong;

        var areLinked = await _booking.TryLinkAccountsAsync(game, players, message, cancellationToken);
        if (!areLinked) return ReviewOutcome.PlayerNotFound;
        if (GameBooking.HasRepeatedPlayer(players)) return ReviewOutcome.PlayerIsRepeated;

        await _booking.FreeTableAsync(game, cancellationToken);
        game.Status = GameStatus.Active;
        game.BookedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return ReviewOutcome.Done;
    }
}
