using System.Text.Json;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Infrastructure.Llm;

public sealed class LlamaRegistrationModel : IRegistrationModel
{
    private const int FirstSeed = 1000;

    private readonly LlamaClient _client;
    private readonly string _promptTemplate;
    private readonly LlamaSettings _settings;

    public LlamaRegistrationModel(LlamaClient client, string promptTemplatePath, LlamaSettings settings)
    {
        if (!File.Exists(promptTemplatePath))
        {
            throw new AppException($"Prompt file not found: {Path.GetFullPath(promptTemplatePath)}");
        }

        _client = client;
        _promptTemplate = File.ReadAllText(promptTemplatePath);
        _settings = settings;
    }

    public Task<bool> IsReadyAsync(CancellationToken cancellationToken)
    {
        return _client.IsReadyAsync(cancellationToken);
    }

    public async Task<ModelAnswer> ParseAsync(string text, ReferenceData referenceData, int attempt, CancellationToken cancellationToken)
    {
        var temperature = attempt == 0 ? 0.0 : _settings.SampleTemperature;

        LlmCall call;
        try
        {
            call = await _client.CompleteAsync(
                PromptBuilder.BuildSystemPrompt(_promptTemplate, referenceData),
                PromptBuilder.BuildUserPrompt(text),
                PromptBuilder.BuildSchema(referenceData),
                temperature,
                FirstSeed + attempt,
                cancellationToken);
        }
        catch (Exception e) when (IsCallFailure(e, cancellationToken))
        {
            return FailedAnswer(temperature, e.Message);
        }

        return ReadAnswer(call, temperature);
    }

    private static bool IsCallFailure(Exception e, CancellationToken cancellationToken)
    {
        if (e is AppException or HttpRequestException) return true;
        return e is TaskCanceledException && !cancellationToken.IsCancellationRequested;
    }

    private static ModelAnswer FailedAnswer(double temperature, string error)
    {
        return new ModelAnswer
        {
            Parsed = null,
            Call = new CallInfo { Temperature = temperature, WallMs = 0, Error = error },
        };
    }

    private static ModelAnswer ReadAnswer(LlmCall call, double temperature)
    {
        ParsedMessage? parsed = null;
        string? error = null;
        try
        {
            parsed = JsonSerializer.Deserialize<ParsedMessage>(call.Content, Json.Options);
        }
        catch (JsonException e)
        {
            error = "invalid_json: " + e.Message;
        }

        return new ModelAnswer
        {
            Parsed = parsed,
            Call = new CallInfo
            {
                Temperature = temperature,
                WallMs = call.WallMs,
                PromptTokens = call.PromptTokens,
                CachedTokens = call.CachedTokens,
                GeneratedTokens = call.GeneratedTokens,
                Error = error,
                Raw = call.Content,
            },
        };
    }
}
