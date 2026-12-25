using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public static class RegistrationKey
{
    public static string Build(IEnumerable<Registration> registrations)
    {
        var keys = new List<string>();
        foreach (var registration in Sort(registrations))
        {
            keys.Add(BuildForOne(registration));
        }
        return string.Join(" || ", keys);
    }

    private static List<Registration> Sort(IEnumerable<Registration> registrations)
    {
        return registrations
            .OrderBy(registration => registration.Table ?? int.MaxValue)
            .ThenBy(registration => FirstPlayerKey(registration), StringComparer.Ordinal)
            .ToList();
    }

    private static string BuildForOne(Registration registration)
    {
        var table = registration.Table?.ToString() ?? "-";
        var system = registration.System ?? "-";
        var points = registration.Points?.ToString() ?? "-";
        var players = PlayersKey(registration.Players);

        return $"t={table};s={system};p={points};{players}";
    }

    private static string PlayersKey(List<Player> players)
    {
        var sideKeys = players
            .GroupBy(player => player.Side)
            .Select(side => SideKey(side))
            .OrderBy(key => key, StringComparer.Ordinal);

        return string.Join(" vs ", sideKeys);
    }

    private static string SideKey(IEnumerable<Player> players)
    {
        var playerKeys = players
            .Select(player => $"{Text.NameKey(player.Name)}:{player.Faction ?? "-"}")
            .OrderBy(key => key, StringComparer.Ordinal);

        return string.Join(",", playerKeys);
    }

    private static string FirstPlayerKey(Registration registration)
    {
        var names = registration.Players.Select(player => Text.NameKey(player.Name));
        return names.Min() ?? "";
    }
}
