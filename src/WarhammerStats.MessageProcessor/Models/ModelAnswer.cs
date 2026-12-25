namespace WarhammerStats.MessageProcessor.Models;

public sealed record ModelAnswer
{
    public ParsedMessage? Parsed { get; init; }

    public required CallInfo Call { get; init; }
}

public sealed record CallInfo
{
    public required double Temperature { get; init; }
    public required double WallMs { get; init; }
    public int? PromptTokens { get; init; }
    public int? CachedTokens { get; init; }
    public int? GeneratedTokens { get; init; }

    public string? Error { get; init; }

    public string? Raw { get; init; }
}
