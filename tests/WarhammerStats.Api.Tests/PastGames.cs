using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database.Accounts;
using WarhammerStats.Database.Club;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.Tests;

public sealed class PastGames
{
    private static int _lastMonth;

    private readonly ApiFixture _api;

    public PastGames(ApiFixture api)
    {
        _api = api;
    }

    public static DateOnly PickMonth()
    {
        return new DateOnly(2010, 1, 1).AddMonths(Interlocked.Increment(ref _lastMonth));
    }

    public async Task<long> AddAccountAsync(string name, bool isRegistered = true)
    {
        await using var db = _api.CreateDatabase();
        var account = new AccountEntity
        {
            Name = name,
            NameKey = $"{PlayerName.BuildKey(name)} {Guid.NewGuid():N}",
            RegisteredAt = isRegistered ? DateTime.UtcNow : null,
        };
        db.Accounts.Add(account);
        await db.SaveChangesAsync();
        return account.Id;
    }

    public async Task AddDuelAsync(
        DateOnly date, int table, long hostId, string? hostFaction, long opponentId, string? opponentFaction,
        string? systemId = "WH40K", GameStatus status = GameStatus.Active)
    {
        GamePlayerEntity[] players =
        [
            new() { AccountId = hostId, Name = "host", Side = 1, FactionId = hostFaction },
            new() { AccountId = opponentId, Name = "opponent", Side = 2, FactionId = opponentFaction },
        ];
        await AddAsync(date, table, systemId, status, players);
    }

    public async Task AddAsync(DateOnly date, int table, string? systemId, GameStatus status, params GamePlayerEntity[] players)
    {
        await SaveDayAsync(date, false);
        await using var db = _api.CreateDatabase();
        var game = new GameEntity
        {
            GameDate = date, TableNumber = table, SystemId = systemId, Status = status, BookedAt = DateTime.UtcNow,
        };
        db.Games.Add(game);
        await db.SaveChangesAsync();

        foreach (var player in players)
        {
            player.GameId = game.Id;
            db.GamePlayers.Add(player);
        }
        await db.SaveChangesAsync();
    }

    public async Task SaveDayAsync(DateOnly date, bool isCancelled)
    {
        await using var db = _api.CreateDatabase();
        var day = await db.GameDays.SingleOrDefaultAsync(row => row.Date == date);
        if (day is null) db.GameDays.Add(new GameDayEntity { Date = date, IsCancelled = isCancelled });
        else day.IsCancelled = isCancelled;
        await db.SaveChangesAsync();
    }
}
