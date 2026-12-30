using System.Globalization;

namespace WarhammerStats.MessageProcessor.Services;

public static class PointsText
{
    // 1500 is also written as "1 500", "1.500" and "1,5k".
    public static string Pattern(int points)
    {
        var spellings = new List<string> { $@"{points.ToString(CultureInfo.InvariantCulture)}(?!\d)" };

        if (points >= 1000) spellings.Add($@"{points / 1000}[ .]{points % 1000:000}(?!\d)");

        if (points % 100 == 0)
        {
            var thousands = (points / 1000.0).ToString("0.#", CultureInfo.InvariantCulture).Replace(".", "[.,]");
            spellings.Add($@"{thousands}\s*[кk]");
        }

        return $@"(?<!\d[.,]?)(?:{string.Join('|', spellings)})";
    }
}
