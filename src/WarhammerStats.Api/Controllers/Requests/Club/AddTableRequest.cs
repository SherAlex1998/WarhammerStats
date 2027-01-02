using System.ComponentModel.DataAnnotations;

namespace WarhammerStats.Api.Controllers.Requests.Club;

public sealed record AddTableRequest
{
    [Range(1, 99)]
    public required int Number { get; init; }
}
