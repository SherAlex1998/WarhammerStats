namespace WarhammerStats.Bot;

public sealed record TelegramSettings
{
    public string BotToken { get; init; } = "";
    public long GroupId { get; init; }
    public int? TopicId { get; init; }
    public string? ServerUrl { get; init; }
}
