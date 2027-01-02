using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace WarhammerStats.MessageProcessor.Infrastructure;

public static class Json
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
    };
}
