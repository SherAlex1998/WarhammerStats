using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using WarhammerStats.Api;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;
using WarhammerStats.Api.UseCases;
using WarhammerStats.Database;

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

builder.Services.AddScoped<MessageRepository>();
builder.Services.AddScoped<RegistrationRepository>();
builder.Services.AddScoped<ReferenceDataRepository>();
builder.Services.AddScoped<GameDayRepository>();
builder.Services.AddScoped<ClubTableRepository>();
builder.Services.AddScoped<AccountRepository>();

builder.Services.AddScoped<RegistrationResponseBuilder>();
builder.Services.AddScoped<MessageResponseBuilder>();
builder.Services.AddScoped<AccountResponseBuilder>();

builder.Services.AddScoped<ReceiveMessage>();
builder.Services.AddScoped<GetMessageList>();
builder.Services.AddScoped<GetMessage>();
builder.Services.AddScoped<ConfirmMessage>();
builder.Services.AddScoped<RejectMessage>();
builder.Services.AddScoped<RetryMessage>();
builder.Services.AddScoped<GetUpcomingRegistrations>();
builder.Services.AddScoped<GetFactions>();
builder.Services.AddScoped<GetSystems>();
builder.Services.AddScoped<GetGameDays>();
builder.Services.AddScoped<GetTables>();
builder.Services.AddScoped<AddMissingGameDays>();
builder.Services.AddScoped<CompleteSignIn>();
builder.Services.AddScoped<RegisterAccount>();
builder.Services.AddScoped<GetAccount>();
builder.Services.AddScoped<GetAccounts>();
builder.Services.AddScoped<GetPlayer>();
builder.Services.AddScoped<UpdateProfile>();
builder.Services.AddScoped<ChangeRole>();

builder.Services.AddHostedService<GameDayWorker>();

builder.AddAuth();

builder.Services
    .AddControllers()
    .AddJsonOptions(options => ConfigureJson(options.JsonSerializerOptions));

builder.Services.ConfigureHttpJsonOptions(options => ConfigureJson(options.SerializerOptions));
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseForwardedHeaders();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(TableImages.Folder),
    RequestPath = TableImages.UrlPath,
    OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable",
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

static async Task ApplyMigrationsAsync(WebApplication app)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<StatsDbContext>();

    var pendingMigrations = (await db.Database.GetPendingMigrationsAsync()).ToList();
    if (pendingMigrations.Count == 0) return;

    app.Logger.LogInformation("Applying migrations: {Migrations}", string.Join(", ", pendingMigrations));
    await db.Database.MigrateAsync();
}
