using System.Net;
using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database.Club;
using WarhammerStats.Database.Games;
using WarhammerStats.Database.Messages;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class GameTableTests
{
    private static readonly DateTime Monday = new(2029, 12, 3, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Tuesday = Monday.AddDays(1);

    private readonly ApiFixture _api;
    private readonly TelegramGames _telegram;

    public GameTableTests(ApiFixture api)
    {
        _api = api;
        _telegram = new TelegramGames(api);
    }

    [Fact]
    public async Task Later_message_takes_the_table()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 3, ["@a_first", "@b_first"], sentAt: Tuesday);
        await _telegram.BookAsync(date, 3, ["@a_second", "@b_second"], sentAt: Tuesday.AddHours(1));
        await _telegram.BookAsync(date, 3, ["@a_third", "@b_third"], sentAt: Monday);

        await AssertStatusesAsync(date, GameStatus.Replaced, GameStatus.Active, GameStatus.Replaced);
    }

    [Fact]
    public async Task Rejected_game_frees_the_table_and_the_replaced_one_does_not_return()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 3, ["@c_first", "@d_first"], sentAt: Monday);
        var laterId = await _telegram.BookAsync(date, 3, ["@c_second", "@d_second"], sentAt: Tuesday);

        await AssertAnswerAsync(HttpStatusCode.OK, laterId, "reject");

        await AssertStatusesAsync(date, GameStatus.Replaced, GameStatus.Cancelled);
    }

    [Fact]
    public async Task Confirmed_game_takes_the_table_from_a_later_one()
    {
        var date = TelegramGames.PickDate();
        var doubtfulId = await _telegram.BookAsync(date, 3, ["@e_first", "@f_first"], sentAt: Monday, isDoubtful: true);
        await _telegram.BookAsync(date, 3, ["@e_second", "@f_second"], sentAt: Tuesday);
        await AssertStatusesAsync(date, GameStatus.NeedsReview, GameStatus.Active);

        await AssertAnswerAsync(HttpStatusCode.OK, doubtfulId, "confirm");

        await AssertStatusesAsync(date, GameStatus.Active, GameStatus.Replaced);
        var confirmed = (await _telegram.GetGamesAsync(date))[0];
        Assert.All(await _telegram.GetPlayersAsync(confirmed.Id), player => Assert.NotNull(player.AccountId));
    }

    [Theory]
    [InlineData("TableNotFound", null, "@g_first", "@h_first")]
    [InlineData("TableNotFound", 99, "@g_third", "@h_third")]
    [InlineData("PlayerNotFound", 3, "Тимур", "@h_second")]
    [InlineData("PlayerIsRepeated", 3, "@g_same", "@G_Same")]
    [InlineData("SidesAreWrong", 3, "@g_one", "@g_two", "@g_three")]
    public async Task Incomplete_game_cannot_be_confirmed(string outcome, int? table, params string[] players)
    {
        var date = TelegramGames.PickDate();
        var messageId = await _telegram.BookAsync(date, table, players, isDoubtful: true);

        var admin = await _api.CreateAdminAsync();
        await admin.PostAsync($"/api/messages/{messageId}/confirm", null).AssertRefusedAsync(HttpStatusCode.Conflict, outcome);

        await AssertStatusesAsync(date, GameStatus.NeedsReview);
        await using var db = _api.CreateDatabase();
        Assert.Equal(MessageStatus.NeedsReview, (await db.Messages.SingleAsync(row => row.Id == messageId)).Status);
    }

    [Fact]
    public async Task Message_does_not_take_a_table_booked_on_the_site()
    {
        var date = TelegramGames.PickDate();
        await AddDayAsync(new GameDayEntity { Date = date });
        await using (var db = _api.CreateDatabase())
        {
            db.Games.Add(new GameEntity { GameDate = date, TableNumber = 3, Status = GameStatus.Active, BookedAt = Monday });
            await db.SaveChangesAsync();
        }

        var messageId = await _telegram.BookAsync(date, 3, ["@i_first", "@j_first"], sentAt: Tuesday);

        await AssertStatusesAsync(date, GameStatus.Active, GameStatus.NeedsReview);
        await AssertProblemAsync("table_taken_on_site:3", messageId);
    }

    [Fact]
    public async Task Message_for_an_unknown_or_hidden_table_waits_for_review()
    {
        await using (var db = _api.CreateDatabase())
        {
            db.ClubTables.Add(new ClubTableEntity { Number = 50, IsHidden = true });
            await db.SaveChangesAsync();
        }
        var date = TelegramGames.PickDate();

        var unknownId = await _telegram.BookAsync(date, 99, ["@m_first", "@n_first"]);
        var hiddenId = await _telegram.BookAsync(date, 50, ["@m_second", "@n_second"]);

        await AssertStatusesAsync(date, GameStatus.NeedsReview, GameStatus.NeedsReview);
        await AssertProblemAsync("unknown_table:99", unknownId);
        await AssertProblemAsync("unknown_table:50", hiddenId);
    }

    [Theory]
    [InlineData(true, true, "day_cancelled")]
    [InlineData(false, false, "booking_closed")]
    public async Task Message_for_a_closed_day_waits_for_review(bool isCancelled, bool isBookingOpen, string problem)
    {
        var date = TelegramGames.PickDate();
        await AddDayAsync(new GameDayEntity { Date = date, IsCancelled = isCancelled, IsBookingOpen = isBookingOpen });

        var messageId = await _telegram.BookAsync(date, 3, ["@k_first", "@l_first"]);

        await AssertStatusesAsync(date, GameStatus.NeedsReview);
        await AssertProblemAsync(problem, messageId);
    }

    private async Task AddDayAsync(GameDayEntity day)
    {
        await using var db = _api.CreateDatabase();
        db.GameDays.Add(day);
        await db.SaveChangesAsync();
    }

    private async Task AssertStatusesAsync(DateOnly date, params GameStatus[] expected)
    {
        var games = await _telegram.GetGamesAsync(date);
        Assert.Equal(expected, games.Select(game => game.Status));
    }

    private async Task AssertProblemAsync(string problem, long messageId)
    {
        await using var db = _api.CreateDatabase();
        var message = await db.Messages.SingleAsync(row => row.Id == messageId);
        Assert.Equal(MessageStatus.NeedsReview, message.Status);
        Assert.Contains(problem, message.Problems);
    }

    private async Task AssertAnswerAsync(HttpStatusCode expected, long messageId, string action)
    {
        var admin = await _api.CreateAdminAsync();
        using var response = await admin.PostAsync($"/api/messages/{messageId}/{action}", null);
        Assert.Equal(expected, response.StatusCode);
    }
}
