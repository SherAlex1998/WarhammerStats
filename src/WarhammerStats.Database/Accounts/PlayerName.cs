using System.Text;

namespace WarhammerStats.Database.Accounts;

public static class PlayerName
{
    public const int MaxLength = 64;

    public static string Clean(string? text)
    {
        var words = (text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words).Normalize(NormalizationForm.FormC);
    }

    public static string BuildKey(string name)
    {
        return name.ToLowerInvariant();
    }
}
