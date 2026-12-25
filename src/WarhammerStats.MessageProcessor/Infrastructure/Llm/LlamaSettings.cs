namespace WarhammerStats.MessageProcessor.Infrastructure.Llm;

public sealed record LlamaSettings
{
    public string Endpoint { get; init; } = "http://127.0.0.1:8080";

    public double SampleTemperature { get; init; } = 0.7;
}
