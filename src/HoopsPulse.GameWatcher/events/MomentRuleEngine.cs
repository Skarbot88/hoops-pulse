using HoopsPulse.Contracts;
using HoopsPulse.Contracts.enums;
namespace HoopsPulse.GameWatcher.events;
public class MomentRuleEngine
{
    public Moment? Evaluate(GameEvent gameEvent)
    {
        if (gameEvent.EventType == EventType.ScoreChange 
        && gameEvent.Quarter >= 4 
        && Math.Abs(gameEvent.HomeScore - gameEvent.AwayScore) <=5)
        {
           return new Moment(gameEvent.GameId, "Close game in final minutes", gameEvent.Timestamp, MomentType.CloseGameFinalMinutes);
        }

        return null; 
    }
}