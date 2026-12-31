using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.UseCases;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/tables")]
public sealed class TablesController : ControllerBase
{
    private readonly GetTables _getTables;

    public TablesController(GetTables getTables)
    {
        _getTables = getTables;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClubTableResponse>>> List(CancellationToken cancellationToken)
    {
        return await _getTables.ExecuteAsync(cancellationToken);
    }
}
