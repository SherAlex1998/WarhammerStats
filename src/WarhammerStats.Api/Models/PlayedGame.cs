using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.Models;

public sealed class PlayedGame
{
    public required GameEntity Game { get; init; }
    public required List<GamePlayerEntity> Players { get; init; }

    public bool IsDuel()
    {
        var hosts = Players.Count(player => player.Side == 1);
        var opponents = Players.Count(player => player.Side == 2);
        return hosts == 1 && opponents == 1;
    }
}
