using System.Text;
using System.Text.RegularExpressions;

namespace WarhammerStats.MessageProcessor.Services;

public static partial class Text
{
    public static string Norm(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c0 in s.ToLowerInvariant())
        {
            var c = c0 == 'ё' ? 'е' : c0;
            if (char.IsLetterOrDigit(c)) sb.Append(c);
            else if (c is '\'' or '’' or '`' or 'ʼ') continue;
            else sb.Append(' ');
        }
        return Spaces().Replace(sb.ToString(), " ").Trim();
    }

    public static string[] Words(string s)
    {
        return Norm(s).Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    public static string NameKey(string? s)
    {
        return (s ?? "").Trim().TrimStart('@').ToLowerInvariant().Replace('ё', 'е');
    }
        

    public static IReadOnlyList<string> Mentions(string text)
    {
        return MentionRe().Matches(text).Select(m => m.Value).ToList();
    }
        
    public static string StripMentions(string text)
    { 
        return MentionRe().Replace(text, " "); 
    }

    public static int Levenshtein(string a, string b)
    {
        var prev = new int[b.Length + 1];
        var cur = new int[b.Length + 1];
        for (var j = 0; j <= b.Length; j++) prev[j] = j;
        for (var i = 1; i <= a.Length; i++)
        {
            cur[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                cur[j] = Math.Min(Math.Min(cur[j - 1] + 1, prev[j] + 1), prev[j - 1] + cost);
            }
            (prev, cur) = (cur, prev);
        }
        return prev[b.Length];
    }

    [GeneratedRegex(@"\s+")] private static partial Regex Spaces();
    [GeneratedRegex(@"@[A-Za-z0-9_]{3,32}")] private static partial Regex MentionRe();
}
