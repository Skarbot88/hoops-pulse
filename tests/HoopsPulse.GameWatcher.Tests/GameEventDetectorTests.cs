using HoopsPulse.Contracts.enums;
using HoopsPulse.GameWatcher.EventLogic;
using HoopsPulse.GameWatcher.models;

namespace HoopsPulse.GameWatcher.Tests;

public class GameEventDetectorTests
{
    private readonly GameEventDetector _detector = new();

    private static BallDontLieGame MakeGame(int homeScore, int visitorScore, int period) =>
        new(1, "2026-01-15", period, "InProgress", "5:00",
            new BallDontLieTeam(1, "Lakers", "LAL"),
            new BallDontLieTeam(2, "Celtics", "BOS"),
            homeScore, visitorScore);

    [Fact]
    public void DetectChanges_ScoreIncreases_PublishesScoreChange()
    {
        var previous = MakeGame(homeScore: 50, visitorScore: 48, period: 2);
        var current = MakeGame(homeScore: 52, visitorScore: 48, period: 2);

        var events = _detector.DetectChanges(previous, current).ToList();

        Assert.Contains(events, e => e.EventType == EventType.ScoreChange);
    }

    [Fact]
    public void DetectChanges_NoChange_PublishesNothing()
    {
        var previous = MakeGame(homeScore: 50, visitorScore: 48, period: 2);
        var current = MakeGame(homeScore: 50, visitorScore: 48, period: 2);

        var events = _detector.DetectChanges(previous, current);

        Assert.Empty(events);
    }

    [Fact]
    public void DetectChanges_PeriodChanges_PublishesQuarterEnd()
    {
        var previous = MakeGame(homeScore: 50, visitorScore: 48, period: 2);
        var current = MakeGame(homeScore: 50, visitorScore: 48, period: 3);

        var events = _detector.DetectChanges(previous, current).ToList();

        Assert.Contains(events, e => e.EventType == EventType.QuarterEnd);
    }

    [Fact]
    public void DetectChanges_LeadFlips_PublishesLeadChange()
    {
        var previous = MakeGame(homeScore: 48, visitorScore: 50, period: 4);
        var current = MakeGame(homeScore: 52, visitorScore: 50, period: 4);

        var events = _detector.DetectChanges(previous, current).ToList();

        Assert.Contains(events, e => e.EventType == EventType.LeadChange);
    }

    [Fact]
    public void DetectChanges_ScoreChangeButLeadUnchanged_DoesNotPublishLeadChange()
    {
        var previous = MakeGame(homeScore: 60, visitorScore: 40, period: 4); 
        var current = MakeGame(homeScore: 62, visitorScore: 40, period: 4);  

        var events = _detector.DetectChanges(previous, current).ToList();

        Assert.DoesNotContain(events, e => e.EventType == EventType.LeadChange);
    }
}