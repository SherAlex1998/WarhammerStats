using Microsoft.EntityFrameworkCore;
using WarhammerStats.Api.Models;
using WarhammerStats.Database;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.Repositories;

public sealed class GameRepository
{
    private readonly StatsDbContext _db;

    public GameRepository(StatsDbContext db)
    {
        _db = db;
    }

    public async Task<List<GameEntity>> GetByMessageIdsAsync(List<long> messageIds, CancellationToken cancellationToken)
    {
        return await _db.Games
            .AsNoTracking()
            .Where(row => row.MessageId != null && messageIds.Contains(row.MessageId.Value))
            .OrderBy(row => row.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<GameEntity>> GetFromDateAsync(
        DateOnly fromDate, GameStatus status, CancellationToken cancellationToken)
    {
        var cancelledDates = _db.GameDays
            .Where(row => row.IsCancelled)
            .Select(row => row.Date);

        return await _db.Games
            .AsNoTracking()
            .Where(row => row.GameDate >= fromDate && row.Status == status)
            .Where(row => !cancelledDates.Contains(row.GameDate))
            .OrderBy(row => row.GameDate)
            .ThenBy(row => row.TableNumber)
            .ThenBy(row => row.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<GamePlayerEntity>> GetPlayersAsync(List<long> gameIds, CancellationToken cancellationToken)
    {
        return await _db.GamePlayers
            .AsNoTracking()
            .Where(row => gameIds.Contains(row.GameId))
            .OrderBy(row => row.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<GameEntity>> GetByAccountAsync(
        long accountId, DateOnly fromDate, CancellationToken cancellationToken)
    {
        var gameIds = _db.GamePlayers
            .Where(row => row.AccountId == accountId)
            .Select(row => row.GameId);

        return await _db.Games
            .AsNoTracking()
            .Where(row => row.GameDate >= fromDate && row.Status == GameStatus.Active && gameIds.Contains(row.Id))
            .OrderBy(row => row.GameDate)
            .ThenBy(row => row.TableNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<GameEntity>> GetPlayedAsync(
        PlayedGameFilter filter, DateOnly today, CancellationToken cancellationToken)
    {
        var cancelledDates = _db.GameDays
            .Where(row => row.IsCancelled)
            .Select(row => row.Date);

        var gamesWithOpponent = _db.GamePlayers
            .Where(row => row.Side == 2)
            .Select(row => row.GameId);

        var games = _db.Games
            .AsNoTracking()
            .Where(row => row.Status == GameStatus.Active && row.GameDate < today)
            .Where(row => !cancelledDates.Contains(row.GameDate))
            .Where(row => gamesWithOpponent.Contains(row.Id));

        if (filter.From is not null) games = games.Where(row => row.GameDate >= filter.From);
        if (filter.To is not null) games = games.Where(row => row.GameDate <= filter.To);
        if (filter.SystemId is not null) games = games.Where(row => row.SystemId == filter.SystemId);
        if (filter.AccountId is not null)
        {
            var gameIds = _db.GamePlayers
                .Where(row => row.AccountId == filter.AccountId)
                .Select(row => row.GameId);
            games = games.Where(row => gameIds.Contains(row.Id));
        }

        return await games
            .OrderByDescending(row => row.GameDate)
            .ThenBy(row => row.TableNumber)
            .ThenBy(row => row.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<DateOnly, int>> CountActiveByDateAsync(
        DateOnly fromDate, CancellationToken cancellationToken)
    {
        return await _db.Games
            .Where(row => row.GameDate >= fromDate && row.Status == GameStatus.Active)
            .GroupBy(row => row.GameDate)
            .ToDictionaryAsync(group => group.Key, group => group.Count(), cancellationToken);
    }

    public async Task<GameEntity?> FindActiveAsync(long gameId, DateOnly fromDate, CancellationToken cancellationToken)
    {
        return await _db.Games
            .AsNoTracking()
            .Where(row => row.Status == GameStatus.Active && row.GameDate >= fromDate)
            .SingleOrDefaultAsync(row => row.Id == gameId, cancellationToken);
    }

    public async Task<bool> IsTableTakenAsync(DateOnly date, int tableNumber, CancellationToken cancellationToken)
    {
        return await _db.Games.AnyAsync(
            row => row.Status == GameStatus.Active && row.GameDate == date && row.TableNumber == tableNumber,
            cancellationToken);
    }

    public async Task<bool> TryAddAsync(
        GameEntity game, List<GamePlayerEntity> players, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _db.Games.Add(game);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e) when (DatabaseErrors.IsDuplicate(e))
        {
            _db.ChangeTracker.Clear();
            return false;
        }

        await AddPlayersAsync(game.Id, players, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> TryAddOpponentsAsync(
        long gameId, List<GamePlayerEntity> opponents, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var isLocked = await TryLockActiveAsync(gameId, cancellationToken);
        if (!isLocked) return false;

        var hasOpponents = await _db.GamePlayers.AnyAsync(row => row.GameId == gameId && row.Side == 2, cancellationToken);
        if (hasOpponents) return false;

        await AddPlayersAsync(gameId, opponents, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task RemoveOpponentsAsync(long gameId, CancellationToken cancellationToken)
    {
        await _db.GamePlayers
            .Where(row => row.GameId == gameId && row.Side == 2)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task CancelAsync(long gameId, CancellationToken cancellationToken)
    {
        await _db.Games
            .Where(row => row.Id == gameId)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Status, GameStatus.Cancelled), cancellationToken);
    }

    private async Task AddPlayersAsync(
        long gameId, List<GamePlayerEntity> players, CancellationToken cancellationToken)
    {
        foreach (var player in players)
        {
            player.GameId = gameId;
            _db.GamePlayers.Add(player);
        }
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> TryLockActiveAsync(long gameId, CancellationToken cancellationToken)
    {
        var lockedRows = await _db.Games
            .Where(row => row.Id == gameId && row.Status == GameStatus.Active)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Status, GameStatus.Active), cancellationToken);

        return lockedRows > 0;
    }
}
