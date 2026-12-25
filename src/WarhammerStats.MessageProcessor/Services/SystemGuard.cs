using System.Text;
using System.Text.RegularExpressions;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public sealed class SystemGuard
{
    private readonly Dictionary<string, List<Regex>> _aliasPatterns = new();

    public SystemGuard(IEnumerable<GameSystem> systems)
    {
        foreach (var system in systems)
        {
            _aliasPatterns.Add(system.Id, system.Aliases.Select(BuildAliasPattern).ToList());
        }
    }

    public bool IsWritten(string text, string systemId)
    {
        if (!_aliasPatterns.TryGetValue(systemId, out var patterns)) return false;

        var lowered = Text.StripMentions(text).ToLowerInvariant().Replace('ё', 'е');
        return patterns.Any(pattern => pattern.IsMatch(lowered));
    }

    private static Regex BuildAliasPattern(string alias)
    {
        var words = alias.ToLowerInvariant().Replace('ё', 'е').Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var letterCount = words.Sum(word => word.Length);

        var body = string.Join(@"\s*", words.Select(BuildWordPattern));

        var start = @"(?<!\p{L})";

        var end = letterCount <= 2 ? @"(?!\p{L})" : "";

        return new Regex(start + body + end);
    }

    private static string BuildWordPattern(string word)
    {
        var pattern = new StringBuilder();
        for (var i = 0; i < word.Length; i++)
        {
            var isLetterDigitBorder = i > 0 && char.IsDigit(word[i]) != char.IsDigit(word[i - 1]);
            if (isLetterDigitBorder) pattern.Append(@"\s*");

            pattern.Append(Regex.Escape(word[i].ToString()));
        }
        return pattern.ToString();
    }
}
