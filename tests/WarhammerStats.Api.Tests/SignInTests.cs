using System.Net;
using System.Net.Http.Json;
using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Database.Accounts;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class SignInTests
{
    private readonly ApiFixture _api;

    public SignInTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Newcomer_registers_as_a_user_and_goes_to_the_requested_page()
    {
        var visitor = _api.CreateVisitor();

        var page = await visitor.SignInAsync("newcomer", "/booking?date=2027-01-02");
        Assert.Equal("/login?next=%2Fbooking%3Fdate%3D2027-01-02", page);
        using var before = await visitor.GetAsync("/api/account");
        Assert.Equal(HttpStatusCode.NoContent, before.StatusCode);

        using var response = await visitor.RegisterAsync("  Анна  Мария   Ли ");
        var account = await response.ReadAsync<AccountResponse>();

        Assert.Equal("Анна Мария Ли", account.Name);
        Assert.Equal(AccountRole.User, account.Role);
        Assert.Equal([Permission.Book], account.Permissions);
        using var after = await visitor.GetAsync("/api/account");
        Assert.Equal(account.Id, (await after.ReadAsync<AccountResponse>()).Id);
    }

    [Fact]
    public async Task Returning_player_keeps_the_changed_name()
    {
        var firstVisit = _api.CreateVisitor();
        await firstVisit.SignInAsync("player");
        using var registration = await firstVisit.RegisterAsync("Имя из Telegram");
        var registered = await registration.ReadAsync<AccountResponse>();
        var newProfile = new ProfileRequest { Name = "Своё имя", ShowsNickname = false };
        using var update = await firstVisit.PutAsJsonAsync("/api/account", newProfile, ApiClient.Json);
        update.EnsureSuccessStatusCode();

        var secondVisit = _api.CreateVisitor();
        var page = await secondVisit.SignInAsync("player", "/stats");

        Assert.Equal("/stats", page);
        using var response = await secondVisit.GetAsync("/api/account");
        var account = await response.ReadAsync<AccountResponse>();
        Assert.Equal(registered.Id, account.Id);
        Assert.Equal("Своё имя", account.Name);
        Assert.Equal("test_player", account.SignIns.Single().Nickname);
    }

    [Fact]
    public async Task Two_players_cannot_have_the_same_name()
    {
        var first = _api.CreateVisitor();
        await first.SignInAsync("newcomer");
        using var firstRegistration = await first.RegisterAsync("Тёзка Один");
        firstRegistration.EnsureSuccessStatusCode();

        var second = _api.CreateVisitor();
        await second.SignInAsync("newcomer");
        using var refused = await second.RegisterAsync(" тёзка  ОДИН");
        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        using var accepted = await second.RegisterAsync("Тёзка Два");
        accepted.EnsureSuccessStatusCode();

        var takenName = new ProfileRequest { Name = "Тёзка Один", ShowsNickname = false };
        using var update = await second.PutAsJsonAsync("/api/account", takenName, ApiClient.Json);
        Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Имя длиннее шестидесяти четырёх символов, такое сайт не примет никогда")]
    public async Task Wrong_name_is_refused(string name)
    {
        var visitor = _api.CreateVisitor();
        await visitor.SignInAsync("newcomer");

        using var response = await visitor.RegisterAsync(name);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("https://example.com")]
    [InlineData("//example.com")]
    [InlineData("/\\example.com")]
    public async Task Sign_in_never_leads_to_another_site(string next)
    {
        var visitor = _api.CreateVisitor();

        var page = await visitor.SignInAsync("newcomer", next);

        Assert.Equal("/login?next=%2Fprofile", page);
    }

    [Fact]
    public async Task Sign_out_ends_the_session()
    {
        var visitor = _api.CreateVisitor();
        await visitor.CreatePlayerAsync();

        using var signOut = await visitor.PostAsync("/api/sign-out", null);

        Assert.Equal(HttpStatusCode.NoContent, signOut.StatusCode);
        using var response = await visitor.GetAsync("/api/account");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Test_users_do_not_exist_in_production()
    {
        var visitor = _api.CreateProductionVisitor();

        using var methods = await visitor.GetAsync("/api/sign-in/methods");
        Assert.Empty(await methods.ReadAsync<List<string>>());
        using var testUser = await visitor.GetAsync("/api/sign-in/test/player");
        Assert.Equal(HttpStatusCode.NotFound, testUser.StatusCode);
        using var telegram = await visitor.GetAsync("/api/sign-in/telegram");
        Assert.Equal(HttpStatusCode.NotFound, telegram.StatusCode);
    }
}
