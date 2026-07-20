using HoopsPulse.Contracts;
using HoopsPulse.Contracts.enums;
using HoopsPulse.GameWatcher.clients;
using HoopsPulse.GameWatcher.events;
using HoopsPulse.GameWatcher.models;
using HoopsPulse.GameWatcher.publishers;

namespace HoopsPulse.GameWatcher;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IBallDontLieClient _ballDontLieClient;
    private readonly RabbitMqPublisher _publisher;
    private readonly GameEventDetector _detector = new();
    private readonly Dictionary<int, BallDontLieGame> _lastKnownState = new();

    public Worker(ILogger<Worker> logger, IBallDontLieClient ballDontLieClient, RabbitMqPublisher publisher, GameEventDetector detector)
    {
        _logger = logger;
        _ballDontLieClient = ballDontLieClient;
        _detector = detector;
        _publisher = publisher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var responses = await _ballDontLieClient.GetGamesForDateAsync(new DateOnly(2026,02,22));
        foreach (var game in responses)
        {
            Console.WriteLine($"{game.HomeTeam.Name} {game.HomeTeamScore} - {game.VisitorTeamScore} {game.VisitorTeam.Name} (Q{game.Period})");
        }
        while (!stoppingToken.IsCancellationRequested)
        {
            var games = await _ballDontLieClient.GetGamesForDateAsync(new DateOnly(2026,02,22));

            foreach (var game in games)
            {
                if (_lastKnownState.TryGetValue(game.Id, out var previous))
                {
                    foreach (var gameEvent in _detector.DetectChanges(previous, game))
                    {
                        await _publisher.PublishAsync(gameEvent);
                    }
                }
                else
                {
                    // first game empty
                    await _publisher.PublishAsync(ToGameEvent(game, EventType.GameStart));
                }

                _lastKnownState[game.Id] = game;
            }
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }

            //polling for simulated client 
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }

    }

    private static GameEvent ToGameEvent(BallDontLieGame game, EventType type) => new(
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
