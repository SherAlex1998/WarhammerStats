using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Controllers.Requests.Club;
using WarhammerStats.Api.Controllers.Responses.Club;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Services;
using WarhammerStats.Api.UseCases.Club;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/tables")]
public sealed class TablesController : ControllerBase
{
    private readonly GetTables _getTables;
    private readonly AddTable _addTable;
    private readonly HideTable _hideTable;
    private readonly ChangeTableImage _changeTableImage;

    public TablesController(
        GetTables getTables, AddTable addTable, HideTable hideTable, ChangeTableImage changeTableImage)
    {
        _getTables = getTables;
        _addTable = addTable;
        _hideTable = hideTable;
        _changeTableImage = changeTableImage;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClubTableResponse>>> List(CancellationToken cancellationToken)
    {
        return await _getTables.ExecuteAsync(cancellationToken);
    }

    [HttpPost]
    [RequirePermission(Permission.ManageTables)]
    public async Task<IActionResult> Add([FromBody] AddTableRequest request, CancellationToken cancellationToken)
    {
        var outcome = await _addTable.ExecuteAsync(request.Number, cancellationToken);
        return ToResult(outcome);
    }

    [HttpPut("{number:int}")]
    [RequirePermission(Permission.ManageTables)]
    public async Task<IActionResult> Update(
        [FromRoute] int number, [FromBody] UpdateTableRequest request, CancellationToken cancellationToken)
    {
        var outcome = await _hideTable.ExecuteAsync(number, request.IsHidden, cancellationToken);
        return ToResult(outcome);
    }

    [HttpPut("{number:int}/image")]
    [RequirePermission(Permission.ManageTables)]
    [RequestSizeLimit(TableImages.MaxFileSize)]
    public async Task<IActionResult> ChangeImage([FromRoute] int number, IFormFile image, CancellationToken cancellationToken)
    {
        await using var picture = image.OpenReadStream();
        var outcome = await _changeTableImage.ExecuteAsync(number, picture, image.ContentType, cancellationToken);
        return ToResult(outcome);
    }

    private IActionResult ToResult(SaveTableOutcome outcome)
    {
        switch (outcome)
        {
            case SaveTableOutcome.Done:
                return NoContent();
            case SaveTableOutcome.TableNotFound:
                return Problem(statusCode: StatusCodes.Status404NotFound, title: outcome.ToString());
            case SaveTableOutcome.ImageIsWrong:
                return Problem(statusCode: StatusCodes.Status400BadRequest, title: outcome.ToString());
            default:
                return Problem(statusCode: StatusCodes.Status409Conflict, title: outcome.ToString());
        }
    }
}
