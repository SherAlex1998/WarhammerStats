using Microsoft.AspNetCore.Mvc;
using WarhammerStats.Api.Auth;
using WarhammerStats.Api.Controllers.Requests;
using WarhammerStats.Api.Controllers.Requests.News;
using WarhammerStats.Api.Controllers.Responses;
using WarhammerStats.Api.Controllers.Responses.News;
using WarhammerStats.Api.Models.Enums;
using WarhammerStats.Api.Services;
using WarhammerStats.Api.UseCases.News;

namespace WarhammerStats.Api.Controllers;

[ApiController]
[Route("api/news")]
public sealed class NewsController : ControllerBase
{
    private readonly GetNews _getNews;
    private readonly AddNewsPost _addNewsPost;
    private readonly UpdateNewsPost _updateNewsPost;
    private readonly DeleteNewsPost _deleteNewsPost;
    private readonly ChangeNewsImage _changeNewsImage;
    private readonly RemoveNewsImage _removeNewsImage;

    public NewsController(
        GetNews getNews,
        AddNewsPost addNewsPost,
        UpdateNewsPost updateNewsPost,
        DeleteNewsPost deleteNewsPost,
        ChangeNewsImage changeNewsImage,
        RemoveNewsImage removeNewsImage)
    {
        _getNews = getNews;
        _addNewsPost = addNewsPost;
        _updateNewsPost = updateNewsPost;
        _deleteNewsPost = deleteNewsPost;
        _changeNewsImage = changeNewsImage;
        _removeNewsImage = removeNewsImage;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<NewsPostResponse>>> List(
        [FromQuery] PaginationRequest request, CancellationToken cancellationToken)
    {
        return await _getNews.ExecuteAsync(request, cancellationToken);
    }

    [HttpPost]
    [RequirePermission(Permission.ManageNews)]
    public async Task<ActionResult<NewsPostResponse>> Add(
        [FromBody] NewsPostRequest request, CancellationToken cancellationToken)
    {
        return await _addNewsPost.ExecuteAsync(request, cancellationToken);
    }

    [HttpPut("{id:long}")]
    [RequirePermission(Permission.ManageNews)]
    public async Task<IActionResult> Update(
        [FromRoute] long id, [FromBody] NewsPostRequest request, CancellationToken cancellationToken)
    {
        var outcome = await _updateNewsPost.ExecuteAsync(id, request, cancellationToken);
        return ToResult(outcome);
    }

    [HttpDelete("{id:long}")]
    [RequirePermission(Permission.ManageNews)]
    public async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
    {
        var outcome = await _deleteNewsPost.ExecuteAsync(id, cancellationToken);
        return ToResult(outcome);
    }

    [HttpPut("{id:long}/image")]
    [RequirePermission(Permission.ManageNews)]
    [RequestSizeLimit(ImageFolder.MaxFileSize)]
    public async Task<IActionResult> ChangeImage([FromRoute] long id, IFormFile image, CancellationToken cancellationToken)
    {
        await using var picture = image.OpenReadStream();
        var outcome = await _changeNewsImage.ExecuteAsync(id, picture, image.ContentType, cancellationToken);
        return ToResult(outcome);
    }

    [HttpDelete("{id:long}/image")]
    [RequirePermission(Permission.ManageNews)]
    public async Task<IActionResult> RemoveImage([FromRoute] long id, CancellationToken cancellationToken)
    {
        var outcome = await _removeNewsImage.ExecuteAsync(id, cancellationToken);
        return ToResult(outcome);
    }

    private IActionResult ToResult(SaveNewsOutcome outcome)
    {
        switch (outcome)
        {
            case SaveNewsOutcome.Done:
                return NoContent();
            case SaveNewsOutcome.PostNotFound:
                return Problem(statusCode: StatusCodes.Status404NotFound, title: outcome.ToString());
            default:
                return Problem(statusCode: StatusCodes.Status400BadRequest, title: outcome.ToString());
        }
    }
}
