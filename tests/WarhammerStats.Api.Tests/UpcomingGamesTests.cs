using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Controllers.Responses.Messages;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class UpcomingGamesTests
{
    private readonly ApiFixture _api;
    private readonly TelegramGames _telegram;

    public UpcomingGamesTests(ApiFixture api)
    {
        _api = api;
        _telegram = new TelegramGames(api);
    }

    [Fact]
    public async Task Every_game_has_its_own_players_and_author()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 5, ["я", "@o_first"], authorId: 7001, authorNickname: "author_a", authorName: "Автор А", isDoubtful: true);
        await _telegram.BookAsync(date, 2, ["@o_second", "я"], authorId: 7002, authorNickname: null, authorName: "Автор Б", isDoubtful: true);
        await _telegram.BookAsync(date, 4, ["я", "@o_third"], authorId: 7003, authorNickname: "author_c", authorName: "Автор В");
        await _telegram.BookAsync(date, 1, ["@o_fourth", "@o_fifth"]);

        using var response = await _api.CreateVisitor().GetAsync("/api/registrations/upcoming");
        var upcoming = await response.ReadAsync<UpcomingRegistrationsResponse>();

        Assert.Equal(["2: @o_second, Автор Б", "5: @author_a, @o_first"], Describe(upcoming.NeedsReview, date));
        Assert.Equal(["1: @o_fourth, @o_fifth", "4: Автор В, @o_third"], Describe(upcoming.Accepted, date));
    }

    [Fact]
    public async Task Message_shows_only_its_own_games()
    {
        var date = TelegramGames.PickDate();
        var firstId = await _telegram.BookAsync(date, 6, ["@p_first", "@p_second"]);
        var secondId = await _telegram.BookAsync(date, 7, ["@p_third", "@p_fourth"]);

        var admin = await _api.CreateAdminAsync();
        using var firstResponse = await admin.GetAsync($"/api/messages/{firstId}");
        using var secondResponse = await admin.GetAsync($"/api/messages/{secondId}");

        var first = await firstResponse.ReadAsync<MessageResponse>();
        var second = await secondResponse.ReadAsync<MessageResponse>();
        Assert.Equal(["6: @p_first, @p_second"], Describe(first.Registrations, date));
        Assert.Equal(["7: @p_third, @p_fourth"], Describe(second.Registrations, date));
    }

    private static List<string> Describe(List<GameResponse> games, DateOnly date)
    {
        var descriptions = new List<string>();
        foreach (var game in games.Where(game => game.GameDate == date))
        {
            var names = game.Players.Select(player => player.Name);
            descriptions.Add($"{game.TableNumber}: {string.Join(", ", names)}");
        }
        return descriptions;
    }
}
