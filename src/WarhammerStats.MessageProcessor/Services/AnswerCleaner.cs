using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public static class AnswerCleaner
{
    public static ParsedMessage? Clean(string text, ParsedMessage? answer, SystemGuard systemGuard)
    {
        if (answer?.Registrations is null) return answer;

        var registrations = new List<ParsedRegistration>();
        foreach (var registration in answer.Registrations)
        {
            registrations.Add(new ParsedRegistration
            {
                Table = registration.Table,
                System = CleanSystem(text, registration.System, systemGuard),
                Points = registration.Points,
                Players = CleanPlayers(text, registration.Players),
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
