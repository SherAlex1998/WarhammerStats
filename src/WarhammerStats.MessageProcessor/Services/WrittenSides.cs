using System.Text.RegularExpressions;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

// In "@a vs @b + @c" the model often puts the players on wrong sides or names one of them twice.
public static partial class WrittenSides
{
    public static List<ParsedPlayer> Apply(string text, List<ParsedPlayer> players)
    {
        var lowered = text.ToLowerInvariant().Replace('ё', 'е');
        var people = players
            .Where(player => Text.NameKey(player.Name) != "null")
            .OrderBy(player => player.Faction is null)
            .DistinctBy(player => Text.NameKey(player.Name))
            .Select(player => new { Player = player, Position = FindPosition(lowered, player.Name) })
            .OrderBy(person => person.Position)
            .ToList();
        if (people.Any(person => person.Position < 0)) return players;

        var separators = SeparatorRe().Matches(lowered)
            .Select(match => match.Index)
            .Where(index => people.Any(person => person.Position < index) && people.Any(person => person.Position > index))
            .ToList();
        if (separators.Count != 1) return players;

        return people.Select(person => person.Player with { Side = person.Position < separators[0] ? 1 : 2 }).ToList();
    }

    private static int FindPosition(string lowered, string name)
    {
        var key = Regex.Escape(Text.NameKey(name));
        var match = Regex.Match(lowered, $@"(?<![\p{{L}}\p{{N}}_]){key}(?![\p{{L}}\p{{N}}_])");
        return match.Success ? match.Index : -1;
    }

    [GeneratedRegex(@"\b(?:vs|против)\b")] private static partial Regex SeparatorRe();
}
