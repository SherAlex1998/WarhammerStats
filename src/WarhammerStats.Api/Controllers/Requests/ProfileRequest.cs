using System.ComponentModel.DataAnnotations;
using WarhammerStats.Api.Services;

namespace WarhammerStats.Api.Controllers.Requests;

public sealed record ProfileRequest
{
    [Required]
    [StringLength(PlayerName.MaxLength)]
    public required string Name { get; init; }

    public required bool ShowsNick { get; init; }
}
