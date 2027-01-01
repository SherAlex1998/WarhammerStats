using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using Xunit;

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
        this HttpClient visitor, string name, bool showsNickname = false)
    {
        var profile = new ProfileRequest { Name = name, ShowsNickname = showsNickname };
        return await visitor.PostAsJsonAsync("/api/account", profile, Json);
    }

    public static async Task<AccountResponse> CreatePlayerAsync(this HttpClient visitor, bool showsNickname = false)
    {
        await visitor.SignInAsync("newcomer");
        using var response = await visitor.RegisterAsync($"Игрок {Guid.NewGuid():N}", showsNickname);
        return await response.ReadAsync<AccountResponse>();
    }

    public static async Task AssertDoneAsync(this Task<HttpResponseMessage> request)
    {
        using var response = await request;
        Assert.True(response.IsSuccessStatusCode, $"{response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
    }

    public static async Task AssertRefusedAsync(this Task<HttpResponseMessage> request, HttpStatusCode expected, string? outcome = null)
    {
        using var response = await request;
        Assert.Equal(expected, response.StatusCode);
        if (outcome is null) return;

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(outcome, problem.GetProperty("title").GetString());
    }

    public static async Task<T> ReadAsync<T>(this HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>(Json))!;
    }
}
