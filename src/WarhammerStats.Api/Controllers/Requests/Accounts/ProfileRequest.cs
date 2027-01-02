using System.ComponentModel.DataAnnotations;
using WarhammerStats.Database.Accounts;

namespace WarhammerStats.Api.Controllers.Requests.Accounts;

public sealed record ProfileRequest
{
    [Required]
    [StringLength(PlayerName.MaxLength)]
    public required string Name { get; init; }

    public required bool ShowsNickname { get; init; }
}
