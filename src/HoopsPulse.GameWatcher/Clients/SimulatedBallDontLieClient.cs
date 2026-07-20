using HoopsPulse.GameWatcher.models;
namespace HoopsPulse.GameWatcher.clients;

public class SimulatedBallDontLieClient : IBallDontLieClient
{
    private readonly Queue<List<BallDontLieGame>> _snapshots;

    public SimulatedBallDontLieClient()
    {
        var team1 = new BallDontLieTeam(1, "Lakers", "LAL");
        var team2 = new BallDontLieTeam(2, "Celtics", "BOS");

        _snapshots = new Queue<List<BallDontLieGame>>(new List<List<BallDontLieGame>>
        {
            // Q1 - mixed back-and-forth scoring, just fills the rolling window (no run/close-game triggers expected)
            new() { new BallDontLieGame(1, "2026-07-08", 1, "InProgress", "10:00", team1, team2, 0, 0) },
            new() { new BallDontLieGame(1, "2026-07-08", 1, "InProgress", "8:00", team1, team2, 4, 2) },
            new() { new BallDontLieGame(1, "2026-07-08", 1, "InProgress", "6:00", team1, team2, 6, 6) },
            new() { new BallDontLieGame(1, "2026-07-08", 1, "InProgress", "4:00", team1, team2, 10, 8) },
            new() { new BallDontLieGame(1, "2026-07-08", 1, "InProgress", "2:00", team1, team2, 12, 10) },
            new() { new BallDontLieGame(1, "2026-07-08", 2, "InProgress", "11:00", team1, team2, 14, 12) }, // window now full (5 ScoreChange events tracked)

            // Home team goes on a run - away stays flat at 12
            new() { new BallDontLieGame(1, "2026-07-08", 2, "InProgress", "9:00", team1, team2, 18, 12) },
            new() { new BallDontLieGame(1, "2026-07-08", 2, "InProgress", "7:00", team1, team2, 20, 12) },
            new() { new BallDontLieGame(1, "2026-07-08", 2, "InProgress", "5:00", team1, team2, 24, 12) }, // home +10 unanswered vs. 5-events-ago snapshot -> should trigger ScoringRun

            // Game settles, both teams trade baskets through Q3 into a tight Q4
            new() { new BallDontLieGame(1, "2026-07-08", 3, "InProgress", "10:00", team1, team2, 30, 20) },
            new() { new BallDontLieGame(1, "2026-07-08", 3, "InProgress", "5:00", team1, team2, 34, 28) },
            new() { new BallDontLieGame(1, "2026-07-08", 4, "InProgress", "11:00", team1, team2, 38, 34) }, // margin 4, Q4 -> should trigger CloseGameFinalMinutes
            new() { new BallDontLieGame(1, "2026-07-08", 4, "InProgress", "9:00", team1, team2, 40, 37) },  // margin 3, still close
            new() { new BallDontLieGame(1, "2026-07-08", 4, "Final", "0:00", team1, team2, 45, 42) },       // final, margin 3
        });
    }

    public Task<List<BallDontLieGame>> GetGamesForDateAsync(DateOnly date)
    {
        var next = _snapshots.Count > 0 ? _snapshots.Dequeue() : _snapshots.Last();
        return Task.FromResult(next);
    }
}