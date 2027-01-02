using System.Text.RegularExpressions;

namespace WarhammerStats.MessageProcessor.Services;

// "Orks vs Necrons": two factions around one separator. The model often gives both of them to the second player.
public sealed partial record FactionPair
{
    public required AliasMatch First { get; init; }
    public required AliasMatch Second { get; init; }

    public static FactionPair? Find(string text, AliasMatcher factionMatcher)
    {
        var textWithoutNicknames = Text.StripMentions(text);

        FactionPair? found = null;
        foreach (Match separator in SeparatorRe().Matches(textWithoutNicknames))
        {
            var first = factionMatcher.MatchAtEnd(textWithoutNicknames[..separator.Index]);
            var second = factionMatcher.MatchAtStart(textWithoutNicknames[(separator.Index + separator.Length)..]);
            if (first is null || second is null) continue;

            var isSecondPair = found is not null;
            if (isSecondPair) return null;

            found = new FactionPair { First = first, Second = second };
        }
        return found;
    }

    [GeneratedRegex(@"\b(?:vs|против)\b", RegexOptions.IgnoreCase)] private static partial Regex SeparatorRe();
}
