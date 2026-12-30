using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public static class AnswerCleaner
{
    public static ParsedMessage? Clean(
        string text, ParsedMessage? answer, SystemGuard systemGuard, AliasMatcher factionMatcher)
    {
        if (answer?.Registrations is null) return answer;

        var isOneGame = answer.Registrations.Count == 1;
        var factionPair = isOneGame ? FactionPair.Find(text, factionMatcher) : null;

        var registrations = new List<ParsedRegistration>();
        foreach (var registration in answer.Registrations)
        {
            registrations.Add(new ParsedRegistration
            {
                Table = registration.Table,
                System = CleanSystem(text, registration.System, systemGuard),
                Points = registration.Points,
                Players = ApplyFactionPair(CleanPlayers(text, registration.Players), factionPair, factionMatcher),
            });
        }
        return new ParsedMessage { Registrations = registrations };
    }

    private static string? CleanSystem(string text, string? system, SystemGuard systemGuard)
    {
        if (system is null) return null;
        if (!systemGuard.IsWritten(text, system)) return null;
        return system;
    }

    private static List<ParsedPlayer>? CleanPlayers(string text, List<ParsedPlayer>? players)
    {
        if (players is null) return null;

        var mentions = Text.Mentions(text);
        var textWithoutNicks = Text.Norm(Text.StripMentions(text));
        var cleaned = new List<ParsedPlayer>();
        foreach (var player in players)
        {
            cleaned.Add(CleanPlayer(player, mentions, textWithoutNicks));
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

    private static ParsedPlayer CleanPlayer(ParsedPlayer player, IReadOnlyList<string> mentions, string textWithoutNicks)
    {
        var faction = player.Faction;
        var quote = string.IsNullOrWhiteSpace(player.FactionQuote) ? null : player.FactionQuote;

        if (quote is not null && !IsQuoteWritten(quote, textWithoutNicks)) faction = null;

        if (faction is null) quote = null;

        return new ParsedPlayer
        {
            Name = CleanName(player.Name, mentions),
            FactionQuote = quote,
            Faction = faction,
            Side = player.Side,
        };
    }

    private static bool IsQuoteWritten(string quote, string textWithoutNicks)
    {
        var normalizedQuote = Text.Norm(Text.StripMentions(quote));
        if (normalizedQuote.Length == 0) return false;
        return textWithoutNicks.Contains(normalizedQuote);
    }

    private static string CleanName(string name, IReadOnlyList<string> mentions)
    {
        var nameWithoutSigns = name.Trim().TrimEnd('+', '&', ',', ';').TrimStart('@', ' ');
        var key = Text.NameKey(nameWithoutSigns);

        var mention = mentions.FirstOrDefault(mention => Text.NameKey(mention) == key);
        return mention ?? nameWithoutSigns;
    }
}
