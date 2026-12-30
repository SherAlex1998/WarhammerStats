using System.Text.RegularExpressions;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public static class TeamPoints
{
    private const int MaxSidePoints = 3000;

    public static int? PerSide(string text, int? points, List<ParsedPlayer>? players)
    {
        if (points is null || players is null) return points;

        var isTeamGame = players.GroupBy(player => player.Side).Any(side => side.Count() > 1);
        if (!isTeamGame) return points;

        var lowered = Text.StripMentions(text.ToLowerInvariant().Replace('ё', 'е'));
        return IsPerPlayer(lowered, points.Value) ? points * 2 : points;
    }

    private static bool IsPerPlayer(string text, int points)
    {
        var number = PointsText.Pattern(points);
        var numberWithUnit = $@"{number}\s*(?:\p{{L}}+\s+)?";

        var isSum = Regex.IsMatch(text, $@"{number}\s*\+\s*{number}");
        var isNamedPerPlayer = Regex.IsMatch(text, $@"{numberWithUnit}(?:(?:с|на)\s+)?(?:игрок|кажд|человек|арми|each\b)");
        if (isSum || isNamedPerPlayer) return true;

        // «По 2000» in a team game means a side: two players with 2000 each would be too much.
        var isEach = Regex.IsMatch(text, $@"(?<!\p{{L}})по\s+{number}");
        var isNamedPerSide = Regex.IsMatch(text, $@"{numberWithUnit}(?:с|на)\s+(?:сторон|команд|пар)");
        return isEach && !isNamedPerSide && points * 2 <= MaxSidePoints;
    }
}
