using WarhammerStats.Api.Controllers.Responses.Stats;
using WarhammerStats.Api.Models;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.Services.Stats;

public static class StatsCalculator
{
    public static List<FactionCountResponse> CountFactions(List<PlayedGame> games)
    {
        var playerCounts = new Counter<string>();
        var gameCounts = new Counter<string>();
        foreach (var game in games)
        {
            var gameFactionIds = new HashSet<string>();
            foreach (var player in game.Players)
            {
                if (player.FactionId is null) continue;

                playerCounts.Add(player.FactionId);
                var isNewInGame = gameFactionIds.Add(player.FactionId);
                if (isNewInGame) gameCounts.Add(player.FactionId);
            }
        }

        return playerCounts.GetMostFrequent()
            .Select(factionId => new FactionCountResponse
            {
                FactionId = factionId,
                PlayerCount = playerCounts.GetCount(factionId),
                GameCount = gameCounts.GetCount(factionId),
            })
            .ToList();
    }

    public static List<MatchupResponse> CountMatchups(List<PlayedGame> games)
    {
        var counts = new Counter<(string First, string Second)>();
        foreach (var game in games)
        {
            if (!game.IsDuel()) continue;

            var first = game.Players[0].FactionId;
            var second = game.Players[1].FactionId;
            if (first is null || second is null) continue;

            var isOrdered = string.CompareOrdinal(first, second) <= 0;
            counts.Add(isOrdered ? (first, second) : (second, first));
        }

        return counts.GetMostFrequent()
            .Select(pair => new MatchupResponse
            {
                FirstFactionId = pair.First,
                SecondFactionId = pair.Second,
                GameCount = counts.GetCount(pair),
            })
            .ToList();
    }

    public static List<GameDayCountResponse> CountByGameDay(List<PlayedGame> games)
    {
        return games
            .GroupBy(game => game.Game.GameDate)
            .Select(day => new GameDayCountResponse { Date = day.Key, GameCount = day.Count() })
            .OrderBy(day => day.Date)
            .ToList();
    }

    public static Counter<long> CountGamesByAccount(List<PlayedGame> games)
    {
        var counts = new Counter<long>();
        foreach (var game in games)
        {
            foreach (var player in game.Players)
            {
                if (player.AccountId is not null) counts.Add(player.AccountId.Value);
            }
        }
        return counts;
    }

    public static Counter<(long First, long Second)> CountGamesByRivals(List<PlayedGame> games)
    {
        var counts = new Counter<(long First, long Second)>();
        foreach (var game in games)
        {
            if (!game.IsDuel()) continue;

            var first = game.Players[0].AccountId;
            var second = game.Players[1].AccountId;
            if (first is null || second is null) continue;

            counts.Add((Math.Min(first.Value, second.Value), Math.Max(first.Value, second.Value)));
        }
        return counts;
    }

    public static string? FindFavouriteFaction(List<PlayedGame> games, long accountId)
    {
        var counts = new Counter<string>();
        foreach (var game in games)
        {
            foreach (var player in game.Players)
            {
                if (player.AccountId == accountId && player.FactionId is not null) counts.Add(player.FactionId);
            }
        }
        return counts.GetMostFrequent().FirstOrDefault();
    }

    public static long? FindFrequentRival(List<PlayedGame> games, long accountId)
    {
        var counts = new Counter<long>();
        foreach (var game in games)
        {
            if (!game.IsDuel()) continue;

            foreach (var player in game.Players)
            {
                if (player.AccountId is not null && player.AccountId != accountId) counts.Add(player.AccountId.Value);
            }
        }

        var rivals = counts.GetMostFrequent();
        return rivals.Count == 0 ? null : rivals[0];
    }
}
