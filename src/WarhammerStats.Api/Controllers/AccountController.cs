using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.UseCases.Accounts;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/account")]
public sealed class AccountController : ControllerBase
{
    private readonly GetAccount _getAccount;
    private readonly RegisterAccount _registerAccount;
    private readonly UpdateProfile _updateProfile;

    public AccountController(GetAccount getAccount, RegisterAccount registerAccount, UpdateProfile updateProfile)
    {
        _getAccount = getAccount;
        _registerAccount = registerAccount;
        _updateProfile = updateProfile;
    }

    [HttpGet]
    public async Task<ActionResult<AccountResponse>> Get(CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated != true) return NoContent();
        return await GetSavedAsync(User.GetAccountId(), cancellationToken);
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = AuthSchemes.Newcomer)]
    public async Task<ActionResult<AccountResponse>> Register(
        [FromBody] ProfileRequest request, CancellationToken cancellationToken)
    {
        var identity = IdentityClaims.FromPrincipal(User);
        var accountId = await _registerAccount.ExecuteAsync(identity, request, cancellationToken);
        if (accountId is null) return NameTaken();

        await HttpContext.StartSessionAsync(accountId.Value);
        return await GetSavedAsync(accountId.Value, cancellationToken);
    }

    [HttpPut]
    [Authorize]
    public async Task<ActionResult<AccountResponse>> Update(
        [FromBody] ProfileRequest request, CancellationToken cancellationToken)
    {
        var accountId = User.GetAccountId();
        var outcome = await _updateProfile.ExecuteAsync(accountId, request, cancellationToken);
        if (outcome == SaveAccountOutcome.NameTaken) return NameTaken();

        return await GetSavedAsync(accountId, cancellationToken);
    }

    private async Task<ActionResult<AccountResponse>> GetSavedAsync(long accountId, CancellationToken cancellationToken)
    {
        var account = await _getAccount.ExecuteAsync(accountId, cancellationToken);
        if (account is null) return NoContent();

        return account;
    }

    private ObjectResult NameTaken()
    {
        return Problem(statusCode: StatusCodes.Status409Conflict, detail: "This name is already taken");
    }
}
