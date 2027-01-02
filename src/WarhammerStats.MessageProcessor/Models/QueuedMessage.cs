namespace WarhammerStats.MessageProcessor.Models;

public sealed record QueuedMessage
{
    public required long Id { get; init; }

    public required long? TelegramMessageId { get; init; }

    public required int Attempt { get; init; }

    public required DateTime TakenAt { get; init; }

    public required IncomingMessage Message { get; init; }
}
