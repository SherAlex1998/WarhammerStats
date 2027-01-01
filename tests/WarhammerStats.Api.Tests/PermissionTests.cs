using System.Net;
using System.Net.Http.Json;
using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Database.Accounts;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class PermissionTests
{
    private readonly ApiFixture _api;

    public PermissionTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Guest_sees_no_players_and_no_accounts()
    {
        var guest = _api.CreateVisitor();

        await AssertStatusAsync(HttpStatusCode.Unauthorized, guest.GetAsync("/api/players/1"));
        await AssertStatusAsync(HttpStatusCode.Unauthorized, guest.GetAsync("/api/accounts"));
        await AssertStatusAsync(HttpStatusCode.Unauthorized, ChangeRoleAsync(guest, 1, AccountRole.Admin));
        await AssertStatusAsync(HttpStatusCode.Unauthorized, guest.RegisterAsync("Гость"));
        var profile = new ProfileRequest { Name = "Гость", ShowsNickname = false };
        await AssertStatusAsync(HttpStatusCode.Unauthorized, guest.PutAsJsonAsync("/api/account", profile, ApiClient.Json));
    }

    [Fact]
    public async Task User_cannot_see_accounts_or_change_roles()
    {
        var user = _api.CreateVisitor();
        var account = await user.CreatePlayerAsync();

        await AssertStatusAsync(HttpStatusCode.Forbidden, user.GetAsync("/api/accounts"));
        await AssertStatusAsync(HttpStatusCode.Forbidden, ChangeRoleAsync(user, account.Id, AccountRole.Admin));
    }

    [Fact]
    public async Task New_role_works_without_signing_in_again()
    {
        var admin = _api.CreateVisitor();
        await _api.MakeAdminAsync((await admin.CreatePlayerAsync()).Id);
        var user = _api.CreateVisitor();
        var account = await user.CreatePlayerAsync();

        await AssertStatusAsync(HttpStatusCode.NoContent, ChangeRoleAsync(admin, account.Id, AccountRole.Admin));
        await AssertStatusAsync(HttpStatusCode.OK, user.GetAsync("/api/accounts"));

        await AssertStatusAsync(HttpStatusCode.NoContent, ChangeRoleAsync(admin, account.Id, AccountRole.User));
        await AssertStatusAsync(HttpStatusCode.Forbidden, user.GetAsync("/api/accounts"));
    }

    [Fact]
    public async Task Admin_cannot_change_their_own_role()
    {
        var admin = _api.CreateVisitor();
        var account = await admin.CreatePlayerAsync();
        await _api.MakeAdminAsync(account.Id);

        await AssertStatusAsync(HttpStatusCode.Conflict, ChangeRoleAsync(admin, account.Id, AccountRole.User));
        await AssertStatusAsync(HttpStatusCode.NotFound, ChangeRoleAsync(admin, 1_000_000, AccountRole.User));
    }

    [Fact]
    public async Task Hidden_nickname_is_never_sent_to_other_players()
    {
        var owner = _api.CreateVisitor();
        var hidden = await owner.CreatePlayerAsync();
        var nickname = hidden.SignIns.Single().Nickname!;
        var player = _api.CreateVisitor();
        await player.CreatePlayerAsync();

        using var hiddenResponse = await player.GetAsync($"/api/players/{hidden.Id}");
        Assert.DoesNotContain(nickname, await hiddenResponse.Content.ReadAsStringAsync());

        var openProfile = new ProfileRequest { Name = hidden.Name, ShowsNickname = true };
        using var update = await owner.PutAsJsonAsync("/api/account", openProfile, ApiClient.Json);
        update.EnsureSuccessStatusCode();
        using var openResponse = await player.GetAsync($"/api/players/{hidden.Id}");
        var openPlayer = await openResponse.ReadAsync<PlayerProfileResponse>();
        Assert.Equal(nickname, openPlayer.SignIns.Single().Nickname);
    }

    private static async Task<HttpResponseMessage> ChangeRoleAsync(HttpClient visitor, long accountId, AccountRole role)
    {
        return await visitor.PutAsJsonAsync($"/api/accounts/{accountId}/role", new ChangeRoleRequest { Role = role }, ApiClient.Json);
    }

    private static async Task AssertStatusAsync(HttpStatusCode expected, Task<HttpResponseMessage> request)
    {
        using var response = await request;
        Assert.Equal(expected, response.StatusCode);
    }
}
