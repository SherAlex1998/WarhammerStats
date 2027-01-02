using WarhammerStats.TelegramBot.Models;

namespace WarhammerStats.TelegramBot.Texts;

public static class GroupText
{
    public static string DescribeNewGame(ClubGame game)
    {
        return DescribeDateAndGame(game);
    }

    public static string DescribeCancelledGame(ClubGame game)
    {
        return $"Игра отменена, стол {game.TableNumber} свободен\n{DescribeDateAndGame(game)}";
    }

    public static string DescribeTakenTable(int tableNumber, List<int> freeTables)
    {
        return $"Стол {tableNumber} уже занят, вы не сможете зарегистрировать на него игру. {DescribeFreeTables(freeTables)}";
    }

    private static string DescribeDateAndGame(ClubGame game)
    {
        return $"📅 {GameText.DescribeDate(game.GameDate)}\n{GameText.DescribeGame(game)}";
    }

    private static string DescribeFreeTables(List<int> freeTables)
    {
        if (freeTables.Count == 0) return "Свободных столов на этот день нет.";
        return $"Свободные столы: {string.Join(", ", freeTables)}";
    }
}
