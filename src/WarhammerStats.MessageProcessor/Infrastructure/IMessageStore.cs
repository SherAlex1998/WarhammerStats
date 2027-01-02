using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Infrastructure;

public interface IMessageStore
{
    Task<QueuedMessage?> TakeNextAsync(CancellationToken cancellationToken);

    Task<List<string>> FindBookingProblemsAsync(ProcessingResult result, CancellationToken cancellationToken);

    Task<List<int>> FindTakenTablesAsync(QueuedMessage queued, ProcessingResult result, CancellationToken cancellationToken);

    Task<List<int>> GetFreeTablesAsync(DateOnly date, CancellationToken cancellationToken);

    Task<bool> SaveResultAsync(QueuedMessage queued, ProcessingResult result, CancellationToken cancellationToken);

    Task<bool> ReturnToQueueAsync(QueuedMessage queued, string error, CancellationToken cancellationToken);

    Task<bool> MarkFailedAsync(QueuedMessage queued, string error, CancellationToken cancellationToken);
}
