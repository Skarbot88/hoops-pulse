using HoopsPulse.Contracts;
using HoopsPulse.Contracts.enums;
using HoopsPulse.MomentDetector.events;

namespace tests.HoopsPulse;

public class MomentsRulesEngineTests()
{
    private readonly MomentRuleEngine _momentRuleEngine = new();

    private static GameEvent MakeEvent(int gameId, int homeScore, int awayScore, int quarter) =>
        new(gameId, "Lakers", "Celtics", homeScore, awayScore, quarter, "5:00", DateTime.UtcNow, EventType.ScoreChange);

    private void PrimeWindow(int gameId, params (int home, int away)[] scores)
    {
        foreach (var (home, away) in scores)
        {
            _momentRuleEngine.Evaluate(MakeEvent(gameId, home, away, quarter: 3));
        }
    }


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

    [Fact]
    public void Evalute_ScoringRunAway_ReturnsScoringRunMoment()
    {
        // Arrange

        PrimeWindow(gameId: 1, (50, 48), (52, 48), (54, 48), (56, 48), (58, 48));

        var triggeringEvent = MakeEvent(1, homeScore: 60, awayScore: 48, quarter: 3);

        // Act
        var moment = _momentRuleEngine.Evaluate(triggeringEvent);

        // Assert
        Assert.NotNull(moment);
        Assert.Equal(MomentType.ScoringRun, moment.MomentType);
        Assert.Equal(@$"Lakers on a 10-0 run", moment.Description);
    }

    [Fact]
    public void Evalute_ScoringRunHome_ReturnsScoringRunMoment()
    {
        // Arrange

        PrimeWindow(gameId: 1, (48, 50), (48,52), (48,54), (48, 56), (48, 58));

        var triggeringEvent = MakeEvent(1, homeScore: 48, awayScore: 60, quarter: 3);

        // Act
        var moment = _momentRuleEngine.Evaluate(triggeringEvent);

        // Assert
        Assert.NotNull(moment);
        Assert.Equal(MomentType.ScoringRun, moment.MomentType);
        Assert.Equal(@$"Celtics on a 10-0 run", moment.Description);
    }

    [Fact]
    public void Evalute_NotScoringRun_ReturnsNull()
    {
        // Arrange

        PrimeWindow(gameId: 1, (48, 50), (48, 52), (48, 54), (48, 56));

        var triggeringEvent = MakeEvent(1, homeScore: 48, awayScore: 60, quarter: 3);

        // Act
        var moment = _momentRuleEngine.Evaluate(triggeringEvent);

        // Assert
        Assert.Null(moment);
    }

}