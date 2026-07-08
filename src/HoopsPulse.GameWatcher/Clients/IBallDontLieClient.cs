using HoopsPulse.GameWatcher.models;

namespace HoopsPulse.GameWatcher.clients;
public interface IBallDontLieClient
{
    Task<List<BallDontLieGame>> GetGamesForDateAsync(DateOnly date);
}