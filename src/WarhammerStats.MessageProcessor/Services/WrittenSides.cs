using System.Text.RegularExpressions;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

// In "@a vs @b + @c" the model often puts the players on wrong sides or names one of them twice.
public static partial class WrittenSides
{
    public static List<ParsedPlayer> Apply(string text, List<ParsedPlayer> players)
    {
        var lowered = text.ToLowerInvariant().Replace('ё', 'е');
        var people = new List<Person>();
        foreach (var player in RemoveRepeats(players))
        {
            var position = FindPosition(lowered, player.Name);
            if (position < 0) return players;

            people.Add(new Person { Player = player, Position = position });
        }

        var separators = new List<int>();
        foreach (Match separator in SeparatorRe().Matches(lowered))
        {
            var hasPlayerBefore = people.Any(person => person.Position < separator.Index);
            var hasPlayerAfter = people.Any(person => person.Position > separator.Index);
            if (hasPlayerBefore && hasPlayerAfter) separators.Add(separator.Index);
        }
        if (separators.Count != 1) return players;

        var result = new List<ParsedPlayer>();
        foreach (var person in people.OrderBy(person => person.Position))
        {
            var side = person.Position < separators[0] ? 1 : 2;
            result.Add(person.Player with { Side = side });
        }
        return result;
    }

    private static List<ParsedPlayer> RemoveRepeats(List<ParsedPlayer> players)
    {
        var unique = new List<ParsedPlayer>();
        foreach (var player in players)
        {
            var key = Text.NameKey(player.Name);
            if (key == "null") continue;

            var knownIndex = unique.FindIndex(known => Text.NameKey(known.Name) == key);
            if (knownIndex < 0)
            {
                unique.Add(player);
                continue;
            }

            var isMoreComplete = unique[knownIndex].Faction is null && player.Faction is not null;
            if (isMoreComplete) unique[knownIndex] = player;
        }
        return unique;
    }

    private static int FindPosition(string lowered, string name)
    {
        var key = Regex.Escape(Text.NameKey(name));
        var match = Regex.Match(lowered, $@"(?<![\p{{L}}\p{{N}}_]){key}(?![\p{{L}}\p{{N}}_])");
        return match.Success ? match.Index : -1;
    }

    private sealed record Person
    {
        public required ParsedPlayer Player { get; init; }
        public required int Position { get; init; }
    }

    [GeneratedRegex(@"\b(?:vs|против)\b")] private static partial Regex SeparatorRe();
}
