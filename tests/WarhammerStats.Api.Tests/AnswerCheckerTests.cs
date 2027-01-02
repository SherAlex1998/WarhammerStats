using WarhammerStats.MessageProcessor.Models;
using WarhammerStats.MessageProcessor.Services;
using Xunit;

namespace WarhammerStats.Api.Tests;

public sealed class AnswerCheckerTests
{
    [Fact]
    public void Full_registration_has_no_problems()
    {
        Assert.Empty(Check("Стол 3 @ivan vs @petr", true, Game(3, "@ivan", "@petr")));
        Assert.Empty(Check("Стол 3, я против @petr", true, Game(3, "я", "@petr")));
    }

    [Fact]
    public void Game_without_a_table_needs_review()
    {
        Assert.Equal(["no_table"], Check("@ivan vs @petr", true, Game(null, "@ivan", "@petr")));
    }

    [Fact]
    public void Player_without_a_nickname_needs_review()
    {
        Assert.Equal(["player_without_nickname:Тимур"], Check("Стол 3 Тимур vs @petr", true, Game(3, "Тимур", "@petr")));
        Assert.Equal(["player_without_nickname:я"], Check("Стол 3, я против @petr", false, Game(3, "я", "@petr")));
    }

    [Fact]
    public void Two_games_at_one_table_need_review()
    {
        var problems = Check(
            "Стол 3 @ivan vs @petr, стол 3 @anna vs @olga", true, Game(3, "@ivan", "@petr"), Game(3, "@anna", "@olga"));

        Assert.Equal(["same_table_twice:3"], problems);
    }

    private static List<string> Check(string text, bool hasAuthor, params ParsedRegistration[] games)
    {
        var message = new IncomingMessage { Text = text, SentAt = DateTime.UtcNow, HasAuthor = hasAuthor };
        var vote = new VoteResult { Winner = new ParsedMessage { Registrations = games.ToList() }, Agreement = 3, Votes = 3 };
        var noFactions = AliasMatcher.ForFactions([]);
        return AnswerChecker.Check(message, vote, noFactions, noFactions);
    }

    private static ParsedRegistration Game(int? table, string first, string second)
    {
        return new ParsedRegistration
        {
            Table = table,
            Players = [new ParsedPlayer { Name = first, Side = 1 }, new ParsedPlayer { Name = second, Side = 2 }],
        };
    }
}
