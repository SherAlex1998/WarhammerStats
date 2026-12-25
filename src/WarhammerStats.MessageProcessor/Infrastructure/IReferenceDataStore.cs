using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Infrastructure;

public interface IReferenceDataStore
{
    Task<ReferenceData> LoadAsync(CancellationToken cancellationToken);
}
