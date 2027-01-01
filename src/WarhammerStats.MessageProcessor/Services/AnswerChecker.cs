using System.Globalization;
using System.Text.RegularExpressions;
using WarhammerStats.Database.Games;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public static partial class AnswerChecker
{
    private const int MinPoints = 100;
    private const int MaxPoints = 10000;

    public static List<string> Check(
        IncomingMessage message, VoteResult vote, AliasMatcher factionMatcher, AliasMatcher otherFactionMatcher)
    {
        var flags = new List<string>();

        if (vote.Agreement < vote.Votes) flags.Add($"votes_disagree:{vote.Agreement}/{vote.Votes}");

        if (vote.Winner is null)
        {
            flags.Add("invalid_json");
            return flags;
        }

        flags.AddRange(CheckAgainstText(message, vote.Winner, factionMatcher, otherFactionMatcher));
        return flags;
    }

    private static List<string> CheckAgainstText(
        IncomingMessage message, ParsedMessage answer, AliasMatcher factionMatcher, AliasMatcher otherFactionMatcher)
    {
        var text = message.Text;
        var flags = new List<string>();
        var registrations = answer.Registrations ?? [];

        if (registrations.Count == 0)
        {
            if (LooksLikeRegistration(text)) flags.Add("empty_but_looks_like_registration");
            return flags;
        }

        foreach (var registration in registrations)
        {
            var players = registration.Players ?? [];

            CheckTable(text, registration.Table, flags);
            CheckPoints(text, registration.Points, players, flags);
            CheckSides(players, flags);
            foreach (var player in players)
            {
                CheckName(message, player, factionMatcher, flags);
                CheckFaction(text, player, factionMatcher, flags);
            }
        }
        CheckRepeatedTables(registrations, flags);
        CheckMissedFactions(text, registrations, factionMatcher, flags);
        CheckOtherGames(text, factionMatcher, otherFactionMatcher, flags);

        return flags;
    }

    private static void CheckTable(string text, int? table, List<string> flags)
    {
        if (table is null)
        {
            flags.Add("no_table");
            return;
        }
        if (TableWritten(text, table.Value)) return;

        flags.Add($"table_not_in_text:{table}");
    }

    private static void CheckRepeatedTables(List<ParsedRegistration> registrations, List<string> flags)
    {
        var repeatedTables = registrations
            .Where(registration => registration.Table is not null)
            .GroupBy(registration => registration.Table)
            .Where(games => games.Count() > 1);
        foreach (var games in repeatedTables)
        {
            flags.Add($"same_table_twice:{games.Key}");
        }
    }

    private static void CheckPoints(string text, int? points, List<ParsedPlayer> players, List<string> flags)
    {
        if (points is null) return;

        var isSane = points >= MinPoints && points <= MaxPoints;
        var isTeamGame = players.Count > 2;
        if (isSane && PointsWritten(text, points.Value, isTeamGame)) return;

        flags.Add($"points_not_in_text:{points}");
    }

    private static void CheckSides(List<ParsedPlayer> players, List<string> flags)
    {
        var firstSide = players.Count(player => player.Side == 1);
        var secondSide = players.Count(player => player.Side == 2);

        var isCountValid = players.Count >= 2 && players.Count <= 4;
        var areBothSidesFilled = firstSide > 0 && secondSide > 0;
        var hasEveryoneSide = firstSide + secondSide == players.Count;
        if (isCountValid && areBothSidesFilled && hasEveryoneSide) return;

        flags.Add($"players:{firstSide}v{secondSide}");
    }

    private static void CheckName(
        IncomingMessage message, ParsedPlayer player, AliasMatcher factionMatcher, List<string> flags)
    {
        if (!IsNameWritten(message.Text, player.Name)) flags.Add($"name_not_in_text:{player.Name}");
        if (GameBooking.IsNickname(player.Name)) return;

        if (factionMatcher.IsWholeAlias(player.Name))
        {
            flags.Add($"player_is_faction:{player.Name}");
            return;
        }

        var isKnownAuthor = message.HasAuthor && GameBooking.IsAuthor(player.Name);
        if (!isKnownAuthor) flags.Add($"player_without_nickname:{player.Name}");
    }

    private static bool IsNameWritten(string text, string name)
    {
        var key = Text.NameKey(name);
        if (key.Length == 0) return false;

        var isNickname = name.TrimStart().StartsWith('@');
        if (isNickname) return Text.Mentions(text).Any(mention => Text.NameKey(mention) == key);

        return Lower(Text.StripMentions(text)).Contains(key);
    }

    private static void CheckFaction(string text, ParsedPlayer player, AliasMatcher factionMatcher, List<string> flags)
    {
        if (player.Faction is null) return;

        if (string.IsNullOrWhiteSpace(player.FactionQuote))
        {
            flags.Add($"no_quote:{player.Name}");
            return;
        }

        if (!Text.Norm(text).Contains(Text.Norm(player.FactionQuote)))
        {
            flags.Add($"quote_not_in_text:{player.FactionQuote}");
            return;
        }

        var knownFactions = factionMatcher.Match(player.FactionQuote);
        if (knownFactions.Count == 0)
        {
            flags.Add($"unknown_alias:«{player.FactionQuote}»→{player.Faction}");
            return;
        }

        if (!knownFactions.Contains(player.Faction))
        {
            var known = string.Join('|', knownFactions);
            flags.Add($"dict_conflict:«{player.FactionQuote}» model={player.Faction}, dictionary={known}");
        }
    }

    private static void CheckMissedFactions(
        string text, List<ParsedRegistration> registrations, AliasMatcher factionMatcher, List<string> flags)
    {
        var assigned = new HashSet<string>();
        foreach (var registration in registrations)
        {
            foreach (var player in registration.Players ?? [])
            {
                if (player.Faction is not null) assigned.Add(player.Faction);
            }
        }

        var written = factionMatcher.Match(Text.StripMentions(text));
        var missed = written.Where(factionId => !assigned.Contains(factionId)).ToList();
        if (missed.Count == 0) return;

        flags.Add($"dict_sees_more:{string.Join('|', missed)}");
    }

    private static void CheckOtherGames(
        string text, AliasMatcher factionMatcher, AliasMatcher otherFactionMatcher, List<string> flags)
    {
        var textWithoutNicknames = Text.StripMentions(text);
        if (factionMatcher.Match(textWithoutNicknames).Count > 0) return;

        var fromOtherGames = otherFactionMatcher.Match(textWithoutNicknames);
        if (fromOtherGames.Count == 0) return;

        flags.Add($"faction_of_other_game:{string.Join('|', fromOtherGames)}");
    }

    private static bool LooksLikeRegistration(string text)
    {
        var lowered = Lower(text);
        var mentionCount = Text.Mentions(text).Count;

        if (mentionCount >= 2) return true;
        if (TableMention().IsMatch(lowered)) return true;
        return mentionCount == 1 && VersusRe().IsMatch(lowered);
    }

    private static bool TableWritten(string text, int table)
    {
        var lowered = Lower(text);
        var number = table.ToString(CultureInfo.InvariantCulture);

        var afterWord = $@"(?:стол\w*|table)\W{{0,3}}(?:номер|n|№|#)?\W{{0,3}}{number}(?!\d)";

        var afterSign = $@"[#№]\s*{number}(?!\d)";

        var beforeWord = $@"(?<![\d.,]){number}\s*-?\w{{0,2}}\s+стол";

        return Regex.IsMatch(lowered, afterWord)
            || Regex.IsMatch(lowered, afterSign)
            || Regex.IsMatch(lowered, beforeWord);
    }

    private static bool PointsWritten(string text, int points, bool isTeamGame)
    {
        var lowered = Text.StripMentions(Lower(text));
        if (IsPointsNumberWritten(lowered, points)) return true;

        return isTeamGame && points % 2 == 0 && IsPointsNumberWritten(lowered, points / 2);
    }

    private static bool IsPointsNumberWritten(string lowered, int points)
    {
        return Regex.IsMatch(lowered, PointsText.Pattern(points));
    }

    private static string Lower(string text)
    {
        return text.ToLowerInvariant().Replace('ё', 'е');
    }

    [GeneratedRegex(@"стол\w*\s*(?:#|№|n|номер)?\s*\d")] private static partial Regex TableMention();
    [GeneratedRegex(@"\bvs\b|против")] private static partial Regex VersusRe();
}
