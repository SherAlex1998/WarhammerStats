using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using WarhammerStats.Bot;
using WarhammerStats.Bot.Infrastructure;
using WarhammerStats.Bot.UseCases;
using WarhammerStats.TelegramBot;

Console.OutputEncoding = Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});

var telegramSettings = builder.Configuration.GetSection("Telegram").Get<TelegramSettings>() ?? new TelegramSettings();
if (string.IsNullOrEmpty(telegramSettings.BotToken))
{
    throw new InvalidOperationException("Bot token is not set: Telegram:BotToken");
}

var apiEndpoint = builder.Configuration["Api:Endpoint"];
if (string.IsNullOrEmpty(apiEndpoint))
{
    throw new InvalidOperationException("API address is not set: Api:Endpoint");
}

using var statsApi = new StatsApiClient(apiEndpoint);
var telegramOptions = new TelegramBotClientOptions(telegramSettings.BotToken, telegramSettings.ApiAddress);

builder.Services.AddSingleton(telegramSettings);
builder.Services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(telegramOptions));
builder.Services.AddSingleton(statsApi);

builder.Services.AddSingleton<ForwardMessage>();
builder.Services.AddSingleton<ShowRegistrations>();

builder.Services.AddHostedService<Worker>();

await builder.Build().RunAsync();
