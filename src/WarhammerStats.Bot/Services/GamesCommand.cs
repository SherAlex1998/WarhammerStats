namespace WarhammerStats.Bot.Services;

public static class GamesCommand
{
    public const string Name = "games";
    public const string Description = "Показать записанные игры";

    public static bool IsWrittenIn(string? text, string? botUsername)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;

        var firstWord = text.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries)[0];
        if (string.Equals(firstWord, $"/{Name}", StringComparison.OrdinalIgnoreCase)) return true;
        return string.Equals(firstWord, $"/{Name}@{botUsername}", StringComparison.OrdinalIgnoreCase);
    }
}
