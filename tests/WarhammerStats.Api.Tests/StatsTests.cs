using System.Net;
using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.Services;
using WarhammerStats.Database.Games;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class StatsTests
{
    private readonly ApiFixture _api;
    private readonly PastGames _past;

    public StatsTests(ApiFixture api)
    {
        _api = api;
        _past = new PastGames(api);
    }

    [Fact]
    public async Task Summary_counts_only_played_games_of_the_system()
    {
        var month = PastGames.PickMonth();
        var ann = await _past.AddAccountAsync("Анна Сводка");
        var boris = await _past.AddAccountAsync("Борис Сводка");
        var clara = await _past.AddAccountAsync("Клара Сводка");
        await _past.AddDuelAsync(month, 1, ann, "orks", boris, "necrons");
        await _past.AddDuelAsync(month, 2, clara, "orks", boris, "orks");
        await _past.AddDuelAsync(month.AddDays(1), 1, boris, "necrons", ann, "orks");
        await _past.AddDuelAsync(month.AddDays(1), 2, ann, null, clara, "necrons");
        await _past.AddDuelAsync(month.AddDays(1), 3, ann, "kt_kommandos", clara, "kt_kommandos", "KillTeam");
        await _past.AddDuelAsync(month.AddDays(1), 4, ann, "orks", clara, "orks", "WH40K", GameStatus.Cancelled);
        await _past.AddDuelAsync(month.AddDays(1), 4, ann, "orks", clara, "orks", "WH40K", GameStatus.NeedsReview);
        await _past.AddDuelAsync(month.AddDays(2), 1, ann, "orks", clara, "orks");
        await _past.SaveDayAsync(month.AddDays(2), true);
        await _past.AddAsync(
            month.AddDays(3), 1, "WH40K", GameStatus.Active, new GamePlayerEntity { AccountId = ann, Side = 1, FactionId = "orks" });

        var summary = await GetSummaryAsync(await CreateUserAsync(), month);

        Assert.Equal((4, 3, 8), (summary.GameCount, summary.PlayerCount, summary.ParticipantCount));
        Assert.Equal(
            ["orks 4 in 3", "necrons 3 in 3"],
            summary.Factions.Select(item => $"{item.FactionId} {item.PlayerCount} in {item.GameCount}"));
        Assert.Equal(
            ["necrons-orks 2", "orks-orks 1"],
            summary.Matchups.Select(item => $"{item.FirstFactionId}-{item.SecondFactionId} {item.GameCount}"));
        Assert.Equal([(month, 2), (month.AddDays(1), 2)], summary.GameDays.Select(day => (day.Date, day.GameCount)));
        Assert.Equal(
            ["Анна Сводка 3 orks", "Борис Сводка 3 necrons", "Клара Сводка 2 necrons"],
            summary.ActivePlayers.Select(item => $"{item.Player.Name} {item.GameCount} {item.FavouriteFactionId}"));
        var rivals = summary.Rivals[0];
        Assert.Equal(("Анна Сводка", "Борис Сводка", 2), (rivals.First.Name, rivals.Second.Name, rivals.GameCount));
    }

    [Fact]
    public async Task Team_games_have_no_matchups_and_no_rivals()
    {
        var month = PastGames.PickMonth();
        var first = await _past.AddAccountAsync("Первый Пары");
        var second = await _past.AddAccountAsync("Второй Пары");
        var third = await _past.AddAccountAsync("Третий Пары");
        await _past.AddAsync(
            month, 1, "WH40K", GameStatus.Active,
            new GamePlayerEntity { AccountId = first, Side = 1, FactionId = "orks" },
            new GamePlayerEntity { AccountId = second, Side = 2, FactionId = "necrons" },
            new GamePlayerEntity { AccountId = third, Side = 2, FactionId = "necrons" });

        var summary = await GetSummaryAsync(await CreateUserAsync(), month);

        Assert.Equal((1, 3), (summary.GameCount, summary.PlayerCount));
        Assert.Empty(summary.Matchups);
        Assert.Empty(summary.Rivals);
    }

    [Fact]
    public async Task Guest_gets_no_names_of_unregistered_players()
    {
        var month = PastGames.PickMonth();
        var registered = await _past.AddAccountAsync("Имя На Сайте");
        var fromTelegram = await _past.AddAccountAsync("Secret Name", isRegistered: false);
        var nicknameOnly = await _past.AddAccountAsync("@secret_nick", isRegistered: false);
        await _past.AddDuelAsync(month, 1, registered, "orks", fromTelegram, "necrons");
        await _past.AddDuelAsync(month, 2, registered, "orks", nicknameOnly, "necrons");
        var guest = _api.CreateVisitor();
        var user = await CreateUserAsync();

        Assert.Equal(["Имя На Сайте", "", ""], await GetActiveNamesAsync(guest, month));
        Assert.Equal(["Имя На Сайте", "", "Имя На Сайте", ""], await GetPlayerNamesAsync(guest, month, ""));
        Assert.Empty(await GetPlayerNamesAsync(guest, month, "&query=secret"));

        Assert.Equal(["Имя На Сайте", "Secret Name", "@secret_nick"], await GetActiveNamesAsync(user, month));
        Assert.Equal(["Имя На Сайте", "@secret_nick"], await GetPlayerNamesAsync(user, month, "&query=secret_nick"));
    }

    [Fact]
    public async Task Guest_cannot_open_player_pages()
    {
        var player = await _past.AddAccountAsync("Закрытая Страница");
        var guest = _api.CreateVisitor();

        await guest.GetAsync($"/api/players/{player}").AssertRefusedAsync(HttpStatusCode.Unauthorized);
        await guest.GetAsync($"/api/players/{player}/games").AssertRefusedAsync(HttpStatusCode.Unauthorized);
        await guest.GetAsync($"/api/players/{player}/stats").AssertRefusedAsync(HttpStatusCode.Unauthorized);
        await guest.GetAsync("/api/stats/summary").AssertRefusedAsync(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("артем", 1, 2)]
    [InlineData("АРТЁМ", 1, 2)]
    [InlineData("necrons", 1)]
    [InlineData("некроны", 1)]
    [InlineData("ксеносы", 1, 2)]
    [InlineData("килтим", 3)]
    [InlineData("kill team", 3)]
    [InlineData("артем некроны", 1)]
    [InlineData("  зинаида   орки ", 2)]
    [InlineData("артем килтим")]
    [InlineData("", 1, 2, 3)]
    public async Task Search_understands_players_factions_and_systems(string query, params int[] tables)
    {
        var month = PastGames.PickMonth();
        var artem = await _past.AddAccountAsync("Артём Поиск");
        var zina = await _past.AddAccountAsync("Зинаида Поиск");
        var gleb = await _past.AddAccountAsync("Глеб Поиск");
        await _past.AddDuelAsync(month, 1, artem, "necrons", gleb, "death_guard");
        await _past.AddDuelAsync(month, 2, artem, null, zina, "orks");
        await _past.AddDuelAsync(month, 3, zina, null, gleb, null, "KillTeam");

        var found = await GetGamesAsync(await CreateUserAsync(), month, $"&query={Uri.EscapeDataString(query)}");

        Assert.Equal(tables, found.Games.Select(game => game.TableNumber!.Value));
        Assert.Equal(tables.Length, found.GameCount);
    }

    [Fact]
    public async Task Hidden_nickname_is_not_found_by_search()
    {
        var month = PastGames.PickMonth();
        var visitor = _api.CreateVisitor();
        var account = await visitor.CreatePlayerAsync();
        var rival = await _past.AddAccountAsync("Соперник Ника");
        await _past.AddDuelAsync(month, 1, account.Id, null, rival, null);

        var found = await GetGamesAsync(visitor, month, $"&query={account.SignIns.Single().Nickname}");

        Assert.Empty(found.Games);
        Assert.Equal((0, 1, 1), (found.GameCount, found.Page, found.PageCount));
    }

    [Fact]
    public async Task Pages_hold_whole_days_from_the_newest()
    {
        var month = PastGames.PickMonth();
        var first = await _past.AddAccountAsync("Первый Страниц");
        var second = await _past.AddAccountAsync("Второй Страниц");
        for (var day = 0; day < 4; day++)
        {
            for (var table = 1; table <= 8; table++)
            {
                await _past.AddDuelAsync(month.AddDays(day), table, first, null, second, null);
            }
        }
        var user = await CreateUserAsync();

        var firstPage = await GetGamesAsync(user, month, "&page=1");
        var lastPage = await GetGamesAsync(user, month, "&page=99");

        Assert.Equal((32, 2, 24), (firstPage.GameCount, firstPage.PageCount, firstPage.Games.Count));
        Assert.Equal(month.AddDays(3), firstPage.Games[0].GameDate);
        Assert.Equal(1, firstPage.Games[0].TableNumber);
        Assert.Equal((2, 8), (lastPage.Page, lastPage.Games.Count));
        Assert.All(lastPage.Games, game => Assert.Equal(month, game.GameDate));
    }

    [Fact]
    public async Task Player_page_shows_games_and_favourites()
    {
        var month = PastGames.PickMonth();
        var hero = await _past.AddAccountAsync("Герой Страницы");
        var friend = await _past.AddAccountAsync("Друг Страницы", isRegistered: false);
        var other = await _past.AddAccountAsync("Другой Страницы");
        await _past.AddDuelAsync(month, 1, hero, "orks", friend, "necrons");
        await _past.AddDuelAsync(month.AddDays(1), 1, friend, "necrons", hero, "orks");
        await _past.AddDuelAsync(month.AddDays(1), 2, hero, "necrons", other, null);
        await _past.AddDuelAsync(month.AddDays(1), 3, friend, "necrons", other, null);
        await _past.AddDuelAsync(ClubCalendar.GetToday(), 70, hero, "necrons", other, null);
        var user = await CreateUserAsync();

        using var gamesResponse = await user.GetAsync($"/api/players/{hero}/games");
        using var statsResponse = await user.GetAsync($"/api/players/{hero}/stats");
        var games = await gamesResponse.ReadAsync<PlayedGamesResponse>();
        var stats = await statsResponse.ReadAsync<PlayerStatsResponse>();

        Assert.Equal([1, 2, 1], games.Games.Select(game => game.TableNumber!.Value));
        Assert.Equal((3, "orks"), (stats.GameCount, stats.FavouriteFactionId));
        Assert.Equal(("Друг Страницы", false), (stats.FrequentRival!.Name, stats.FrequentRival.IsRegistered));
        await user.GetAsync($"/api/players/{friend}/games").AssertRefusedAsync(HttpStatusCode.NotFound);
        await user.GetAsync($"/api/players/{friend}/stats").AssertRefusedAsync(HttpStatusCode.NotFound);
    }

    private async Task<HttpClient> CreateUserAsync()
    {
        var user = _api.CreateVisitor();
        await user.CreatePlayerAsync();
        return user;
    }

    private static string SummaryUrl(DateOnly month)
    {
        return $"/api/stats/summary?systemId=WH40K&{Range(month)}";
    }

    private static string Range(DateOnly month)
    {
        return $"from={month:yyyy-MM-dd}&to={month.AddMonths(1).AddDays(-1):yyyy-MM-dd}";
    }

    private static async Task<StatsSummaryResponse> GetSummaryAsync(HttpClient visitor, DateOnly month)
    {
        using var response = await visitor.GetAsync(SummaryUrl(month));
        return await response.ReadAsync<StatsSummaryResponse>();
    }

    private static async Task<PlayedGamesResponse> GetGamesAsync(HttpClient visitor, DateOnly month, string more)
    {
        using var response = await visitor.GetAsync($"/api/stats/games?{Range(month)}{more}");
        return await response.ReadAsync<PlayedGamesResponse>();
    }

    private static async Task<List<string>> GetActiveNamesAsync(HttpClient visitor, DateOnly month)
    {
        var summary = await GetSummaryAsync(visitor, month);
        return summary.ActivePlayers.Select(item => item.Player.Name).ToList();
    }

    private static async Task<List<string>> GetPlayerNamesAsync(HttpClient visitor, DateOnly month, string more)
    {
        var found = await GetGamesAsync(visitor, month, more);
        return found.Games.SelectMany(game => game.Players).Select(player => player.Name).ToList();
    }
}
