using HoopsPulse.Contracts;
using HoopsPulse.Contracts.enums;
using HoopsPulse.GameWatcher.models;

namespace HoopsPulse.GameWatcher.EventLogic;
public class GameEventDetector
{
    public IEnumerable<GameEvent> DetectChanges(BallDontLieGame previous, BallDontLieGame current)
    {
        var events = new List<GameEvent>();

        if (previous.HomeTeamScore != current.HomeTeamScore || previous.VisitorTeamScore != current.VisitorTeamScore)
        {
            events.Add(ToGameEvent(current, EventType.ScoreChange));
        }

        if (previous.Period != current.Period)
        {
            events.Add(ToGameEvent(current, EventType.QuarterEnd));
        }

        var previousLeader = Math.Sign(previous.HomeTeamScore - previous.VisitorTeamScore);
        var currentLeader = Math.Sign(current.HomeTeamScore - current.VisitorTeamScore);
        if (previousLeader != 0 && currentLeader != 0 && previousLeader != currentLeader)
        {
            events.Add(ToGameEvent(current, EventType.LeadChange));
        }

        return events;
    }

    public GameEvent ToGameEvent(BallDontLieGame game, EventType type) => new(
        game.Id,
        game.HomeTeam.Name,
        game.VisitorTeam.Name,
        game.HomeTeamScore,
        game.VisitorTeamScore,
        game.Period,
        game.Time,
        DateTime.UtcNow,
        type
    );
}