namespace WarhammerStats.TelegramBot;

public sealed record TelegramSettings
{
    public string BotToken { get; init; } = "";
    public long GroupId { get; init; }
    public int? TopicId { get; init; }
    public string? ApiAddress { get; init; }
}
