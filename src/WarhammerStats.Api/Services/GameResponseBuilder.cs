using WarhammerStats.Api.Controllers.Responses.Games;
using WarhammerStats.Api.Repositories;
using WarhammerStats.Database.Accounts;
using WarhammerStats.Database.Games;

namespace WarhammerStats.Api.Services;

public sealed class GameResponseBuilder
{
    private readonly GameRepository _games;
    private readonly AccountRepository _accounts;
    private readonly ReferenceDataRepository _referenceData;

    public GameResponseBuilder(
        GameRepository games, AccountRepository accounts, ReferenceDataRepository referenceData)
    {
        _games = games;
        _accounts = accounts;
        _referenceData = referenceData;
    }

    public async Task<List<GameResponse>> BuildAsync(List<GameEntity> games, CancellationToken cancellationToken)
    {
        var responsesByGameId = await BuildByGameIdAsync(games, cancellationToken);
        return games.Select(game => responsesByGameId[game.Id]).ToList();
    }

    public async Task<Dictionary<long, GameResponse>> BuildByGameIdAsync(
        List<GameEntity> games, CancellationToken cancellationToken)
    {
        var gameIds = games.Select(game => game.Id).ToList();
        var players = await _games.GetPlayersAsync(gameIds, cancellationToken);

        var accounts = await _accounts.GetByIdsAsync(GetAccountIds(players), cancellationToken);
        var systemNames = await _referenceData.GetSystemNamesByIdAsync(cancellationToken);
        var factionNames = await _referenceData.GetFactionNamesByIdAsync(cancellationToken);

        var responses = new Dictionary<long, GameResponse>();
        foreach (var game in games)
        {
            var gamePlayers = players
                .Where(player => player.GameId == game.Id)
                .Select(player => ToPlayerResponse(player, accounts, factionNames))
                .ToList();
            responses[game.Id] = ToGameResponse(game, gamePlayers, systemNames);
        }
        return responses;
    }

    private static List<long> GetAccountIds(List<GamePlayerEntity> players)
    {
        var accountIds = new List<long>();
        foreach (var player in players)
        {
            if (player.AccountId is not null) accountIds.Add(player.AccountId.Value);
        }
        return accountIds;
    }

    private static GameResponse ToGameResponse(
        GameEntity row, List<PlayerResponse> players, Dictionary<string, string> systemNames)
    {
        return new GameResponse
        {
            Id = row.Id,
            CreatedByAccountId = row.CreatedByAccountId,
            GameDate = row.GameDate,
            TableNumber = row.TableNumber,
            SystemId = row.SystemId,
            SystemName = FindName(systemNames, row.SystemId),
            Points = row.Points,
            OpponentsNeeded = row.OpponentsNeeded,
            Players = players,
        };
    }

    private static PlayerResponse ToPlayerResponse(
        GamePlayerEntity row, Dictionary<long, AccountEntity> accounts, Dictionary<string, string> factionNames)
    {
        var account = row.AccountId is null ? null : accounts[row.AccountId.Value];

        return new PlayerResponse
        {
            AccountId = row.AccountId,
            Name = account is null ? row.Name : account.Name,
            IsRegistered = account is not null && account.RegisteredAt is not null,
            Side = row.Side,
            FactionId = row.FactionId,
            FactionName = FindName(factionNames, row.FactionId),
            FactionQuote = row.FactionQuote,
        };
    }

    private static string? FindName(Dictionary<string, string> names, string? id)
    {
        if (id is null) return null;
        return names.GetValueOrDefault(id);
    }
}
