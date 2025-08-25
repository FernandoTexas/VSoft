using API.Messaging;
using Application.Interfaces.Services;
using Infrastructure.Messaging.Events;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Messaging.Publisher
{    
    public class TaskEventPublisher(IOptions<RabbitMqOptions> opt) : ITaskEventPublisher
    {
        private readonly RabbitMqOptions _opt = opt.Value;

        public async Task PublishAssignedAsync(Guid taskId, Guid assignedUserId, string title, CancellationToken ct = default)
        {

            var factory = new ConnectionFactory { HostName = _opt.HostName, UserName = _opt.UserName, Password = _opt.Password, VirtualHost = "/" };

            await using var conn = await factory.CreateConnectionAsync(ct);

            var channelOptions = new CreateChannelOptions(
                publisherConfirmationsEnabled: true,
                publisherConfirmationTrackingEnabled: true,
                outstandingPublisherConfirmationsRateLimiter: null,
                consumerDispatchConcurrency: null
            );

            await using var ch = await conn.CreateChannelAsync(channelOptions, ct);

            var args = new Dictionary<string, object>
            {
                { "x-queue-type", "classic" }
            };

            await ch.ExchangeDeclareAsync(exchange: _opt.Exchange, ExchangeType.Direct, durable: true, cancellationToken: ct);

            await ch.QueueDeclareAsync(queue: _opt.Queue, durable: true, exclusive: false, autoDelete: false, arguments: args, cancellationToken: ct);

            await ch.QueueBindAsync(queue: _opt.Queue, exchange: _opt.Exchange, routingKey: _opt.Queue, cancellationToken: ct);

            var evt = new TaskAssignedEvent(taskId, assignedUserId, title);
            var body = JsonSerializer.SerializeToUtf8Bytes(evt);

            var props = new BasicProperties
            {
                DeliveryMode = DeliveryModes.Persistent,                
                Headers = null
            };         
            await ch.BasicPublishAsync(
                exchange: _opt.Exchange,
                routingKey: _opt.Queue,
                mandatory: false,
                basicProperties: props,
                body: body,
                cancellationToken: ct
            );


        }
    }
}
