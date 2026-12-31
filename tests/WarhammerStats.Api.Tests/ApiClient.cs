using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using WarhammerStats.Api.Controllers.Requests;
using WarhammerStats.Api.Controllers.Responses;

namespace WarhammerStats.Api.Tests;

public static class ApiClient
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public static async Task<string> SignInAsync(this HttpClient visitor, string testUser, string? next = null)
    {
        var query = next is null ? "" : $"?next={Uri.EscapeDataString(next)}";
        using var testResponse = await visitor.GetAsync($"/api/sign-in/test/{testUser}{query}");
        using var completeResponse = await visitor.GetAsync(testResponse.Headers.Location);
        return completeResponse.Headers.Location!.ToString();
    }

    public static async Task<HttpResponseMessage> RegisterAsync(
        this HttpClient visitor, string name, bool showsNick = false)
    {
        var profile = new ProfileRequest { Name = name, ShowsNick = showsNick };
        return await visitor.PostAsJsonAsync("/api/account", profile, Json);
    }

    public static async Task<AccountResponse> CreatePlayerAsync(this HttpClient visitor, bool showsNick = false)
    {
        await visitor.SignInAsync("newcomer");
        using var response = await visitor.RegisterAsync($"Игрок {Guid.NewGuid():N}", showsNick);
        return await response.ReadAsync<AccountResponse>();
    }

    public static async Task<T> ReadAsync<T>(this HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }
}
