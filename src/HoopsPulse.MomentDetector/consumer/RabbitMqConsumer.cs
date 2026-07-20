using HoopsPulse.Contracts;
using HoopsPulse.MomentDetector.events;
using HoopsPulse.MomentDetector.publisher;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;


namespace HoopsPulse.MomentDetector.consumers;
public class RabbitMqConsumer : BackgroundService
{
    private readonly ILogger<RabbitMqConsumer> _logger;
    private RabbitMqPublisher _publisher;
    private MomentRuleEngine _momentRuleEngine = new();
    private IConnection? _connection;
    private IChannel? _channel;
    private const string ExchangeName = "game-events";
    private const string QueueName = "moment-detector-queue";

    public RabbitMqConsumer(ILogger<RabbitMqConsumer> logger, RabbitMqPublisher publisher)
    {
        _logger = logger;
        _publisher = publisher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        _connection = await factory.CreateConnectionAsync(stoppingToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Topic, cancellationToken: stoppingToken);
        await _channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);

        await _channel.QueueBindAsync(QueueName, ExchangeName, routingKey: "#", cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var gameEvent = JsonSerializer.Deserialize<GameEvent>(json);

                _logger.LogInformation("Received {EventType} for game {GameId}", gameEvent?.EventType, gameEvent?.GameId);

                if (gameEvent != null)
                {
                    var moment = _momentRuleEngine.Evaluate(gameEvent);
                    if (moment != null)
                    {
                        _logger.LogInformation("Detected moment: {MomentType} for game {GameId}", moment.MomentType, moment.GameId);
                        await _publisher.PublishAsync(moment);
                    }
                }

                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);

            }
            catch (Exception)
            {

                throw;
            }
        };

        await _channel.BasicConsumeAsync(QueueName, autoAck: false, consumer, cancellationToken: stoppingToken);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
