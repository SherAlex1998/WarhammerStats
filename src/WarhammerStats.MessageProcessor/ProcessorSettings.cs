namespace WarhammerStats.MessageProcessor;

public sealed record ProcessorSettings
{
    public int Votes { get; init; } = 3;

    public int PollIntervalSeconds { get; init; } = 10;
}
