using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Infrastructure;

public interface IRegistrationModel
{
    Task<bool> IsReadyAsync(CancellationToken cancellationToken);

    Task<ModelAnswer> ParseAsync(string text, ReferenceData referenceData, int attempt, CancellationToken cancellationToken);
}
