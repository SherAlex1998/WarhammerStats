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

    public async Task<List<RegistrationEntity>> GetAcceptedFromDateAsync(DateOnly fromDate, CancellationToken cancellationToken)
    {
        var acceptedIds = _db.Database.SqlQuery<long>(
            $"SELECT registration_id AS \"Value\" FROM current_registrations");

        return await _db.Registrations
            .AsNoTracking()
            .Where(row => row.GameDate >= fromDate && acceptedIds.Contains(row.Id))
            .OrderBy(row => row.GameDate)
            .ThenBy(row => row.TableNumber)
            .ThenBy(row => row.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<RegistrationEntity>> GetNeedsReviewFromDateAsync(DateOnly fromDate, CancellationToken cancellationToken)
    {
        var messageIds = _db.Messages
            .Where(row => row.Status == MessageStatus.NeedsReview)
            .Select(row => row.Id);

        var cancelledDates = _db.GameDays
            .Where(row => row.IsCancelled)
            .Select(row => row.Date);

        return await _db.Registrations
            .AsNoTracking()
            .Where(row => row.GameDate >= fromDate)
            .Where(row => messageIds.Contains(row.MessageId))
            .Where(row => !cancelledDates.Contains(row.GameDate))
            .OrderBy(row => row.GameDate)
            .ThenBy(row => row.TableNumber)
            .ThenBy(row => row.Id)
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
