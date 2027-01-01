using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Models;
using WarhammerStats.Api.UseCases.Accounts;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/sign-in")]
public sealed class SignInController : ControllerBase
{
    private const string DefaultPage = "/profile";

    private readonly CompleteSignIn _completeSignIn;
    private readonly SignInSettings _settings;
    private readonly IHostEnvironment _environment;

    public SignInController(CompleteSignIn completeSignIn, SignInSettings settings, IHostEnvironment environment)
    {
        _completeSignIn = completeSignIn;
        _settings = settings;
        _environment = environment;
    }

    [HttpGet("methods")]
    public ActionResult<List<string>> Methods()
    {
        var methods = new List<string>();
        if (_settings.Telegram.IsConfigured) methods.Add(SignInMethods.Telegram);
        if (_environment.IsDevelopment()) methods.Add(SignInMethods.Test);
        return methods;
    }

    [HttpGet("telegram")]
    public IActionResult Telegram([FromQuery] string? next)
    {
        if (!_settings.Telegram.IsConfigured) return NotFound();
        return Challenge(new AuthenticationProperties { RedirectUri = BuildCompletePath(next) }, AuthSchemes.Telegram);
    }

    [HttpGet("test/{user}")]
    public async Task<IActionResult> Test([FromRoute] string user, [FromQuery] string? next)
    {
        if (!_environment.IsDevelopment()) return NotFound();

        var identity = FindTestUser(user);
        if (identity is null) return NotFound();

        await HttpContext.SignInAsync(AuthSchemes.Newcomer, IdentityClaims.ToPrincipal(identity));
        return LocalRedirect(BuildCompletePath(next));
    }

    [HttpGet("complete")]
    public async Task<IActionResult> Complete([FromQuery] string? next, CancellationToken cancellationToken)
    {
        var page = GetLocalPage(next);

        var identity = await FindNewcomerAsync();
        if (identity is null) return LocalRedirect("/login?failed=1");

        var accountId = await _completeSignIn.ExecuteAsync(identity, cancellationToken);
        if (accountId is null) return LocalRedirect($"/login?next={Uri.EscapeDataString(page)}");

        await HttpContext.StartSessionAsync(accountId.Value);
        return LocalRedirect(page);
    }

    [HttpGet("newcomer")]
    public async Task<ActionResult<NewcomerResponse>> Newcomer()
    {
        var identity = await FindNewcomerAsync();
        if (identity is null) return NoContent();

        return new NewcomerResponse
        {
            Name = identity.Name,
            SignIn = new SignInResponse { Method = identity.Method, Nickname = identity.Nickname },
        };
    }

    [HttpPost("~/api/sign-out")]
    public async Task<IActionResult> Leave()
    {
        await HttpContext.SignOutAsync(AuthSchemes.Newcomer);
        await HttpContext.SignOutAsync(AuthSchemes.Session);
        return NoContent();
    }

    private async Task<ExternalIdentity?> FindNewcomerAsync()
    {
        var result = await HttpContext.AuthenticateAsync(AuthSchemes.Newcomer);
        return result.Succeeded ? IdentityClaims.FromPrincipal(result.Principal) : null;
    }

    private string BuildCompletePath(string? next)
    {
        return $"/api/sign-in/complete?next={Uri.EscapeDataString(GetLocalPage(next))}";
    }

    private string GetLocalPage(string? next)
    {
        return Url.IsLocalUrl(next) ? next! : DefaultPage;
    }

    private static ExternalIdentity? FindTestUser(string user)
    {
        switch (user)
        {
            case "player":
                return BuildTestUser("player", "test_player", "Тестовый Игрок");
            case "newcomer":
                var id = Guid.NewGuid().ToString("N");
                return BuildTestUser(id, $"test_{id[..8]}", "Новый Игрок");
            default:
                return null;
        }
    }

    private static ExternalIdentity BuildTestUser(string externalId, string nickname, string name)
    {
        return new ExternalIdentity
        {
            Method = SignInMethods.Test,
            ExternalId = externalId,
            Nickname = nickname,
            Name = name,
        };
    }
}
