using Microsoft.AspNetCore.Authentication;

namespace WarhammerStats.Api.Auth;

public static class SessionExtensions
{
    public static async Task StartSessionAsync(this HttpContext context, long accountId)
    {
        await context.SignInAsync(AuthSchemes.Session, SessionPrincipal.Build(accountId));
        await context.SignOutAsync(AuthSchemes.Newcomer);
    }
}
