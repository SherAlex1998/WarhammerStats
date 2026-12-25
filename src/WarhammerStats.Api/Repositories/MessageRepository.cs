using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Repositories;

public sealed class MessageRepository
{
    private readonly StatsDbContext _db;

    public MessageRepository(StatsDbContext db)
    {
        _db = db;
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
        await _db.Registrations.Where(row => messageIds.Contains(row.MessageId)).ExecuteDeleteAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> TryChangeStatusAsync(
        long messageId, List<MessageStatus> allowedStatuses, MessageStatus newStatus, CancellationToken cancellationToken)
    {
        var changedRows = await _db.Messages
            .Where(row => row.Id == messageId && allowedStatuses.Contains(row.Status))
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Status, newStatus), cancellationToken);

        return changedRows > 0;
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
}
