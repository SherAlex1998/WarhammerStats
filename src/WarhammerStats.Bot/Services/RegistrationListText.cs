using System.Globalization;
using System.Text;
using WarhammerStats.Bot.Models;

namespace WarhammerStats.Bot.Services;

public static class RegistrationListText
{
    private const int MaxMessageLength = 4000;

    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    public static List<string> Build(UpcomingRegistrations registrations)
    {
        var lines = BuildLines(registrations);
        if (lines.Count == 0) return ["Записанных игр пока нет."];

        return JoinIntoMessages(lines);
    }

    private static List<string> BuildLines(UpcomingRegistrations registrations)
    {
        var dates = registrations.Accepted
            .Concat(registrations.NeedsReview)
            .Select(registration => registration.GameDate)
            .Distinct()
            .Order();

        var lines = new List<string>();
        foreach (var date in dates)
        {
            if (lines.Count > 0) lines.Add("");
            lines.Add($"📅 {DescribeDate(date)}");

            var accepted = registrations.Accepted.Where(registration => registration.GameDate == date);
            lines.AddRange(accepted.Select(registration => DescribeGame(registration)));

            var needsReview = registrations.NeedsReview.Where(registration => registration.GameDate == date).ToList();
            if (needsReview.Count == 0) continue;

            lines.Add("❓ Ждут проверки:");
            lines.AddRange(needsReview.Select(registration => DescribeGame(registration)));
        }
        return lines;
    }

    private static string DescribeDate(DateOnly date)
    {
        var text = date.ToString("dddd, d MMMM", Russian);
        return char.ToUpper(text[0], Russian) + text[1..];
    }

    private static string DescribeGame(Registration registration)
    {
        var table = registration.TableNumber is null ? "Без стола" : $"Стол {registration.TableNumber}";
        var details = new List<string> { $"{table}: {DescribePlayers(registration.Players)}" };

        if (registration.SystemName is not null) details.Add(registration.SystemName);
        if (registration.Points is not null) details.Add(DescribePoints(registration));

        return string.Join(" · ", details);
    }

    private static string DescribePoints(Registration registration)
    {
        var isTeamGame = registration.Players.GroupBy(player => player.Side).Any(side => side.Count() > 1);
        return isTeamGame ? $"{registration.Points} очков на сторону" : $"{registration.Points} очков";
    }

    private static string DescribePlayers(List<Player> players)
    {
        var sides = players
            .GroupBy(player => player.Side)
            .OrderBy(side => side.Key)
            .Select(side => string.Join(" + ", side.Select(player => DescribePlayer(player))));

        return string.Join(" vs ", sides);
    }

    private static string DescribePlayer(Player player)
    {
        var name = player.Name.TrimStart('@');
        return player.FactionName is null ? name : $"{name} ({player.FactionName})";
    }

    private static List<string> JoinIntoMessages(List<string> lines)
    {
        var messages = new List<string>();
        var current = new StringBuilder();
        foreach (var line in lines)
        {
            if (current.Length > 0 && current.Length + line.Length + 1 > MaxMessageLength)
            {
                messages.Add(current.ToString().Trim());
                current.Clear();
            }
            current.Append(line).Append('\n');
        }
        messages.Add(current.ToString().Trim());
        return messages;
    }
}
