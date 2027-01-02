using WarhammerStats.MessageProcessor.Models;

namespace WarhammerStats.MessageProcessor.Services;

public static class AnswerVoting
{
    public static VoteResult FindMajority(List<ParsedMessage?> answers)
    {
        var sameAnswers = answers.GroupBy(answer => VoteKey(answer));
        var majority = sameAnswers.MaxBy(group => group.Count())!.ToList();

        return new VoteResult
        {
            Winner = majority[0],
            Agreement = majority.Count,
            Votes = answers.Count,
        };
    }

    private static string VoteKey(ParsedMessage? answer)
    {
        if (answer is null) return "<invalid>";
        return RegistrationKey.Build(answer.Registrations ?? []);
    }
}

public sealed record VoteResult
{
    public ParsedMessage? Winner { get; init; }

    public required int Agreement { get; init; }
    public required int Votes { get; init; }
}
