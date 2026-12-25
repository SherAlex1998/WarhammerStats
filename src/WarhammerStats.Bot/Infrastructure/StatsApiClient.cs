using System.Net;
using System.Net.Http.Json;
using WarhammerStats.Bot.Models;

namespace WarhammerStats.Bot.Infrastructure;

public sealed class StatsApiClient : IDisposable
{
    private readonly HttpClient _http;

    public StatsApiClient(string endpoint)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(endpoint),
            Timeout = TimeSpan.FromSeconds(30),
        };
    }

    public async Task<string?> SendMessageAsync(TopicMessage message, CancellationToken cancellationToken)
    {
        using var response = await _http.PostAsJsonAsync("/api/messages", message, cancellationToken);
        if (response.StatusCode == HttpStatusCode.BadRequest) return await response.Content.ReadAsStringAsync(cancellationToken);

        response.EnsureSuccessStatusCode();
        return null;
    }

    public async Task<UpcomingRegistrations> GetUpcomingRegistrationsAsync(CancellationToken cancellationToken)
    {
        var registrations = await _http.GetFromJsonAsync<UpcomingRegistrations>(
            "/api/registrations/upcoming", cancellationToken);

        return registrations ?? throw new HttpRequestException("API returned an empty list of games");
    }

    public void Dispose()
    {
        _http.Dispose();
    }
}
