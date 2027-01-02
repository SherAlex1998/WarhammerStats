using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using WarhammerStats.Api.Tests;
using WarhammerStats.Database;
using WarhammerStats.Database.Accounts;
using Xunit;

[assembly: AssemblyFixture(typeof(ApiFixture))]

namespace WarhammerStats.Api.Tests;

public sealed class ApiFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public DbContextOptions<StatsDbContext> DatabaseOptions =>
        new DbContextOptionsBuilder<StatsDbContext>().UseNpgsql(_database.GetConnectionString()).Options;

    public FakeTelegram Telegram { get; } = new();

    private WebApplicationFactory<Program> _development = null!;
    private WebApplicationFactory<Program> _production = null!;

    public async ValueTask InitializeAsync()
    {
        await _database.StartAsync();
        await Telegram.StartAsync();
        _development = CreateApi("Development");
        _production = CreateApi("Production");
    }

    public async ValueTask DisposeAsync()
    {
        await _development.DisposeAsync();
        await _production.DisposeAsync();
        await _database.DisposeAsync();
        await Telegram.DisposeAsync();
    }

    public HttpClient CreateVisitor()
    {
        return CreateClient(_development);
    }

    public HttpClient CreateProductionVisitor()
    {
        return CreateClient(_production);
    }

    public StatsDbContext CreateDatabase()
    {
        return new StatsDbContext(DatabaseOptions);
    }

    public async Task<TResult> RunAsync<TService, TResult>(Func<TService, Task<TResult>> action) where TService : notnull
    {
        await using var scope = _development.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<TService>());
    }

    public async Task<HttpClient> CreateAdminAsync()
    {
        var admin = CreateVisitor();
        var account = await admin.CreatePlayerAsync();
        await MakeAdminAsync(account.Id);
        return admin;
    }

    public async Task MakeAdminAsync(long accountId)
    {
        await using var db = CreateDatabase();
        await db.Accounts
            .Where(row => row.Id == accountId)
            .ExecuteUpdateAsync(update => update.SetProperty(row => row.Role, AccountRole.Admin));
    }

    private WebApplicationFactory<Program> CreateApi(string environment)
    {
        var api = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.UseSetting("ConnectionStrings:StatsDb", _database.GetConnectionString());
            builder.UseSetting("Telegram:BotToken", Telegram.Settings.BotToken);
            builder.UseSetting("Telegram:GroupId", Telegram.Settings.GroupId.ToString());
            builder.UseSetting("Telegram:TopicId", Telegram.Settings.TopicId.ToString());
            builder.UseSetting("Telegram:ApiAddress", Telegram.Settings.ApiAddress);
        });
        api.StartServer();
        return api;
    }

    private static HttpClient CreateClient(WebApplicationFactory<Program> api)
    {
        return api.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });
    }
}
