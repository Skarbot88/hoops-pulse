using HoopsPulse.Contracts;
using HoopsPulse.Contracts.enums;
namespace HoopsPulse.MomentDetector.events;
public class MomentRuleEngine
{
    private int eventQueueThreshold = 6;
    private Dictionary<int, Queue<GameEvent>> _eventMemory = new();

    public Moment? Evaluate(GameEvent gameEvent)
    {
        if (gameEvent.EventType == EventType.ScoreChange)
        {
            var recent = TrackRecentEvent(gameEvent);

            var scoringRun = DetectScoringRun(gameEvent, recent);
            if (scoringRun is not null)
            {
                return scoringRun;
            }

            var closeGameMoment = DetectCloseGame(gameEvent);
            if (closeGameMoment is not null) return closeGameMoment;

        }

        return null;
    }

    private Queue<GameEvent> TrackRecentEvent(GameEvent gameEvent)
    {
        if (!_eventMemory.TryGetValue(gameEvent.GameId, out var queue))
        {
            queue = new Queue<GameEvent>();
            _eventMemory[gameEvent.GameId] = queue;
        }

        queue.Enqueue(gameEvent);

        if (queue.Count > eventQueueThreshold)
        {
            queue.Dequeue();
        }

        return queue;
    }

    private Moment? DetectScoringRun(GameEvent current, Queue<GameEvent> recent)
    {
        if (recent.Count < eventQueueThreshold)
        {
            return null;
        }

        var oldest = recent.Peek();
        var homeDelta = current.HomeScore - oldest.HomeScore;
        var awayDelta = current.AwayScore - oldest.AwayScore;

        if (homeDelta >= 10 && awayDelta == 0)
        {
            return new Moment(current.GameId, $"{current.HomeTeam} on a {homeDelta}-0 run", DateTime.UtcNow, MomentType.ScoringRun);
        }

        if (homeDelta == 0 && awayDelta >= 10)
        {
            return new Moment(current.GameId, $"{current.AwayTeam} on a {awayDelta}-0 run", DateTime.UtcNow, MomentType.ScoringRun);
        }

        return null;
    }

    private Moment? DetectCloseGame(GameEvent gameEvent)
    {
        if (gameEvent.Quarter >= 4
        && Math.Abs(gameEvent.HomeScore - gameEvent.AwayScore) <= 5)
        {
            return new Moment(gameEvent.GameId, "Close game in final minutes", gameEvent.Timestamp, MomentType.CloseGameFinalMinutes);
        }
        return null;
    }
}