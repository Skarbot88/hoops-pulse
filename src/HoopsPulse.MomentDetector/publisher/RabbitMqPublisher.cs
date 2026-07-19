using HoopsPulse.Contracts;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HoopsPulse.MomentDetector.publisher
{
    public class RabbitMqPublisher : IDisposable
    {
        private readonly IConnection _connection;
        private readonly IChannel _channel;
        private const string ExchangeName = "moments";

        public RabbitMqPublisher()
        {
            var factory = new ConnectionFactory { HostName = "localhost" };
            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
            _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
            _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Topic).GetAwaiter().GetResult();
        }

        public async Task PublishAsync(Moment moment)
        {
            var routingKey = moment.MomentType.ToString().ToLowerInvariant();
            var json = JsonSerializer.Serialize(moment);
            var body = Encoding.UTF8.GetBytes(json);

            await _channel.BasicPublishAsync(ExchangeName, routingKey, body);
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
