using WarhammerStats.Api.Models;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.ReferenceData;

namespace WarhammerStats.Api.Services.Stats;

public sealed class GameSearch
{
    private static readonly Dictionary<string, string> RussianGroupNames = new()
    {
        ["Imperium"] = "империум",
        ["Chaos"] = "хаос",
        ["Xenos"] = "ксеносы",
    };

    private readonly ReferenceDataRepository _referenceData;
    private readonly PlayerNames _playerNames;

    public GameSearch(ReferenceDataRepository referenceData, PlayerNames playerNames)
    {
        _referenceData = referenceData;
        _playerNames = playerNames;
    }

    public async Task<List<PlayedGame>> FindAsync(
        List<PlayedGame> games, string? query, bool isGuest, CancellationToken cancellationToken)
    {
        var words = Simplify(query ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return games;

        var playerTexts = await GetPlayerTextsAsync(games, isGuest, cancellationToken);
        var factionTexts = await GetFactionTextsAsync(cancellationToken);
        var systemTexts = await GetSystemTextsAsync(cancellationToken);

        var foundGames = new List<PlayedGame>();
        foreach (var game in games)
        {
            var texts = new List<SearchText>();
            if (game.Game.SystemId is not null) texts.Add(systemTexts[game.Game.SystemId]);
            foreach (var player in game.Players)
            {
                if (player.AccountId is not null) texts.Add(playerTexts[player.AccountId.Value]);
                if (player.FactionId is not null) texts.Add(factionTexts[player.FactionId]);
            }

            var hasEveryWord = words.All(word => texts.Any(text => text.Has(word)));
            if (hasEveryWord) foundGames.Add(game);
        }
        return foundGames;
    }

    private async Task<Dictionary<long, SearchText>> GetPlayerTextsAsync(
        List<PlayedGame> games, bool isGuest, CancellationToken cancellationToken)
    {
        var accountIds = StatsCalculator.CountGamesByAccount(games).GetMostFrequent();
        var names = await _playerNames.GetAsync(accountIds, isGuest, cancellationToken);
        return names.Values.ToDictionary(player => player.AccountId, player => new SearchText(Simplify(player.Name), ""));
    }

    private async Task<Dictionary<string, SearchText>> GetFactionTextsAsync(CancellationToken cancellationToken)
    {
        var factions = await _referenceData.GetFactionsAsync(cancellationToken);
        var aliases = await _referenceData.GetFactionAliasesAsync(cancellationToken);

        var texts = new Dictionary<string, SearchText>();
        foreach (var faction in factions)
        {
            var russianGroupName = RussianGroupNames.GetValueOrDefault(faction.Group);
            var names = $"{faction.Name} {faction.Group} {russianGroupName}";
            var factionAliases = aliases.Where(alias => alias.FactionId == faction.Id).Select(alias => alias.Alias);
            texts[faction.Id] = new SearchText(Simplify(names), Simplify(string.Join(' ', factionAliases)));
        }
        return texts;
    }

    private async Task<Dictionary<string, SearchText>> GetSystemTextsAsync(CancellationToken cancellationToken)
    {
        var systems = await _referenceData.GetSystemsAsync(cancellationToken);
        var aliases = await _referenceData.GetSystemAliasesAsync(cancellationToken);

        var texts = new Dictionary<string, SearchText>();
        foreach (var system in systems)
        {
            var systemAliases = aliases.Where(alias => alias.SystemId == system.Id).Select(alias => alias.Alias);
            texts[system.Id] = new SearchText(Simplify(system.Name), Simplify(string.Join(' ', systemAliases)));
        }
        return texts;
    }

    private static string Simplify(string text)
    {
        return text.ToLowerInvariant().Replace('ё', 'е');
    }
}
