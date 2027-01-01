using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Controllers.Requests.Accounts;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Controllers.Responses.Accounts;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.UseCases.Accounts;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/accounts")]
[RequirePermission(Permission.ManageRoles)]
public sealed class AccountsController : ControllerBase
{
    private readonly GetAccounts _getAccounts;
    private readonly ChangeRole _changeRole;

    public AccountsController(GetAccounts getAccounts, ChangeRole changeRole)
    {
        _getAccounts = getAccounts;
        _changeRole = changeRole;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<AccountResponse>>> List(
        [FromQuery] AccountListRequest request, CancellationToken cancellationToken)
    {
        return await _getAccounts.ExecuteAsync(request, cancellationToken);
    }

    [HttpPut("{id:long}/role")]
    public async Task<IActionResult> ChangeRole(
        [FromRoute] long id, [FromBody] ChangeRoleRequest request, CancellationToken cancellationToken)
    {
        var outcome = await _changeRole.ExecuteAsync(User.GetAccountId(), id, request.Role, cancellationToken);
        switch (outcome)
        {
            case ChangeRoleOutcome.Done:
                return NoContent();
            case ChangeRoleOutcome.AccountNotFound:
                return Problem(statusCode: StatusCodes.Status404NotFound, detail: $"Account {id} not found");
            default:
                return Problem(statusCode: StatusCodes.Status409Conflict, detail: "An admin cannot change their own role");
        }
    }
}
