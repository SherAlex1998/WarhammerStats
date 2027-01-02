using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database.Games;
using WarhammerStats.Database.Messages;
using WarhammerStats.MessageProcessor.Infrastructure.Database;
using WarhammerStats.MessageProcessor.Models;
using WarhammerStats.MessageProcessor.Services;

namespace WarhammerStats.Api.Tests;

public sealed class TelegramGames
{
    private static readonly SemaphoreSlim OneProcessor = new(1, 1);
    private static long _lastTelegramMessageId;
    private static int _lastDay;

    private readonly ApiFixture _api;
    private readonly PostgresMessageStore _store;
    private readonly BookingChecker _bookingChecker;

    public TelegramGames(ApiFixture api)
    {
        _api = api;
        _store = new PostgresMessageStore(api.DatabaseOptions);
        _bookingChecker = new BookingChecker(_store);
    }

    public static DateOnly PickDate()
    {
        return new DateOnly(2030, 1, 1).AddDays(Interlocked.Increment(ref _lastDay));
    }

    public async Task<long> BookAsync(
        DateOnly date, int? table, string[] players, long? authorId = null, string? authorNickname = null, string? authorName = null,
        DateTime? sentAt = null, bool isDoubtful = false, string? problem = null)
    {
        await OneProcessor.WaitAsync();
        try
        {
            await using var db = _api.CreateDatabase();
            var message = new MessageEntity
            {
                TelegramMessageId = Interlocked.Increment(ref _lastTelegramMessageId),
                AuthorTelegramId = authorId,
                AuthorUsername = authorNickname,
                AuthorName = authorName,
                SentAt = sentAt ?? new DateTime(2029, 12, 1, 0, 0, 0, DateTimeKind.Utc),
                Text = "text",
                Status = MessageStatus.Received,
            };
            db.Messages.Add(message);
            await db.SaveChangesAsync();

            await ProcessAsync(date, table, players, isDoubtful, problem);
            return message.Id;
        }
        finally
        {
            OneProcessor.Release();
        }
    }

    public async Task RunAsync(Func<Task> processMessage)
    {
        await OneProcessor.WaitAsync();
        try
        {
            await processMessage();
        }
        finally
        {
            OneProcessor.Release();
        }
    }

    public async Task<List<GameEntity>> GetGamesAsync(DateOnly date)
    {
        await using var db = _api.CreateDatabase();
        return await db.Games.AsNoTracking().Where(row => row.GameDate == date).OrderBy(row => row.Id).ToListAsync();
    }

    public async Task<List<GamePlayerEntity>> GetPlayersAsync(long gameId)
    {
        await using var db = _api.CreateDatabase();
        return await db.GamePlayers.AsNoTracking().Where(row => row.GameId == gameId).OrderBy(row => row.Id).ToListAsync();
    }

    private async Task ProcessAsync(DateOnly date, int? table, string[] players, bool isDoubtful, string? problem)
    {
        var queued = await _store.TakeNextAsync(CancellationToken.None);
        var registration = new ParsedRegistration
        {
            Table = table,
            System = "WH40K",
            Points = 2000,
            Players = players.Select((name, index) => new ParsedPlayer { Name = name, Side = index + 1 }).ToList(),
        };
        var result = new ProcessingResult
        {
            Status = isDoubtful ? ProcessingStatus.NeedsReview : ProcessingStatus.Processed,
            GameDate = date,
            Answer = new ParsedMessage { Registrations = [registration] },
            Problems = problem is null ? [] : [problem],
            Calls = [],
        };

        var checkedResult = await _bookingChecker.CheckAsync(queued!, result, CancellationToken.None);
        await _store.SaveResultAsync(queued!, checkedResult, CancellationToken.None);
    }
}
