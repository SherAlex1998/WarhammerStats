using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public sealed class AliasMatcher
{
    private const string Endings = "аеиоуыэюяйьъ";

    private readonly List<Alias> _aliases = [];

    private AliasMatcher()
    {
    }

    public static AliasMatcher ForFactions(IEnumerable<Faction> factions)
    {
        var matcher = new AliasMatcher();
        foreach (var faction in factions)
        {
            matcher.Add(faction.Id, faction.Aliases.Append(faction.Name));
        }
        return matcher;
    }

    public static AliasMatcher ForWeekdays(IEnumerable<GameWeekday> weekdays)
    {
        var matcher = new AliasMatcher();
        foreach (var weekday in weekdays)
        {
            matcher.Add(weekday.Id, weekday.Aliases.Append(weekday.Name));
        }
        return matcher;
    }

    public IReadOnlyList<string> Match(string text)
    {
        var hits = FindHits(Text.Words(text));
        var ids = new List<string>();

        foreach (var hit in hits)
        {
            if (IsInsideLongerHit(hit, hits)) continue;
            if (ids.Contains(hit.Id)) continue;

            ids.Add(hit.Id);
        }

        return ids;
    }

    public AliasMatch? MatchAtStart(string text)
    {
        return FindLongest(text, (hit, wordCount) => hit.Start == 0);
    }

    public AliasMatch? MatchAtEnd(string text)
    {
        return FindLongest(text, (hit, wordCount) => hit.End == wordCount);
    }

    public bool IsWholeAlias(string text)
    {
        return FindLongest(text, (hit, wordCount) => hit.Start == 0 && hit.End == wordCount) is not null;
    }

    private AliasMatch? FindLongest(string text, Func<Hit, int, bool> isInPlace)
    {
        var words = Text.Words(text);
        Hit? longest = null;
        var isAmbiguous = false;
        foreach (var hit in FindHits(words))
        {
            if (!isInPlace(hit, words.Length)) continue;

            if (longest is null || hit.Length > longest.Length)
            {
                longest = hit;
                isAmbiguous = false;
            }
            else if (hit.Length == longest.Length && hit.Id != longest.Id)
            {
                isAmbiguous = true;
            }
        }
        if (longest is null || isAmbiguous) return null;

        return new AliasMatch { Id = longest.Id, Quote = string.Join(' ', words[longest.Start..longest.End]) };
    }

    private void Add(string id, IEnumerable<string> spellings)
    {
        foreach (var spelling in spellings)
        {
            var words = Text.Words(spelling);
            if (words.Length == 0) continue;

            _aliases.Add(new Alias { Id = id, Words = words });
        }
    }

    private List<Hit> FindHits(string[] words)
    {
        var hits = new List<Hit>();
        foreach (var alias in _aliases)
        {
            for (var start = 0; start + alias.Words.Length <= words.Length; start++)
            {
                if (!AliasStartsAt(alias, words, start)) continue;

                hits.Add(new Hit
                {
                    Id = alias.Id,
                    Start = start,
                    End = start + alias.Words.Length,
                });
            }
        }
        return hits;
    }

    private static bool AliasStartsAt(Alias alias, string[] words, int start)
    {
        for (var i = 0; i < alias.Words.Length; i++)
        {
            if (!WordMatches(alias.Words[i], words[start + i])) return false;
        }
        return true;
    }

    private static bool IsInsideLongerHit(Hit hit, List<Hit> hits)
    {
        foreach (var other in hits)
        {
            var isLonger = other.Length > hit.Length;
            var isAround = other.Start <= hit.Start && other.End >= hit.End;
            if (isLonger && isAround) return true;
        }
        return false;
    }

    private static bool WordMatches(string aliasWord, string word)
    {
        if (aliasWord == word) return true;

        if (aliasWord.Length <= 3 || word.Length <= 3) return false;

        return MatchesWithOtherEnding(aliasWord, word) || MatchesWithTypo(aliasWord, word);
    }

    private static bool MatchesWithOtherEnding(string aliasWord, string word)
    {
        var stem = Stem(aliasWord);
        if (stem.Length < 3) return false;
        if (!word.StartsWith(stem, StringComparison.Ordinal)) return false;

        var maxEndingLength = stem.Length >= 5 ? 4 : 2;
        return word.Length - stem.Length <= maxEndingLength;
    }

    private static bool MatchesWithTypo(string aliasWord, string word)
    {
        if (aliasWord.Length < 5) return false;

        var maxTypos = aliasWord.Length >= 8 ? 2 : 1;
        if (Math.Abs(aliasWord.Length - word.Length) > maxTypos) return false;

        return Text.Levenshtein(aliasWord, word) <= maxTypos;
    }

    private static string Stem(string word)
    {
        var length = word.Length;
        var removed = 0;
        while (length > 3 && removed < 2 && Endings.Contains(word[length - 1]))
        {
            length--;
            removed++;
        }
        return word[..length];
    }

    private sealed record Alias
    {
        public required string Id { get; init; }
        public required string[] Words { get; init; }
    }

    private sealed record Hit
    {
        public required string Id { get; init; }
        public required int Start { get; init; }
        public required int End { get; init; }

        public int Length => End - Start;
    }
}

public sealed record AliasMatch
{
    public required string Id { get; init; }

    public required string Quote { get; init; }
}
