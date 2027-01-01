using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Database.Accounts;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class AccountListTests
{
    private readonly ApiFixture _api;

    public AccountListTests(ApiFixture api)
    {
        _api = api;
    }

    [Theory]
    [InlineData("артем розыск", "Артём Розыск")]
    [InlineData("  АРТЁМ   Розыск ", "Артём Розыск")]
    [InlineData("artem_list", "Артём Розыск")]
    [InlineData("@Artem_List", "Артём Розыск")]
    [InlineData("розыск", "Артём Розыск", "Зоя Розыск")]
    [InlineData("artem%list")]
    [InlineData("artemxlist")]
    public async Task Admin_finds_players_by_name_and_nickname(string query, params string[] expected)
    {
        await AddOnceAsync("Артём Розыск", "Artem_List");
        await AddOnceAsync("Зоя Розыск", "zoya_x");
        await AddOnceAsync("Скрытый Розыск", "hidden_list", isRegistered: false);
        var admin = await _api.CreateAdminAsync();

        var found = await GetAsync(admin, $"query={Uri.EscapeDataString(query)}");

        Assert.Equal(expected, found.Items.Select(account => account.Name));
        Assert.Equal(expected.Length, found.TotalCount);
    }

    [Fact]
    public async Task Players_come_in_pages_by_name()
    {
        for (var number = 1; number <= 5; number++)
        {
            await AddOnceAsync($"Страничный {number}", $"paged_{number}");
        }
        var admin = await _api.CreateAdminAsync();

        var second = await GetAsync(admin, "query=страничный&page=2&pageSize=2");
        var pastTheEnd = await GetAsync(admin, "query=страничный&page=99&pageSize=2");

        Assert.Equal(["Страничный 3", "Страничный 4"], second.Items.Select(account => account.Name));
        Assert.Equal((5, 3), (second.TotalCount, second.TotalPages));
        Assert.Equal((3, "Страничный 5"), (pastTheEnd.Page, pastTheEnd.Items.Single().Name));
        Assert.Equal("paged_5", pastTheEnd.Items.Single().SignIns.Single().Nickname);
        Assert.Equal(20, (await GetAsync(admin, "")).PageSize);
    }

    private static async Task<PaginatedResponse<AccountResponse>> GetAsync(HttpClient admin, string parameters)
    {
        using var response = await admin.GetAsync($"/api/accounts?{parameters}");
        return await response.ReadAsync<PaginatedResponse<AccountResponse>>();
    }

    private async Task AddOnceAsync(string name, string nickname, bool isRegistered = true)
    {
        await using var db = _api.CreateDatabase();
        var nameKey = PlayerName.BuildKey(name);
        if (db.Accounts.Any(row => row.NameKey == nameKey)) return;

        var account = new AccountEntity { Name = name, NameKey = nameKey, RegisteredAt = isRegistered ? DateTime.UtcNow : null };
        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        db.SignIns.Add(new SignInEntity
        {
            AccountId = account.Id, Method = SignInMethods.Telegram, ExternalId = $"list-{nickname}", Nickname = nickname,
        });
        await db.SaveChangesAsync();
    }
}
