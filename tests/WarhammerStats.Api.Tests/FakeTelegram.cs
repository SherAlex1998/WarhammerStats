using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using WarhammerStats.TelegramBot;

namespace WarhammerStats.Api.Tests;

public sealed class FakeTelegram : IAsyncDisposable
{
    public const long GroupId = -100500;
    public const int TopicId = 77;

    private readonly WebApplication _server;
    private readonly ConcurrentQueue<JsonElement> _messages = new();

    public FakeTelegram()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        _server = builder.Build();
        _server.Urls.Add("http://127.0.0.1:0");
        _server.MapPost("/bot{token}/sendMessage", (JsonElement message) => Accept(message));
    }

    public TelegramSettings Settings => new()
    {
        BotToken = "1:test",
        GroupId = GroupId,
        TopicId = TopicId,
        ApiAddress = _server.Urls.Single(),
    };

    public async Task StartAsync()
    {
        await _server.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _server.DisposeAsync();
    }

    public List<JsonElement> FindMessages(params string[] parts)
    {
        return _messages
            .Where(message => parts.All(part => message.GetProperty("text").GetString()!.Contains(part)))
            .ToList();
    }

    private IResult Accept(JsonElement message)
    {
        _messages.Enqueue(message);
        var chat = new { id = GroupId, type = "supergroup" };
        return Results.Json(new { ok = true, result = new { message_id = 1, date = 1, chat, text = "sent" } });
    }
}
