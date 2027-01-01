using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using WarhammerStats.Api.Controllers.Requests.Games;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Club;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class BookingTests
{
    private readonly ApiFixture _api;
    private readonly BookingSlots _slots;

    public BookingTests(ApiFixture api)
    {
        _api = api;
        _slots = new BookingSlots(api);
    }

    [Fact]
    public async Task Player_books_a_table_and_everybody_sees_it()
    {
        var (date, table) = await _slots.PickAsync();
        var host = _api.CreateVisitor();
        var hostAccount = await host.CreatePlayerAsync();
        var other = _api.CreateVisitor();
        var otherAccount = await other.CreatePlayerAsync();

        var request = NewGame(date, table) with
        {
            FactionId = "orks",
            Opponents = [new PlayerRequest { AccountId = otherAccount.Id, FactionId = "necrons" }],
        };
        await AssertDoneAsync(host.PostAsJsonAsync("/api/games", request, ApiClient.Json));

        var game = await FindGameAsync(other, date, table);
        Assert.Equal(hostAccount.Id, game!.CreatedByAccountId);
        Assert.Equal([hostAccount.Name, otherAccount.Name], game.Players.Select(player => player.Name));
        Assert.Equal(["orks", "necrons"], game.Players.Select(player => player.FactionId));
        Assert.Contains(await GetMineAsync(other), mine => mine.Game.Id == game.Id);
    }

    [Fact]
    public async Task Opponent_named_by_nickname_gets_a_hidden_account_without_a_link()
    {
        var (date, table) = await _slots.PickAsync();
        var host = _api.CreateVisitor();
        await host.CreatePlayerAsync();

        var request = NewGame(date, table) with { Opponents = [new PlayerRequest { Nickname = "@New_Friend" }] };
        await AssertDoneAsync(host.PostAsJsonAsync("/api/games", request, ApiClient.Json));

        var opponent = (await FindGameAsync(host, date, table))!.Players[1];
        Assert.Equal("@New_Friend", opponent.Name);
        Assert.False(opponent.IsRegistered);
        using var response = await host.GetAsync("/api/players");
        var options = await response.ReadAsync<List<PlayerOptionResponse>>();
        Assert.Contains(options, option => option.Name == "@New_Friend" && !option.IsRegistered);
    }

    [Fact]
    public async Task Guest_sees_no_games_and_cannot_book()
    {
        var (date, table) = await _slots.PickAsync();
        var guest = _api.CreateVisitor();

        await AssertRefusedAsync(HttpStatusCode.Unauthorized, null, guest.GetAsync("/api/games"));
        await AssertRefusedAsync(HttpStatusCode.Unauthorized, null, guest.PostAsJsonAsync("/api/games", NewGame(date, table), ApiClient.Json));
        await AssertRefusedAsync(HttpStatusCode.Unauthorized, null, guest.PostAsync("/api/games/1/cancel", null));
    }

    [Fact]
    public async Task Only_one_of_many_simultaneous_bookings_takes_the_table()
    {
        var (date, table) = await _slots.PickAsync();
        var visitors = await CreatePlayersAsync(5);

        var attempts = visitors.Select(visitor => visitor.PostAsJsonAsync("/api/games", NewGame(date, table), ApiClient.Json));
        var responses = await Task.WhenAll(attempts);

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.NoContent);
        Assert.Equal(4, responses.Count(response => response.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Only_one_of_many_simultaneous_opponents_joins()
    {
        var (date, table) = await _slots.PickAsync();
        var host = _api.CreateVisitor();
        await host.CreatePlayerAsync();
        await AssertDoneAsync(host.PostAsJsonAsync("/api/games", NewGame(date, table), ApiClient.Json));
        var game = await FindGameAsync(host, date, table);
        var visitors = await CreatePlayersAsync(5);

        var attempts = visitors.Select(visitor => JoinAsync(visitor, game!.Id));
        var responses = await Task.WhenAll(attempts);

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.NoContent);
        Assert.Equal(2, (await FindGameAsync(host, date, table))!.Players.Count);
    }

    [Fact]
    public async Task Pair_is_joined_only_by_a_pair()
    {
        var (date, table) = await _slots.PickAsync();
        var host = _api.CreateVisitor();
        await host.CreatePlayerAsync();
        var request = NewGame(date, table) with { OpponentsNeeded = 2, Partner = new PlayerRequest { Nickname = "partner_one" } };
        await AssertDoneAsync(host.PostAsJsonAsync("/api/games", request, ApiClient.Json));
        var game = await FindGameAsync(host, date, table);
        var opponent = _api.CreateVisitor();
        await opponent.CreatePlayerAsync();

        await AssertRefusedAsync(HttpStatusCode.BadRequest, "GameIsWrong", JoinAsync(opponent, game!.Id));
        await AssertRefusedAsync(
            HttpStatusCode.BadRequest, "PlayerIsRepeated", JoinAsync(opponent, game.Id, new PlayerRequest { Nickname = "partner_one" }));
        await AssertDoneAsync(JoinAsync(opponent, game.Id, new PlayerRequest { Nickname = "partner_two" }));

        Assert.Equal([1, 1, 2, 2], (await FindGameAsync(host, date, table))!.Players.Select(player => player.Side!.Value));
    }

    [Fact]
    public async Task Opponent_leaves_and_the_host_cancels()
    {
        var (date, table) = await _slots.PickAsync();
        var host = _api.CreateVisitor();
        await host.CreatePlayerAsync();
        await AssertDoneAsync(host.PostAsJsonAsync("/api/games", NewGame(date, table), ApiClient.Json));
        var game = await FindGameAsync(host, date, table);
        await AssertRefusedAsync(HttpStatusCode.BadRequest, "PlayerIsRepeated", JoinAsync(host, game!.Id));
        var opponent = _api.CreateVisitor();
        await opponent.CreatePlayerAsync();
        await AssertDoneAsync(JoinAsync(opponent, game.Id));

        await AssertDoneAsync(CancelAsync(opponent, game.Id));
        Assert.Single((await FindGameAsync(host, date, table))!.Players);

        await AssertDoneAsync(CancelAsync(host, game.Id));
        Assert.Null(await FindGameAsync(host, date, table));
        await AssertRefusedAsync(HttpStatusCode.NotFound, "GameNotFound", CancelAsync(host, game.Id));
        await AssertDoneAsync(opponent.PostAsJsonAsync("/api/games", NewGame(date, table), ApiClient.Json));
    }

    [Fact]
    public async Task Another_players_game_is_cancelled_only_by_an_admin()
    {
        var (date, table) = await _slots.PickAsync();
        var host = _api.CreateVisitor();
        await host.CreatePlayerAsync();
        await AssertDoneAsync(host.PostAsJsonAsync("/api/games", NewGame(date, table), ApiClient.Json));
        var game = await FindGameAsync(host, date, table);
        var stranger = _api.CreateVisitor();
        var strangerAccount = await stranger.CreatePlayerAsync();

        await AssertRefusedAsync(HttpStatusCode.Forbidden, "NotAllowed", CancelAsync(stranger, game!.Id));
        await _api.MakeAdminAsync(strangerAccount.Id);
        await AssertDoneAsync(CancelAsync(stranger, game.Id));
    }

    [Fact]
    public async Task Closed_day_and_closed_table_are_refused()
    {
        var today = ClubCalendar.GetToday();
        var cancelledDay = today.AddDays(28);
        var closedDay = today.AddDays(29);
        var tooFar = today.AddDays(31);
        await _slots.SaveDayAsync(new GameDayEntity { Date = cancelledDay, IsCancelled = true });
        await _slots.SaveDayAsync(new GameDayEntity { Date = closedDay, IsBookingOpen = false });
        await _slots.SaveDayAsync(new GameDayEntity { Date = tooFar });
        var (date, _) = await _slots.PickAsync();
        var visitor = _api.CreateVisitor();
        await visitor.CreatePlayerAsync();

        foreach (var wrongDate in new[] { cancelledDay, closedDay, tooFar, today.AddDays(-1) })
        {
            var request = NewGame(wrongDate, 1);
            await AssertRefusedAsync(HttpStatusCode.Conflict, "DayIsClosed", visitor.PostAsJsonAsync("/api/games", request, ApiClient.Json));
        }
        var unknownTable = NewGame(date, 99);
        await AssertRefusedAsync(HttpStatusCode.Conflict, "TableIsClosed", visitor.PostAsJsonAsync("/api/games", unknownTable, ApiClient.Json));
    }

    [Fact]
    public async Task Wrong_games_are_refused()
    {
        var (date, table) = await _slots.PickAsync();
        var visitor = _api.CreateVisitor();
        await visitor.CreatePlayerAsync();
        var friend = new PlayerRequest { Nickname = "friend_six" };
        var game = NewGame(date, table);
        BookGameRequest[] wrongGames =
        [
            game with { SystemId = "Chess" },
            game with { FactionId = "kt_kommandos" },
            game with { SystemId = "KillTeam", Points = 2000 },
            game with { Points = 5 },
            game with { OpponentsNeeded = 3 },
            game with { SystemId = "AoS", Partner = friend },
            game with { SystemId = "AoS", OpponentsNeeded = 2 },
            game with { OpponentsNeeded = 2, Opponents = [friend] },
        ];

        foreach (var wrongGame in wrongGames)
        {
            await AssertRefusedAsync(HttpStatusCode.BadRequest, "GameIsWrong", visitor.PostAsJsonAsync("/api/games", wrongGame, ApiClient.Json));
        }
        foreach (var unknown in new[] { new PlayerRequest(), new PlayerRequest { Nickname = "Тимур" }, new PlayerRequest { AccountId = 1_000_000 } })
        {
            var request = game with { Opponents = [unknown] };
            await AssertRefusedAsync(HttpStatusCode.BadRequest, "PlayerNotFound", visitor.PostAsJsonAsync("/api/games", request, ApiClient.Json));
        }
        Assert.Null(await FindGameAsync(visitor, date, table));
    }

    [Fact]
    public async Task Player_sees_that_the_day_is_cancelled()
    {
        var date = ClubCalendar.GetToday().AddDays(27);
        await _slots.SaveDayAsync(new GameDayEntity { Date = date });
        var visitor = _api.CreateVisitor();
        await visitor.CreatePlayerAsync();
        await AssertDoneAsync(visitor.PostAsJsonAsync("/api/games", NewGame(date, 1), ApiClient.Json));

        await _slots.SaveDayAsync(new GameDayEntity { Date = date, IsCancelled = true, Comment = "Помещение занято" });

        var mine = Assert.Single(await GetMineAsync(visitor));
        Assert.True(mine.IsDayCancelled);
        Assert.Equal("Помещение занято", mine.CancelReason);
        Assert.Null(await FindGameAsync(visitor, date, 1));
    }

    private static BookGameRequest NewGame(DateOnly date, int table)
    {
        return new BookGameRequest
        {
            GameDate = date,
            TableNumber = table,
            SystemId = "WH40K",
            Points = 2000,
            OpponentsNeeded = 1,
            Opponents = [],
        };
    }

    private async Task<List<HttpClient>> CreatePlayersAsync(int count)
    {
        var visitors = new List<HttpClient>();
        for (var i = 0; i < count; i++)
        {
            var visitor = _api.CreateVisitor();
            await visitor.CreatePlayerAsync();
            visitors.Add(visitor);
        }
        return visitors;
    }

    private static async Task<HttpResponseMessage> JoinAsync(HttpClient visitor, long gameId, PlayerRequest? partner = null)
    {
        return await visitor.PostAsJsonAsync($"/api/games/{gameId}/join", new JoinGameRequest { Partner = partner }, ApiClient.Json);
    }

    private static async Task<HttpResponseMessage> CancelAsync(HttpClient visitor, long gameId)
    {
        return await visitor.PostAsync($"/api/games/{gameId}/cancel", null);
    }

    private static async Task<GameResponse?> FindGameAsync(HttpClient visitor, DateOnly date, int table)
    {
        using var response = await visitor.GetAsync("/api/games");
        var games = await response.ReadAsync<List<GameResponse>>();
        return games.SingleOrDefault(game => game.GameDate == date && game.TableNumber == table);
    }

    private static async Task<List<MyGameResponse>> GetMineAsync(HttpClient visitor)
    {
        using var response = await visitor.GetAsync("/api/games/mine");
        return await response.ReadAsync<List<MyGameResponse>>();
    }

    private static async Task AssertDoneAsync(Task<HttpResponseMessage> request)
    {
        using var response = await request;
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private static async Task AssertRefusedAsync(HttpStatusCode expected, string? outcome, Task<HttpResponseMessage> request)
    {
        using var response = await request;
        Assert.Equal(expected, response.StatusCode);
        if (outcome is null) return;

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(outcome, problem.GetProperty("title").GetString());
    }
}
