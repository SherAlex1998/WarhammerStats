using System.Net;
using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.UseCases.Accounts;
using WarhammerStats.Database.Accounts;
using WarhammerStats.Database.Games;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class HiddenAccountTests
{
    private readonly ApiFixture _api;
    private readonly TelegramGames _telegram;

    public HiddenAccountTests(ApiFixture api)
    {
        _api = api;
        _telegram = new TelegramGames(api);
    }

    [Fact]
    public async Task Player_named_by_nickname_finds_their_games_after_registration()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 1, ["я", "@Petr_One"], authorId: 1001, authorNickname: "ivan_one", authorName: "Иван Первый");
        var players = await GetPlayersAsync(date);

        var accountId = await RegisterAsync(1002, "petr_one", "Пётр");

        Assert.Equal(players[1].AccountId, accountId);
        Assert.NotEqual(players[0].AccountId, players[1].AccountId);
    }

    [Fact]
    public async Task Author_finds_their_games_even_with_a_new_nickname()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 1, ["@author_two", "@petr_two"], authorId: 2001, authorNickname: "author_two", authorName: "Автор Второй");
        var game = Assert.Single(await _telegram.GetGamesAsync(date));
        var players = await GetPlayersAsync(date);

        var accountId = await RegisterAsync(2001, "renamed_two", "Автор на сайте");

        Assert.Equal(accountId, players[0].AccountId);
        Assert.Equal(accountId, game.CreatedByAccountId);
    }

    [Fact]
    public async Task Two_hidden_accounts_of_one_person_become_one()
    {
        var firstDate = TelegramGames.PickDate();
        await _telegram.BookAsync(firstDate, 1, ["я", "@other_three"], authorId: 3001, authorNickname: "old_three", authorName: "Третий");
        var secondDate = TelegramGames.PickDate();
        await _telegram.BookAsync(secondDate, 1, ["@new_three", "@other_three"], authorId: 3002, authorNickname: "friend_three", authorName: "Друг");

        var accountId = await RegisterAsync(3001, "new_three", "Третий на сайте");

        Assert.Equal(accountId, (await GetPlayersAsync(firstDate))[0].AccountId);
        Assert.Equal(accountId, (await GetPlayersAsync(secondDate))[0].AccountId);
    }

    [Fact]
    public async Task Nickname_given_to_another_person_does_not_give_away_the_games()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 1, ["я", "@other_four"], authorId: 4001, authorNickname: "shared_four", authorName: "Прежний");

        var newOwnerId = await RegisterAsync(4002, "shared_four", "Новый владелец");

        Assert.NotEqual(newOwnerId, (await GetPlayersAsync(date))[0].AccountId);
    }

    [Fact]
    public async Task Hidden_account_does_not_hold_its_name_and_has_no_page()
    {
        var date = TelegramGames.PickDate();
        await _telegram.BookAsync(date, 1, ["я", "@other_five"], authorId: 5001, authorNickname: "five", authorName: "Имя Пять");
        var hiddenId = (await GetPlayersAsync(date))[0].AccountId;

        var visitor = _api.CreateVisitor();
        await visitor.SignInAsync("newcomer");
        using var registration = await visitor.RegisterAsync("Имя Пять");

        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);
        using var hiddenPage = await visitor.GetAsync($"/api/players/{hiddenId}");
        Assert.Equal(HttpStatusCode.NotFound, hiddenPage.StatusCode);
    }

    private async Task<List<GamePlayerEntity>> GetPlayersAsync(DateOnly date)
    {
        var game = Assert.Single(await _telegram.GetGamesAsync(date));
        return await _telegram.GetPlayersAsync(game.Id);
    }

    private async Task<long?> RegisterAsync(long telegramId, string nickname, string name)
    {
        var identity = new ExternalIdentity
        {
            Method = SignInMethods.Telegram,
            ExternalId = telegramId.ToString(),
            Nickname = nickname,
            Name = name,
        };
        var profile = new ProfileRequest { Name = name, ShowsNickname = false };
        return await _api.RunAsync<RegisterAccount, long?>(
            register => register.ExecuteAsync(identity, profile, CancellationToken.None));
    }
}
