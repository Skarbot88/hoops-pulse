using System.Text;
using System.Text.Json;
using HoopsPulse.Contracts;
using RabbitMQ.Client;

namespace HoopsPulse.GameWatcher.publishers;
public class RabbitMqPublisher: IDisposable 
{
    private readonly IConnection _connection;
    private readonly IChannel _channel; 
    private const string ExchangeName = "game-events";
    private const string QueueName = "moment-detector-queue";

    public RabbitMqPublisher()
    {
        var factory = new ConnectionFactory { HostName = "localhost"};
        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Topic).GetAwaiter().GetResult();
    }

    public async Task PublishAsync(GameEvent gameEvent)
    {
        var routingKey = gameEvent.EventType.ToString().ToLowerInvariant();
        var json = JsonSerializer.Serialize(gameEvent);
        var body = Encoding.UTF8.GetBytes(json);

        await _channel.BasicPublishAsync(ExchangeName, routingKey, body);
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
    }