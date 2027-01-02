using System.Globalization;
using WarhammerStats.TelegramBot.Models;

namespace WarhammerStats.TelegramBot.Texts;

public static class GameText
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    public static string DescribeDate(DateOnly date)
    {
        var text = date.ToString("dddd, d MMMM", Russian);
        return char.ToUpper(text[0], Russian) + text[1..];
    }

    public static string DescribeGame(ClubGame game)
    {
        var table = game.TableNumber is null ? "Без стола" : $"Стол {game.TableNumber}";
        var details = new List<string> { $"{table}: {DescribePlayers(game.Players)}" };

        if (game.SystemName is not null) details.Add(game.SystemName);
        if (game.Points is not null) details.Add(DescribePoints(game));

        return string.Join(" · ", details);
    }

    private static string DescribePoints(ClubGame game)
    {
        var isTeamGame = game.Players.GroupBy(player => player.Side).Any(side => side.Count() > 1);
        return isTeamGame ? $"{game.Points} очков на сторону" : $"{game.Points} очков";
    }

    private static string DescribePlayers(List<ClubGamePlayer> players)
    {
        var sides = players
            .GroupBy(player => player.Side)
            .OrderBy(side => side.Key)
            .Select(side => string.Join(" + ", side.Select(player => DescribePlayer(player))));

        return string.Join(" vs ", sides);
    }

    private static string DescribePlayer(ClubGamePlayer player)
    {
        var name = player.Name.TrimStart('@');
        return player.FactionName is null ? name : $"{name} ({player.FactionName})";
    }
}
