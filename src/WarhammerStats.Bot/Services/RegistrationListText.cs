using System.Text;
using WarhammerStats.Bot.Models;
using WarhammerStats.TelegramBot.Texts;

namespace WarhammerStats.Bot.Services;

public static class RegistrationListText
{
    private const int MaxMessageLength = 4000;
    private const string EmptyLine = "\n\n";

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
            lines.Add($"📅 {GameText.DescribeDate(date)}");

            var accepted = registrations.Accepted.Where(registration => registration.GameDate == date);
            lines.AddRange(accepted.Select(registration => GameText.DescribeGame(registration)));

            var needsReview = registrations.NeedsReview.Where(registration => registration.GameDate == date).ToList();
            if (needsReview.Count == 0) continue;

            lines.Add("❓ Ждут проверки:");
            lines.AddRange(needsReview.Select(registration => GameText.DescribeGame(registration)));
        }
        return lines;
    }

    private static List<string> JoinIntoMessages(List<string> lines)
    {
        var messages = new List<string>();
        var current = new StringBuilder();
        foreach (var line in lines)
        {
            if (current.Length > 0 && current.Length + line.Length + EmptyLine.Length > MaxMessageLength)
            {
                messages.Add(current.ToString().Trim());
                current.Clear();
            }
            current.Append(line).Append(EmptyLine);
        }
        messages.Add(current.ToString().Trim());
        return messages;
    }
}
