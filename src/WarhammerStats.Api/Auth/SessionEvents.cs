using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.Auth;

public sealed class SessionEvents : CookieAuthenticationEvents
{
    private readonly AccountRepository _accounts;

    public SessionEvents(AccountRepository accounts)
    {
        _accounts = accounts;
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var accountId = context.Principal!.GetAccountId();
        var account = await _accounts.FindAsync(accountId, context.HttpContext.RequestAborted);
        if (account is null)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(AuthSchemes.Session);
            return;
        }

        var permissions = RolePermissions.Of(account.Role);
        context.ReplacePrincipal(SessionPrincipal.Build(account.Id, permissions));
    }
}
