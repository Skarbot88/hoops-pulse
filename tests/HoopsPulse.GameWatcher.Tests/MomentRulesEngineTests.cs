using HoopsPulse.Contracts;
using HoopsPulse.Contracts.enums;
using HoopsPulse.GameWatcher.events;

namespace   tests.HoopsPulse;

public class MomentsRulesEngineTests()
{
    private readonly MomentRuleEngine _momentRuleEngine = new();


    [Fact]
    public void Evalute_CloseGameFinalMinutes_ReturnsMoment()
    {
        // Arrange
        var gameEvent = new GameEvent(
            GameId: 1,
            HomeTeam: "Team A",
            AwayTeam: "Team B",
            HomeScore: 100,
            AwayScore: 98,
            Quarter: 4,
            TimeRemaining: "00:30",
            Timestamp: DateTime.UtcNow,
            EventType: EventType.ScoreChange
        );

        // Act
        var moment = _momentRuleEngine.Evaluate(gameEvent);

        // Assert
        Assert.NotNull(moment);
        Assert.Equal(MomentType.CloseGameFinalMinutes, moment.MomentType);
    }

    [Fact]
    public void Evalute_BlowoutFinalMinutes_ReturnsNull()
    {
        // Arrange
        var gameEvent = new GameEvent(
            GameId: 1,
            HomeTeam: "Team A",
            AwayTeam: "Team B",
            HomeScore: 100,
            AwayScore: 90,
            Quarter: 4,
            TimeRemaining: "00:30",
            Timestamp: DateTime.UtcNow,
            EventType: EventType.ScoreChange
        );

        // Act
        var moment = _momentRuleEngine.Evaluate(gameEvent);

        // Assert
        Assert.Null(moment);
    }

    [Fact]
    public void Evalute_CloseGameFinalMinutes_ReturnsNull()
    {
        // Arrange
        var gameEvent = new GameEvent(
            GameId: 1,
            HomeTeam: "Team A",
            AwayTeam: "Team B",
            HomeScore: 100,
            AwayScore: 99,
            Quarter: 3,
            TimeRemaining: "00:30",
            Timestamp: DateTime.UtcNow,
            EventType: EventType.ScoreChange
        );

        // Act
        var moment = _momentRuleEngine.Evaluate(gameEvent);

        // Assert
        Assert.Null(moment);
    }


}