using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using WarhammerStats.Api;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Api.Services.Stats;
using WarhammerStats.Api.UseCases.Accounts;
using WarhammerStats.Api.UseCases.Club;
using WarhammerStats.Api.UseCases.Games;
using WarhammerStats.Api.UseCases.Messages;
using WarhammerStats.Api.UseCases.News;
using WarhammerStats.Api.UseCases.Stats;
using WarhammerStats.Database;
using WarhammerStats.Database.Accounts;
using WarhammerStats.Database.Games;
using WarhammerStats.TelegramBot;

Console.OutputEncoding = Encoding.UTF8;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});

var connectionString = builder.Configuration.GetConnectionString("StatsDb");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Database connection string is not set: ConnectionStrings:StatsDb");
}

builder.Services.AddDbContext<StatsDbContext>(options => options.UseNpgsql(connectionString));

var telegramSettings = builder.Configuration.GetSection("Telegram").Get<TelegramSettings>() ?? new TelegramSettings();
builder.Services.AddSingleton(telegramSettings);
builder.Services.AddSingleton<GroupMessenger>();

builder.Services.AddScoped<PlayerAccounts>();
builder.Services.AddScoped<GameBooking>();

builder.Services.AddScoped<MessageRepository>();
builder.Services.AddScoped<GameRepository>();
builder.Services.AddScoped<ReferenceDataRepository>();
builder.Services.AddScoped<GameDayRepository>();
builder.Services.AddScoped<ClubTableRepository>();
builder.Services.AddScoped<AccountRepository>();
builder.Services.AddScoped<NewsRepository>();

builder.Services.AddScoped<GameResponseBuilder>();
builder.Services.AddScoped<GameAnnouncer>();
builder.Services.AddScoped<BookingRules>();
builder.Services.AddScoped<PlayerFinder>();
builder.Services.AddScoped<MessageResponseBuilder>();
builder.Services.AddScoped<AccountResponseBuilder>();
builder.Services.AddScoped<PlayedGameLoader>();
builder.Services.AddScoped<PlayerNames>();
builder.Services.AddScoped<GameSearch>();
builder.Services.AddScoped<GamePages>();

builder.Services.AddScoped<ReceiveMessage>();
builder.Services.AddScoped<GetMessageList>();
builder.Services.AddScoped<GetMessage>();
builder.Services.AddScoped<CorrectGame>();
builder.Services.AddScoped<ConfirmMessage>();
builder.Services.AddScoped<RejectMessage>();
builder.Services.AddScoped<RetryMessage>();
builder.Services.AddScoped<GetUpcomingRegistrations>();
builder.Services.AddScoped<GetGames>();
builder.Services.AddScoped<GetMyGames>();
builder.Services.AddScoped<BookGame>();
builder.Services.AddScoped<JoinGame>();
builder.Services.AddScoped<CancelGame>();
builder.Services.AddScoped<GetPlayerOptions>();
builder.Services.AddScoped<GetFactions>();
builder.Services.AddScoped<GetSystems>();
builder.Services.AddScoped<GetGameDays>();
builder.Services.AddScoped<GetGameDaysForAdmin>();
builder.Services.AddScoped<AddGameDay>();
builder.Services.AddScoped<UpdateGameDay>();
builder.Services.AddScoped<GetTables>();
builder.Services.AddScoped<AddTable>();
builder.Services.AddScoped<HideTable>();
builder.Services.AddScoped<ChangeTableImage>();
builder.Services.AddScoped<AddMissingGameDays>();
builder.Services.AddScoped<CompleteSignIn>();
builder.Services.AddScoped<RegisterAccount>();
builder.Services.AddScoped<GetAccount>();
builder.Services.AddScoped<GetAccounts>();
builder.Services.AddScoped<GetPlayer>();
builder.Services.AddScoped<UpdateProfile>();
builder.Services.AddScoped<ChangeRole>();
builder.Services.AddScoped<GetStatsSummary>();
builder.Services.AddScoped<GetPlayedGames>();
builder.Services.AddScoped<GetPlayerGames>();
builder.Services.AddScoped<GetPlayerStats>();
builder.Services.AddScoped<GetNews>();
builder.Services.AddScoped<AddNewsPost>();
builder.Services.AddScoped<UpdateNewsPost>();
builder.Services.AddScoped<DeleteNewsPost>();
builder.Services.AddScoped<ChangeNewsImage>();
builder.Services.AddScoped<RemoveNewsImage>();

builder.Services.AddHostedService<GameDayWorker>();

builder.AddAuth();

builder.Services
    .AddControllers()
    .AddJsonOptions(options => ConfigureJson(options.JsonSerializerOptions));

builder.Services.ConfigureHttpJsonOptions(options => ConfigureJson(options.SerializerOptions));
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseForwardedHeaders();
UseImages(app, ImageFolder.Tables);
UseImages(app, ImageFolder.News);
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "docs";
    options.SwaggerEndpoint("/openapi/v1.json", "Warhammer Tashkent");
    options.SupportedSubmitMethods();
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapOpenApi();

await ApplyMigrationsAsync(app);
await app.RunAsync();

static void ConfigureJson(JsonSerializerOptions options)
{
    options.Converters.Add(new JsonStringEnumConverter());
    options.NumberHandling = JsonNumberHandling.Strict;
}

static void UseImages(WebApplication app, ImageFolder folder)
{
    Directory.CreateDirectory(folder.DiskPath);
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(folder.DiskPath),
        RequestPath = folder.UrlPath,
        OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable",
    });
}

static async Task ApplyMigrationsAsync(WebApplication app)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<StatsDbContext>();

    var pendingMigrations = (await db.Database.GetPendingMigrationsAsync()).ToList();
    if (pendingMigrations.Count == 0) return;

    app.Logger.LogInformation("Applying migrations: {Migrations}", string.Join(", ", pendingMigrations));
    await db.Database.MigrateAsync();
}
