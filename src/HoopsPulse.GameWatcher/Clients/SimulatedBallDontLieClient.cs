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
            new() { new BallDontLieGame(1, "2026-07-08", 1, "InProgress", "10:00", team1, team2, 0, 0) },
            new() { new BallDontLieGame(1, "2026-07-08", 1, "InProgress", "8:00", team1, team2, 5, 2) },
            new() { new BallDontLieGame(1, "2026-07-08", 2, "InProgress", "12:00", team1, team2, 5, 8) }, 
            new() { new BallDontLieGame(1, "2026-07-08", 2, "Final", "0:00", team1, team2, 20, 15) },
        });
    }

    public Task<List<BallDontLieGame>> GetGamesForDateAsync(DateOnly date)
    {
        var next = _snapshots.Count > 0 ? _snapshots.Dequeue() : _snapshots.Last();
        return Task.FromResult(next);
    }
}