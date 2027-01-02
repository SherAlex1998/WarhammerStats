using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WarhammerStats.Database;
using WarhammerStats.MessageProcessor;
using WarhammerStats.MessageProcessor.Infrastructure;
using WarhammerStats.MessageProcessor.Infrastructure.Database;
using WarhammerStats.MessageProcessor.Infrastructure.Llm;
using WarhammerStats.MessageProcessor.Services;
using WarhammerStats.MessageProcessor.UseCases;
using WarhammerStats.TelegramBot;

Console.OutputEncoding = Encoding.UTF8;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});

var connectionString = builder.Configuration.GetConnectionString("StatsDb");
if (string.IsNullOrEmpty(connectionString))
{
    throw new AppException("Database connection string is not set: ConnectionStrings:StatsDb");
}

var processorSettings = builder.Configuration.GetSection("Processor").Get<ProcessorSettings>() ?? new ProcessorSettings();
var llamaSettings = builder.Configuration.GetSection("Llama").Get<LlamaSettings>() ?? new LlamaSettings();
var promptPath = Path.Combine(AppContext.BaseDirectory, "Infrastructure", "Llm", "prompt.md");

var databaseOptions = new DbContextOptionsBuilder<StatsDbContext>().UseNpgsql(connectionString).Options;
var referenceDataStore = new PostgresReferenceDataStore(databaseOptions);
var messageStore = new PostgresMessageStore(databaseOptions);
using var llamaClient = new LlamaClient(llamaSettings.Endpoint);
var model = new LlamaRegistrationModel(llamaClient, promptPath, llamaSettings);

builder.Services.AddSingleton<IMessageStore>(messageStore);
builder.Services.AddSingleton<IRegistrationModel>(model);

builder.Services.AddSingleton(new RegistrationParser(referenceDataStore, model, processorSettings.Votes));

builder.Services.AddSingleton<BookingChecker>();

var telegramSettings = builder.Configuration.GetSection("Telegram").Get<TelegramSettings>() ?? new TelegramSettings();
builder.Services.AddSingleton(telegramSettings);
builder.Services.AddSingleton<GroupMessenger>();

builder.Services.AddSingleton<ProcessNextMessage>();

builder.Services.AddSingleton(processorSettings);
builder.Services.AddHostedService<Worker>();

await builder.Build().RunAsync();
