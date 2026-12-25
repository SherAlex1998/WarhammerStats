using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

namespace WarhammerStats.MessageProcessor.Infrastructure.Llm;

public sealed class LlamaClient : IDisposable
{
    private static readonly TimeSpan AnswerTimeout = TimeSpan.FromMinutes(3);

    private readonly HttpClient _http;

    public LlamaClient(string endpoint)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(endpoint.TrimEnd('/') + "/"),
            Timeout = AnswerTimeout,
        };
    }

    public async Task<bool> IsReadyAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _http.GetAsync("health", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    public async Task<LlmCall> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        JsonObject schema,
        double temperature,
        int seed,
        CancellationToken cancellationToken)
    {
        var requestBody = BuildRequestBody(systemPrompt, userPrompt, schema, temperature, seed);
        using var content = new StringContent(requestBody.ToJsonString(), Encoding.UTF8, "application/json");

        var stopwatch = Stopwatch.StartNew();
        using var response = await _http.PostAsync("v1/chat/completions", content, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
        stopwatch.Stop();

        if (!response.IsSuccessStatusCode)
        {
            throw new AppException($"llama-server returned {(int)response.StatusCode}: {responseText}");
        }

        return ReadCall(responseText, stopwatch.Elapsed.TotalMilliseconds);
    }

    public void Dispose()
    {
        _http.Dispose();
    }

    private static JsonObject BuildRequestBody(
        string systemPrompt, string userPrompt, JsonObject schema, double temperature, int seed)
    {
        return new JsonObject
        {
            ["messages"] = new JsonArray(
                new JsonObject { ["role"] = "system", ["content"] = systemPrompt },
                new JsonObject { ["role"] = "user", ["content"] = userPrompt }),
            ["temperature"] = temperature,
            ["seed"] = seed,
            ["max_tokens"] = 800,

            ["cache_prompt"] = true,

            ["chat_template_kwargs"] = new JsonObject { ["enable_thinking"] = false },

            ["response_format"] = new JsonObject
            {
                ["type"] = "json_schema",
                ["json_schema"] = new JsonObject
                {
                    ["name"] = "registrations",
                    ["strict"] = true,
                    ["schema"] = schema.DeepClone(),
                },
            },
        };
    }

    private static LlmCall ReadCall(string responseText, double wallMs)
    {
        var root = JsonNode.Parse(responseText) ?? throw new AppException("Empty response from llama-server");
        var answer = root["choices"]?[0]?["message"]?["content"]?.GetValue<string>();
        var timings = root["timings"];

        return new LlmCall
        {
            Content = answer ?? "",
            WallMs = wallMs,
            PromptTokens = ReadInt(timings?["prompt_n"]),
            CachedTokens = ReadInt(timings?["cache_n"]),
            GeneratedTokens = ReadInt(timings?["predicted_n"]),
        };
    }

    private static int? ReadInt(JsonNode? node)
    {
        if (node is null) return null;

        try
        {
            return node.GetValue<int>();
        }
        catch
        {
            return Convert.ToInt32(node.GetValue<double>());
        }
    }
}
