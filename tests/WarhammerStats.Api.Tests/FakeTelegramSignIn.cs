using System.Buffers.Text;
using System.Collections.Concurrent;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace WarhammerStats.Api.Tests;

// Answers like https://oauth.telegram.org, where the sign-in goes by OpenID Connect.
public sealed class FakeTelegramSignIn : IAsyncDisposable
{
    public const string ClientId = "9000";
    public const string ClientSecret = "test-secret";
    public const string PlayerName = "Игрок из Telegram";

    private const int LongestState = 256;

    private readonly WebApplication _server;
    private readonly RsaSecurityKey _key = new(RSA.Create(2048)) { KeyId = "test" };
    private readonly ConcurrentDictionary<string, string> _challenges = new();
    private readonly HttpClient _browser = new(new HttpClientHandler { AllowAutoRedirect = false });

    public FakeTelegramSignIn()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        _server = builder.Build();
        _server.Urls.Add("http://127.0.0.1:0");
        _server.MapGet("/.well-known/openid-configuration", Describe);
        _server.MapGet("/.well-known/jwks.json", ShowKeys);
        _server.MapGet("/auth", Authorize);
        _server.MapPost("/token", GiveToken);
    }

    public string Address => _server.Urls.Single();

    public async Task StartAsync()
    {
        await _server.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        _browser.Dispose();
        await _server.DisposeAsync();
    }

    public async Task<Uri> AllowAsync(Uri signInPage)
    {
        using var response = await _browser.GetAsync(signInPage);
        Assert.True(
            response.StatusCode == HttpStatusCode.Redirect, $"Telegram refused: {await response.Content.ReadAsStringAsync()}");
        return response.Headers.Location!;
    }

    private IResult Describe()
    {
        return Results.Json(new
        {
            issuer = Address,
            authorization_endpoint = $"{Address}/auth",
            token_endpoint = $"{Address}/token",
            jwks_uri = $"{Address}/.well-known/jwks.json",
        });
    }

    // The real Telegram compresses this answer every now and then, even when nobody asks for it.
    private IResult ShowKeys(HttpResponse response)
    {
        var key = JsonWebKeyConverter.ConvertFromRSASecurityKey(_key);
        var keys = new { keys = new[] { new { kty = key.Kty, kid = key.Kid, n = key.N, e = key.E, alg = "RS256", use = "sig" } } };

        using var compressed = new MemoryStream();
        using (var gzip = new GZipStream(compressed, CompressionMode.Compress)) JsonSerializer.Serialize(gzip, keys);

        response.Headers.ContentEncoding = "gzip";
        return Results.Bytes(compressed.ToArray(), "application/json");
    }

    private IResult Authorize(HttpRequest request)
    {
        var state = request.Query["state"].ToString();
        if (state.Length > LongestState) return Results.Text("state too long");
        if (request.Query["client_id"] != ClientId) return Results.Text("client_id invalid");

        var code = Guid.NewGuid().ToString("N");
        _challenges[code] = request.Query["code_challenge"].ToString();
        return Results.Redirect($"{request.Query["redirect_uri"]}?code={code}&state={Uri.EscapeDataString(state)}");
    }

    private async Task<IResult> GiveToken(HttpRequest request)
    {
        var form = await request.ReadFormAsync();
        var verifier = Encoding.ASCII.GetBytes(form["code_verifier"].ToString());
        var challenge = Base64Url.EncodeToString(SHA256.HashData(verifier));

        var isKnownCode = _challenges.TryRemove(form["code"].ToString(), out var expectedChallenge);
        if (!isKnownCode || challenge != expectedChallenge || form["client_secret"] != ClientSecret)
        {
            return Results.Json(new { error = "invalid_grant" }, statusCode: StatusCodes.Status400BadRequest);
        }

        return Results.Json(new { access_token = "test", token_type = "Bearer", expires_in = 3600, id_token = BuildToken() });
    }

    private string BuildToken()
    {
        var telegramId = RandomNumberGenerator.GetInt32(1_000_000, int.MaxValue);
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Address,
            Audience = ClientId,
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.RsaSha256),
            Claims = new Dictionary<string, object>
            {
                ["sub"] = $"{telegramId}000",
                ["id"] = telegramId,
                ["name"] = PlayerName,
                ["preferred_username"] = $"player_{telegramId}",
            },
        });
    }
}
