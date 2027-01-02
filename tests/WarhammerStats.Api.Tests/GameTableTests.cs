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
    public async Task Later_message_of_the_same_people_takes_the_table()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 3, ["@a_host", "@b_first"], sentAt: Tuesday);
        await _telegram.BookAsync(date, 3, ["@A_Host", "@b_second"], sentAt: Tuesday.AddHours(1));
        await _telegram.BookAsync(date, 3, ["@a_host", "@b_third"], sentAt: Monday);

        await AssertStatusesAsync(date, GameStatus.Replaced, GameStatus.Active, GameStatus.Replaced);
    }

    [Fact]
    public async Task Author_corrects_their_registration_of_other_people()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 3, ["@o_first", "@p_first"], authorId: 7001, sentAt: Monday);
        await _telegram.BookAsync(date, 3, ["@o_second", "@p_second"], authorId: 7001, sentAt: Tuesday);

        await AssertStatusesAsync(date, GameStatus.Replaced, GameStatus.Active);
    }

    [Fact]
    public async Task Other_people_do_not_take_a_table_booked_in_Telegram()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 3, ["я", "@q_first"], authorId: 7002, authorNickname: "r_first", sentAt: Monday);
        var refusedId = await _telegram.BookAsync(date, 3, ["я", "@q_second"], authorId: 7003, authorNickname: "r_second", sentAt: Tuesday);

        await AssertStatusesAsync(date, GameStatus.Active);
        Assert.Equal(MessageStatus.TableTaken, (await GetMessageAsync(refusedId)).Status);
    }

    [Fact]
    public async Task Rejected_game_frees_the_table_and_the_replaced_one_does_not_return()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 3, ["@c_host", "@d_first"], sentAt: Monday);
        var laterId = await _telegram.BookAsync(date, 3, ["@c_host", "@d_second"], sentAt: Tuesday);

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
        Assert.Equal(MessageStatus.NeedsReview, (await GetMessageAsync(messageId)).Status);
    }

    [Fact]
    public async Task Message_does_not_take_a_table_booked_on_the_site()
    {
        var date = TelegramGames.PickDate();
        await BookOnSiteAsync(date);

        var messageId = await _telegram.BookAsync(date, 3, ["@i_first", "@j_first"], sentAt: Tuesday);

        await AssertStatusesAsync(date, GameStatus.Active);
        Assert.Equal(MessageStatus.TableTaken, (await GetMessageAsync(messageId)).Status);
    }

    [Theory]
    [InlineData("table_not_in_text:3")]
    [InlineData("several_days:Saturday|Sunday")]
    public async Task Message_with_a_doubtful_place_is_not_refused(string problem)
    {
        var date = TelegramGames.PickDate();
        await BookOnSiteAsync(date);

        var messageId = await _telegram.BookAsync(date, 3, ["@s_first", "@t_first"], isDoubtful: true, problem: problem);

        await AssertStatusesAsync(date, GameStatus.Active, GameStatus.NeedsReview);
        await AssertProblemAsync("table_taken:3", messageId);
        await AssertProblemAsync(problem, messageId);
    }

    [Fact]
    public async Task Message_with_other_doubts_is_refused_too()
    {
        var date = TelegramGames.PickDate();
        await BookOnSiteAsync(date);

        var messageId = await _telegram.BookAsync(
            date, 3, ["@u_first", "Тимур"], isDoubtful: true, problem: "player_without_nickname:Тимур");

        await AssertStatusesAsync(date, GameStatus.Active);
        Assert.Equal(MessageStatus.TableTaken, (await GetMessageAsync(messageId)).Status);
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

    private async Task BookOnSiteAsync(DateOnly date)
    {
        await AddDayAsync(new GameDayEntity { Date = date });
        await using var db = _api.CreateDatabase();
        db.Games.Add(new GameEntity { GameDate = date, TableNumber = 3, Status = GameStatus.Active, BookedAt = Monday });
        await db.SaveChangesAsync();
    }

    private async Task<MessageEntity> GetMessageAsync(long messageId)
    {
        await using var db = _api.CreateDatabase();
        return await db.Messages.AsNoTracking().SingleAsync(row => row.Id == messageId);
    }

    private async Task AssertStatusesAsync(DateOnly date, params GameStatus[] expected)
    {
        var games = await _telegram.GetGamesAsync(date);
        Assert.Equal(expected, games.Select(game => game.Status));
    }

    private async Task AssertProblemAsync(string problem, long messageId)
    {
        var message = await GetMessageAsync(messageId);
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
