namespace WarhammerStats.MessageProcessor.Infrastructure.Llm;

public sealed record LlmCall
{
    public required string Content { get; init; }
    public required double WallMs { get; init; }

    public int? PromptTokens { get; init; }
    public int? CachedTokens { get; init; }
    public int? GeneratedTokens { get; init; }
}
