using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public static class AnswerCleaner
{
    public static ParsedMessage? Clean(
        string text,
        ParsedMessage? answer,
        SystemGuard systemGuard,
        AliasMatcher factionMatcher,
        List<Faction> gameFactions)
    {
        if (answer?.Registrations is null) return answer;

        var games = answer.Registrations.DistinctBy(GameKey).ToList();
        var isOneGame = games.Count == 1;
        var factionPair = isOneGame ? FactionPair.Find(text, factionMatcher) : null;

        var registrations = new List<ParsedRegistration>();
        foreach (var registration in games)
        {
            var players = CleanPlayers(text, registration.Players);
            if (isOneGame && players is not null) players = WrittenSides.Apply(text, players);
            players = ApplyFactionPair(players, factionPair, factionMatcher);

            var system = CleanSystem(text, registration.System, systemGuard)
                ?? FindSystemByFactions(text, players, systemGuard, gameFactions);

            registrations.Add(new ParsedRegistration
            {
                Table = registration.Table,
                System = system,
                Points = TeamPoints.PerSide(text, registration.Points, players),
                Players = players,
            });
        }
        return new ParsedMessage { Registrations = registrations };
    }

    // The model sometimes repeats one game, once for each faction.
    private static string GameKey(ParsedRegistration registration)
    {
        var players = (registration.Players ?? [])
            .Select(player => $"{Text.NameKey(player.Name)}:{player.Side}")
            .OrderBy(key => key, StringComparer.Ordinal);

        return $"{registration.Table}|{registration.System}|{registration.Points}|{string.Join(',', players)}";
    }

    private static string? CleanSystem(string text, string? system, SystemGuard systemGuard)
    {
        if (system is null) return null;
        if (!systemGuard.IsWritten(text, system)) return null;
        return system;
    }

    private static string? FindSystemByFactions(
        string text, List<ParsedPlayer>? players, SystemGuard systemGuard, List<Faction> gameFactions)
    {
        if (players is null) return null;

        var systems = gameFactions
            .Where(faction => players.Any(player => player.Faction == faction.Id))
            .Select(faction => faction.SystemId)
            .Distinct()
            .ToList();
        if (systems.Count != 1) return null;

        return systemGuard.IsWritten(text, systems[0]) ? systems[0] : null;
    }

    private static List<ParsedPlayer>? CleanPlayers(string text, List<ParsedPlayer>? players)
    {
        if (players is null) return null;

        var mentions = Text.Mentions(text);
        var textWithoutNicknames = Text.Norm(Text.StripMentions(text));
        var cleaned = new List<ParsedPlayer>();
        foreach (var player in players)
        {
            cleaned.Add(CleanPlayer(player, mentions, textWithoutNicknames));
        }
        return cleaned;
    }

    private static List<ParsedPlayer>? ApplyFactionPair(
        List<ParsedPlayer>? players, FactionPair? factionPair, AliasMatcher factionMatcher)
    {
        if (players is null || factionPair is null) return players;

        var people = players.Where(player => !factionMatcher.IsWholeAlias(player.Name)).ToList();
        var isDuel = people.Count == 2 && people.Any(player => player.Side == 1) && people.Any(player => player.Side == 2);
        if (!isDuel) return players;

        return people.Select(player => WithFaction(player, player.Side == 1 ? factionPair.First : factionPair.Second)).ToList();
    }

    private static ParsedPlayer WithFaction(ParsedPlayer player, AliasMatch faction)
    {
        return player with { Faction = faction.Id, FactionQuote = faction.Quote };
    }

    private static ParsedPlayer CleanPlayer(ParsedPlayer player, IReadOnlyList<string> mentions, string textWithoutNicknames)
    {
        var faction = player.Faction;
        var quote = string.IsNullOrWhiteSpace(player.FactionQuote) ? null : player.FactionQuote;

        if (quote is not null && !IsQuoteWritten(quote, textWithoutNicknames)) faction = null;

        if (faction is null) quote = null;

        return new ParsedPlayer
        {
            Name = CleanName(player.Name, mentions),
            FactionQuote = quote,
            Faction = faction,
            Side = player.Side,
        };
    }

    private static bool IsQuoteWritten(string quote, string textWithoutNicknames)
    {
        var normalizedQuote = Text.Norm(Text.StripMentions(quote));
        if (normalizedQuote.Length == 0) return false;
        return textWithoutNicknames.Contains(normalizedQuote);
    }

    private static string CleanName(string name, IReadOnlyList<string> mentions)
    {
        var nameWithoutSigns = name.Trim().TrimEnd('+', '&', ',', ';').TrimStart('@', ' ');
        var key = Text.NameKey(nameWithoutSigns);

        var mention = mentions.FirstOrDefault(mention => Text.NameKey(mention) == key);
        return mention ?? nameWithoutSigns;
    }
}
