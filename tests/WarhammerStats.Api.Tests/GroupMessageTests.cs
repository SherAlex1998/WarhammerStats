using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using WarhammerStats.Api.Controllers.Requests.Games;
using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Database.Club;
using WarhammerStats.Database.Games;
using WarhammerStats.Database.Messages;
using WarhammerStats.MessageProcessor.Infrastructure;
using WarhammerStats.MessageProcessor.Infrastructure.Database;
using WarhammerStats.MessageProcessor.Models;
using WarhammerStats.MessageProcessor.Services;
using WarhammerStats.MessageProcessor.UseCases;
using WarhammerStats.TelegramBot;
using WarhammerStats.TelegramBot.Models;
using WarhammerStats.TelegramBot.Texts;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class GroupMessageTests
{
    private const string CancelledGame = "Игра отменена";

    private readonly ApiFixture _api;
    private readonly BookingSlots _slots;
    private readonly TelegramGames _telegram;

    public GroupMessageTests(ApiFixture api)
    {
        _api = api;
        _slots = new BookingSlots(api);
        _telegram = new TelegramGames(api);
    }

    [Fact]
    public async Task Group_hears_about_a_pair_and_about_its_cancellation()
    {
        var (date, table) = await _slots.PickAsync();
        var host = await CreatePlayerAsync();
        await BookAsync(host, date, table, new PlayerRequest { Nickname = "new_pair", FactionId = "orks" });

        var message = Assert.Single(_api.Telegram.FindMessages($"Стол {table}: ", "new_pair"));
        Assert.Equal(FakeTelegram.GroupId, message.GetProperty("chat_id").GetInt64());
        Assert.Equal(FakeTelegram.TopicId, message.GetProperty("message_thread_id").GetInt32());

        await CancelAsync(host, await FindGameIdAsync(host, date, table));
        Assert.Single(_api.Telegram.FindMessages(CancelledGame, $"стол {table} свободен", "new_pair"));
    }

    [Fact]
    public async Task Group_hears_about_a_game_only_when_the_opponent_is_found()
    {
        var (date, table) = await _slots.PickAsync();
        var (host, hostName) = await CreateNamedPlayerAsync();
        var (opponent, opponentName) = await CreateNamedPlayerAsync();

        await BookAsync(host, date, table);
        Assert.Empty(_api.Telegram.FindMessages(hostName));

        var gameId = await FindGameIdAsync(opponent, date, table);
        await opponent.PostAsJsonAsync($"/api/games/{gameId}/join", new JoinGameRequest(), ApiClient.Json).AssertDoneAsync();
        Assert.Single(_api.Telegram.FindMessages(hostName, opponentName));

        await CancelAsync(opponent, gameId);
        await CancelAsync(host, gameId);
        Assert.Single(_api.Telegram.FindMessages(hostName));
    }

    [Fact]
    public async Task Group_hears_about_a_cancelled_game_from_Telegram()
    {
        var (date, table) = await _slots.PickAsync();
        await _telegram.BookAsync(date, table, ["@off_one", "@off_two"]);
        Assert.Empty(_api.Telegram.FindMessages("off_one"));
        var admin = await _api.CreateAdminAsync();

        await CancelAsync(admin, await FindGameIdAsync(admin, date, table));

        Assert.Single(_api.Telegram.FindMessages(CancelledGame, "off_one vs off_two"));
    }

    [Fact]
    public async Task Author_of_a_refused_message_gets_a_reply_with_the_free_tables()
    {
        var monday = new DateTime(2029, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        var saturday = new DateOnly(2029, 10, 6);
        await using (var db = _api.CreateDatabase())
        {
            db.GameDays.Add(new GameDayEntity { Date = saturday });
            db.Games.Add(new GameEntity { GameDate = saturday, TableNumber = 3, Status = GameStatus.Active, BookedAt = monday });
            db.Games.Add(new GameEntity { GameDate = saturday, TableNumber = 5, Status = GameStatus.Active, BookedAt = monday });
            await db.SaveChangesAsync();
        }

        await _telegram.RunAsync(async () =>
        {
            await using var db = _api.CreateDatabase();
            db.Messages.Add(new MessageEntity
            {
                TelegramMessageId = 909090,
                SentAt = monday,
                Text = "Стол 3 @refused_one vs @refused_two",
                Status = MessageStatus.Received,
            });
            await db.SaveChangesAsync();
            await CreateProcessor().ExecuteAsync(CancellationToken.None);
        });

        var reply = Assert.Single(_api.Telegram.FindMessages("Стол 3 уже занят, вы не сможете зарегистрировать на него игру."));
        Assert.Equal(909090, reply.GetProperty("reply_parameters").GetProperty("message_id").GetInt32());
        Assert.Contains("Свободные столы: 1, 2, 4, 6, 7, 8", reply.GetProperty("text").GetString());
    }

    [Fact]
    public async Task Missing_or_unreachable_Telegram_breaks_nothing()
    {
        var unreachable = new TelegramSettings { BotToken = "1:test", ApiAddress = "http://127.0.0.1:1" };
        var silent = new TelegramSettings();

        foreach (var settings in new[] { unreachable, silent })
        {
            var messenger = new GroupMessenger(settings, NullLogger<GroupMessenger>.Instance);
            await messenger.ReplyTableIsTakenAsync(1, 3, []);
        }
    }

    [Fact]
    public void Texts_are_readable()
    {
        var game = new ClubGame
        {
            GameDate = new DateOnly(2027, 1, 9),
            TableNumber = 3,
            SystemName = "Warhammer 40,000",
            Points = 2000,
            Players =
            [
                new ClubGamePlayer { Name = "Иван", Side = 1, FactionName = "Orks" },
                new ClubGamePlayer { Name = "@petr", Side = 2 },
            ],
        };
        var description = "📅 Суббота, 9 января\nСтол 3: Иван (Orks) vs petr · Warhammer 40,000 · 2000 очков";

        Assert.Equal(description, GroupText.DescribeNewGame(game));
        Assert.Equal($"Игра отменена, стол 3 свободен\n{description}", GroupText.DescribeCancelledGame(game));
        Assert.EndsWith("Свободных столов на этот день нет.", GroupText.DescribeTakenTable(3, []));
    }

    private ProcessNextMessage CreateProcessor()
    {
        var store = new PostgresMessageStore(_api.DatabaseOptions);
        var model = new FakeModel();
        var parser = new RegistrationParser(new PostgresReferenceDataStore(_api.DatabaseOptions), model, 1);
        var messenger = new GroupMessenger(_api.Telegram.Settings, NullLogger<GroupMessenger>.Instance);
        return new ProcessNextMessage(
            store, model, parser, new BookingChecker(store), messenger, NullLogger<ProcessNextMessage>.Instance);
    }

    private async Task<HttpClient> CreatePlayerAsync()
    {
        var (visitor, _) = await CreateNamedPlayerAsync();
        return visitor;
    }

    private async Task<(HttpClient Visitor, string Name)> CreateNamedPlayerAsync()
    {
        var visitor = _api.CreateVisitor();
        var account = await visitor.CreatePlayerAsync();
        return (visitor, account.Name);
    }

    private static async Task BookAsync(HttpClient host, DateOnly date, int table, PlayerRequest? opponent = null)
    {
        var request = new BookGameRequest
        {
            GameDate = date,
            TableNumber = table,
            SystemId = "WH40K",
            Points = 2000,
            OpponentsNeeded = 1,
            Opponents = opponent is null ? [] : [opponent],
        };
        await host.PostAsJsonAsync("/api/games", request, ApiClient.Json).AssertDoneAsync();
    }

    private static async Task CancelAsync(HttpClient visitor, long gameId)
    {
        await visitor.PostAsync($"/api/games/{gameId}/cancel", null).AssertDoneAsync();
    }

    private static async Task<long> FindGameIdAsync(HttpClient visitor, DateOnly date, int table)
    {
        using var response = await visitor.GetAsync("/api/games");
        var games = await response.ReadAsync<List<GameResponse>>();
        return games.Single(game => game.GameDate == date && game.TableNumber == table).Id;
    }
}
