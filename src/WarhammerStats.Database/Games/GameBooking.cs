using System.Globalization;
using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database.Accounts;
using WarhammerStats.Database.Messages;

namespace WarhammerStats.Database.Games;

public sealed class GameBooking
{
    public const string AuthorAsPlayer = "я";

    private readonly StatsDbContext _db;
    private readonly PlayerAccounts _accounts;

    public GameBooking(StatsDbContext db, PlayerAccounts accounts)
    {
        _db = db;
        _accounts = accounts;
    }

    public static bool IsAuthor(string playerName)
    {
        return string.Equals(playerName, AuthorAsPlayer, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsNickname(string playerName)
    {
        return playerName.StartsWith('@');
    }

    public static bool HasRepeatedPlayer(List<GamePlayerEntity> players)
    {
        var accountIds = new HashSet<long>();
        foreach (var player in players)
        {
            if (player.AccountId is null) continue;

            var isNew = accountIds.Add(player.AccountId.Value);
            if (!isNew) return true;
        }
        return false;
    }

    public async Task<bool> TryLinkAccountsAsync(
        GameEntity game, List<GamePlayerEntity> players, MessageEntity message, CancellationToken cancellationToken)
    {
        game.CreatedByAccountId = await FindAuthorAsync(message, cancellationToken);
        foreach (var player in players)
        {
            if (player.AccountId is not null) continue;

            player.AccountId = await FindPlayerAsync(player.Name, game.CreatedByAccountId, cancellationToken);
            if (player.AccountId is null) return false;
        }
        return true;
    }

    public async Task<bool> IsTakenByOthersAsync(
        DateOnly gameDate, int tableNumber, List<string> playerNames, MessageEntity message, CancellationToken cancellationToken)
    {
        var holder = await FindTableHolder(gameDate, tableNumber).AsNoTracking().SingleOrDefaultAsync(cancellationToken);
        if (holder is null) return false;

        var isBookedOnSite = holder.MessageId is null;
        if (isBookedOnSite) return true;

        var accountIds = await FindKnownAccountsAsync(playerNames, message, cancellationToken);
        if (holder.CreatedByAccountId is not null && accountIds.Contains(holder.CreatedByAccountId.Value)) return false;

        var hasSamePlayer = await _db.GamePlayers.AnyAsync(
            row => row.GameId == holder.Id && row.AccountId != null && accountIds.Contains(row.AccountId.Value),
            cancellationToken);
        return !hasSamePlayer;
    }

    public async Task<DateTime?> FindTableTakenAtAsync(GameEntity game, CancellationToken cancellationToken)
    {
        return await FindTableHolder(game.GameDate, game.TableNumber).Select(row => (DateTime?)row.BookedAt).SingleOrDefaultAsync(cancellationToken);
    }

    public async Task FreeTableAsync(GameEntity game, CancellationToken cancellationToken)
    {
        await FindTableHolder(game.GameDate, game.TableNumber)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Status, GameStatus.Replaced), cancellationToken);
    }

    private IQueryable<GameEntity> FindTableHolder(DateOnly gameDate, int? tableNumber)
    {
        return _db.Games.Where(row => row.Status == GameStatus.Active
            && row.GameDate == gameDate
            && row.TableNumber == tableNumber);
    }

    private async Task<List<long>> FindKnownAccountsAsync(
        List<string> playerNames, MessageEntity message, CancellationToken cancellationToken)
    {
        var nicknames = playerNames.Where(name => IsNickname(name)).Select(name => name.TrimStart('@')).ToList();
        if (message.AuthorUsername is not null) nicknames.Add(message.AuthorUsername);

        var authorId = message.AuthorTelegramId?.ToString(CultureInfo.InvariantCulture);
        return await _accounts.FindKnownAsync(SignInMethods.Telegram, authorId, nicknames, cancellationToken);
    }

    private async Task<long?> FindAuthorAsync(MessageEntity message, CancellationToken cancellationToken)
    {
        if (message.AuthorTelegramId is null) return null;

        var telegramId = message.AuthorTelegramId.Value.ToString(CultureInfo.InvariantCulture);
        return await _accounts.FindOrAddAsync(
            SignInMethods.Telegram, telegramId, message.AuthorUsername, message.AuthorName, cancellationToken);
    }

    private async Task<long?> FindPlayerAsync(string playerName, long? authorId, CancellationToken cancellationToken)
    {
        if (IsAuthor(playerName)) return authorId;
        if (!IsNickname(playerName)) return null;
        return await _accounts.FindOrAddByNicknameAsync(playerName.TrimStart('@'), cancellationToken);
    }
}
