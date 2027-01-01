using System.ComponentModel.DataAnnotations;

namespace WarhammerStats.Api.Controllers.Requests.News;

public sealed record NewsPostRequest
{
    [Required]
    [MaxLength(100)]
    public required string Title { get; init; }

    [Required]
    [MaxLength(5000)]
    public required string Text { get; init; }
}
