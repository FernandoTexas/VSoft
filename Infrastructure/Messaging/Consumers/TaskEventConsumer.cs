using API.Messaging;
using Infrastructure.Messaging.Events;
using Infrastructure.Messaging.Notifications;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text.Json;

namespace Infrastructure.Messaging.Consumers;

public class TaskEventConsumer(
    TaskAssignedNotificationHandler handler,
    IOptions<RabbitMqOptions> opt) : BackgroundService
{
    private readonly RabbitMqOptions _opt = opt.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _opt.HostName,
                    UserName = _opt.UserName,
                    Password = _opt.Password,
                    VirtualHost = "/"
                };

                await using var conn = await factory.CreateConnectionAsync(stoppingToken);
                await using var ch = await conn.CreateChannelAsync(null, stoppingToken);

                await ch.ExchangeDeclareAsync(_opt.Exchange, ExchangeType.Direct, durable: true, cancellationToken: stoppingToken);
                await ch.QueueDeclareAsync(_opt.Queue, durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
                await ch.QueueBindAsync(_opt.Queue, _opt.Exchange, routingKey: _opt.Queue, cancellationToken: stoppingToken);
                await ch.BasicQosAsync(0, prefetchCount: 1, global: false, cancellationToken: stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(ch);

                consumer.ReceivedAsync += async (_, ea) =>
                {
                    try
                    {
                        var evt = JsonSerializer.Deserialize<TaskAssignedEvent>(ea.Body.Span);
                        if (evt is null)
                        {
                            await ch.BasicAckAsync(ea.DeliveryTag, multiple: false);
                            return;
                        }

                        await handler.NotifyAsync(evt, stoppingToken);
                        await ch.BasicAckAsync(ea.DeliveryTag, multiple: false);
                    }
                    catch
                    {
                        await ch.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
                    }
                };

                var _ = await ch.BasicConsumeAsync(
                    queue: _opt.Queue,
                    autoAck: false,
                    consumer: consumer,
                    cancellationToken: stoppingToken);

                try
                {
                    await Task.Delay(Timeout.Infinite, stoppingToken);
                }
                catch (OperationCanceledException) { }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
