using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using WarhammerStats.Api.Controllers.Requests.Messages;
using WarhammerStats.Api.Controllers.Responses.Messages;
using WarhammerStats.Database.Games;
using WarhammerStats.Database.Messages;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class MessageReviewTests
{
    private readonly ApiFixture _api;
    private readonly TelegramGames _telegram;

    public MessageReviewTests(ApiFixture api)
    {
        _api = api;
        _telegram = new TelegramGames(api);
    }

    [Fact]
    public async Task Only_an_admin_reviews_messages_but_the_bot_still_sends_them()
    {
        var date = TelegramGames.PickDate();
        var messageId = await _telegram.BookAsync(date, 3, ["@ra_one", "@ra_two"], isDoubtful: true);
        var guest = _api.CreateVisitor();
        var user = _api.CreateVisitor();
        await user.CreatePlayerAsync();

        foreach (var (visitor, expected) in new[] { (guest, HttpStatusCode.Unauthorized), (user, HttpStatusCode.Forbidden) })
        {
            await visitor.GetAsync("/api/messages?status=NeedsReview").AssertRefusedAsync(expected);
            await visitor.GetAsync($"/api/messages/{messageId}").AssertRefusedAsync(expected);
            await visitor.PostAsync($"/api/messages/{messageId}/confirm", null).AssertRefusedAsync(expected);
            await visitor.PostAsync($"/api/messages/{messageId}/reject", null).AssertRefusedAsync(expected);
            await visitor.PostAsync($"/api/messages/{messageId}/retry", null).AssertRefusedAsync(expected);
            await AddGameAsync(visitor, messageId, NewGame(date, 3)).AssertRefusedAsync(expected);
        }
        var emptyMessage = new { TelegramMessageId = 1, Text = "" };
        await guest.PostAsJsonAsync("/api/messages", emptyMessage, ApiClient.Json).AssertRefusedAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Corrected_game_waits_for_confirmation_and_then_takes_the_table()
    {
        var date = TelegramGames.PickDate();
        var messageId = await _telegram.BookAsync(date, null, ["я", "Тимур"], authorId: 8001, authorName: "Автор правки", isDoubtful: true);
        var admin = await _api.CreateAdminAsync();
        var player = await _api.CreateVisitor().CreatePlayerAsync();
        var gameId = (await GetMessageAsync(admin, messageId)).Registrations.Single().Id;

        var correction = NewGame(date, 4) with
        {
            Hosts = [new CorrectPlayerRequest { Name = "я", FactionId = "orks" }],
            Opponents = [new CorrectPlayerRequest { AccountId = player.Id, FactionId = "necrons" }],
        };
        await CorrectAsync(admin, messageId, gameId, correction).AssertDoneAsync();

        var corrected = await GetMessageAsync(admin, messageId);
        Assert.True(corrected.IsCorrected);
        Assert.Equal(MessageStatus.NeedsReview, corrected.Status);
        Assert.Equal(GameStatus.NeedsReview, (await _telegram.GetGamesAsync(date)).Single().Status);

        await admin.PostAsync($"/api/messages/{messageId}/confirm", null).AssertDoneAsync();

        var game = (await _telegram.GetGamesAsync(date)).Single();
        Assert.Equal(gameId, game.Id);
        Assert.Equal(GameStatus.Active, game.Status);
        Assert.Equal(4, game.TableNumber);
        var players = (await GetMessageAsync(admin, messageId)).Registrations.Single().Players;
        Assert.Equal(["Автор правки", player.Name], players.Select(item => item.Name));
        Assert.Equal(["orks", "necrons"], players.Select(item => item.FactionId));
        Assert.Equal([false, true], players.Select(item => item.IsRegistered));
    }

    [Fact]
    public async Task Game_missed_by_the_bot_is_added_by_hand()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 1, ["@rb_one", "@rb_two"]);
        var messageId = await AddEmptyMessageAsync();
        var admin = await _api.CreateAdminAsync();
        await admin.PostAsync($"/api/messages/{messageId}/confirm", null).AssertRefusedAsync(HttpStatusCode.NotFound, "GameNotFound");

        var seeking = NewGame(date, 5) with { Opponents = [] };
        await AddGameAsync(admin, messageId, seeking).AssertDoneAsync();
        await AssertNoAccountAsync("host_of_review");
        await admin.PostAsync($"/api/messages/{messageId}/confirm", null).AssertDoneAsync();

        var game = (await _telegram.GetGamesAsync(date)).Single(row => row.MessageId == messageId);
        Assert.Equal(GameStatus.Active, game.Status);
        Assert.Single(await _telegram.GetPlayersAsync(game.Id));
    }

    [Fact]
    public async Task Wrong_corrections_are_refused()
    {
        var date = TelegramGames.PickDate();
        var messageId = await _telegram.BookAsync(date, 3, ["@rc_one", "@rc_two"], isDoubtful: true);
        var admin = await _api.CreateAdminAsync();
        var gameId = (await GetMessageAsync(admin, messageId)).Registrations.Single().Id;
        var game = NewGame(date, 3);
        var player = new CorrectPlayerRequest { Name = "@rc_three" };
        (string Outcome, CorrectGameRequest Game)[] wrongGames =
        [
            ("DayNotFound", game with { GameDate = new DateOnly(2029, 1, 1) }),
            ("TableNotFound", game with { TableNumber = 99 }),
            ("GameIsWrong", game with { SystemId = "Chess" }),
            ("GameIsWrong", game with { Points = 5 }),
            ("GameIsWrong", game with { Hosts = [] }),
            ("GameIsWrong", game with { Hosts = [player, player, player] }),
            ("GameIsWrong", game with { Hosts = [player with { FactionId = "kt_kommandos" }] }),
            ("PlayerNotFound", game with { Hosts = [new CorrectPlayerRequest { Name = "Тимур" }] }),
            ("PlayerNotFound", game with { Hosts = [new CorrectPlayerRequest { Name = "я" }] }),
            ("PlayerNotFound", game with { Hosts = [new CorrectPlayerRequest { AccountId = 1_000_000 }] }),
        ];

        foreach (var (outcome, wrongGame) in wrongGames)
        {
            await CorrectAsync(admin, messageId, gameId, wrongGame).AssertRefusedAsync(HttpStatusCode.Conflict, outcome);
        }
        await CorrectAsync(admin, messageId, 1_000_000, game).AssertRefusedAsync(HttpStatusCode.NotFound, "GameNotFound");
        await CorrectAsync(admin, 1_000_000, gameId, game).AssertRefusedAsync(HttpStatusCode.NotFound, "MessageNotFound");
        Assert.False((await GetMessageAsync(admin, messageId)).IsCorrected);

        await admin.PostAsync($"/api/messages/{messageId}/reject", null).AssertDoneAsync();
        await CorrectAsync(admin, messageId, gameId, game).AssertRefusedAsync(HttpStatusCode.Conflict, "WrongStatus");
    }

    [Fact]
    public async Task Game_without_a_system_accepts_any_known_faction()
    {
        var date = TelegramGames.PickDate();
        var messageId = await _telegram.BookAsync(date, 3, ["@rd_one", "@rd_two"], isDoubtful: true);
        var admin = await _api.CreateAdminAsync();
        var gameId = (await GetMessageAsync(admin, messageId)).Registrations.Single().Id;

        var game = NewGame(date, 3) with
        {
            SystemId = null,
            Points = null,
            Hosts = [new CorrectPlayerRequest { Name = "@rd_one", FactionId = "orks" }],
        };

        await CorrectAsync(admin, messageId, gameId, game).AssertDoneAsync();
    }

    private static CorrectGameRequest NewGame(DateOnly date, int table)
    {
        return new CorrectGameRequest
        {
            GameDate = date,
            TableNumber = table,
            SystemId = "WH40K",
            Points = 2000,
            OpponentsNeeded = 1,
            Hosts = [new CorrectPlayerRequest { Name = "@host_of_review" }],
            Opponents = [new CorrectPlayerRequest { Name = "@opponent_of_review" }],
        };
    }

    private static async Task<HttpResponseMessage> AddGameAsync(HttpClient visitor, long messageId, CorrectGameRequest game)
    {
        return await visitor.PostAsJsonAsync($"/api/messages/{messageId}/games", game, ApiClient.Json);
    }

    private static async Task<HttpResponseMessage> CorrectAsync(
        HttpClient visitor, long messageId, long gameId, CorrectGameRequest game)
    {
        return await visitor.PutAsJsonAsync($"/api/messages/{messageId}/games/{gameId}", game, ApiClient.Json);
    }

    private static async Task<MessageResponse> GetMessageAsync(HttpClient admin, long messageId)
    {
        using var response = await admin.GetAsync($"/api/messages/{messageId}");
        return await response.ReadAsync<MessageResponse>();
    }

    private async Task<long> AddEmptyMessageAsync()
    {
        await using var db = _api.CreateDatabase();
        var message = new MessageEntity { Text = "Кто завтра играет?", Status = MessageStatus.NeedsReview, ReceivedAt = DateTime.UtcNow };
        db.Messages.Add(message);
        await db.SaveChangesAsync();
        return message.Id;
    }

    private async Task AssertNoAccountAsync(string nickname)
    {
        await using var db = _api.CreateDatabase();
        Assert.False(await db.SignIns.AnyAsync(row => row.Nickname == nickname));
    }
}
