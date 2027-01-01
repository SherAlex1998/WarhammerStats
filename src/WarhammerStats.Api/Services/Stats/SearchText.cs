namespace WarhammerStats.Api.Services.Stats;

public sealed class SearchText
{
    private readonly string _names;
    private readonly string _aliases;

    public SearchText(string names, string aliases)
    {
        _names = names;
        _aliases = $" {aliases}";
    }

    public bool Has(string word)
    {
        var isInNames = _names.Contains(word);
        var startsAlias = _aliases.Contains($" {word}");
        return isInNames || startsAlias;
    }
}
