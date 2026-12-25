using Microsoft.EntityFrameworkCore;
using WarhammerStats.Database;

namespace WarhammerStats.Api.Repositories;

public sealed class RegistrationRepository
{
    private readonly StatsDbContext _db;

    public RegistrationRepository(StatsDbContext db)
    {
        _db = db;
    }

    public async Task<List<RegistrationEntity>> GetByMessageIdsAsync(List<long> messageIds, CancellationToken cancellationToken)
    {
        return await _db.Registrations
            .AsNoTracking()
            .Where(row => messageIds.Contains(row.MessageId))
            .OrderBy(row => row.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<RegistrationPlayerEntity>> GetPlayersAsync(List<long> registrationIds, CancellationToken cancellationToken)
    {
        return await _db.RegistrationPlayers
            .AsNoTracking()
            .Where(row => registrationIds.Contains(row.RegistrationId))
            .OrderBy(row => row.Id)
            .ToListAsync(cancellationToken);
    }
}
