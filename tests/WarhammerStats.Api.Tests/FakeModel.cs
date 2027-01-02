using WarhammerStats.MessageProcessor.Infrastructure;
using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.Api.Tests;

public sealed class FakeModel : IRegistrationModel
{
    public Task<bool> IsReadyAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }

    public Task<ModelAnswer> ParseAsync(
        string text, ReferenceData referenceData, int attempt, CancellationToken cancellationToken)
    {
        var game = new ParsedRegistration
        {
            Table = 3,
            Players =
            [
                new ParsedPlayer { Name = "@refused_one", Side = 1 },
                new ParsedPlayer { Name = "@refused_two", Side = 2 },
            ],
        };
        return Task.FromResult(new ModelAnswer
        {
            Parsed = new ParsedMessage { Registrations = [game] },
            Call = new CallInfo { Temperature = 0, WallMs = 0 },
        });
    }
}
