using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public static class GameFactions
{
    private const string DefaultSystemId = "WH40K";

    public static List<Faction> FindFor(string text, ReferenceData referenceData, SystemGuard systemGuard)
    {
        var named = referenceData.Factions.Where(faction => systemGuard.IsWritten(text, faction.SystemId)).ToList();
        if (named.Count > 0) return named;

        // Half of the players do not name the game.
        return referenceData.Factions.Where(faction => faction.SystemId == DefaultSystemId).ToList();
    }
}
