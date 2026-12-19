using System.Text.Json;
using DentalRes.Model.Configuration;
using DentalRes.Model.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace DentalRes.Worker.Consumers;

/// <summary>
/// Listens to the e-mail queue and processes each message in the background.
/// A message is acknowledged only after it has been processed, so nothing is lost if the Worker stops.
/// </summary>
public sealed class EmailQueueConsumer(RabbitMqSettings settings, ILogger<EmailQueueConsumer> logger)
    : BackgroundService
{
    // Messages handed to this consumer at once; the rest wait in the queue.
    private const ushort PrefetchCount = 10;

    private static readonly TimeSpan MaxConnectDelay = TimeSpan.FromSeconds(30);

    private IConnection? _connection;
    private IChannel? _channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _connection = await ConnectWithRetryAsync(stoppingToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        // Same arguments as the API's publisher, so whichever starts first creates the same queue.
        await _channel.QueueDeclareAsync(QueueNames.Email, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: stoppingToken);
        await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: PrefetchCount, global: false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += HandleMessageAsync;

        await _channel.BasicConsumeAsync(QueueNames.Email, autoAck: false, consumer, stoppingToken);
        logger.LogInformation("Listening for messages on queue {Queue}.", QueueNames.Email);

        // Messages arrive through the event handler; keep the service alive until shutdown.
        await Task.Delay(Timeout.Infinite, stoppingToken).ContinueWith(_ => { }, CancellationToken.None);
    }

    private async Task HandleMessageAsync(object sender, BasicDeliverEventArgs delivery)
    {
        var channel = ((AsyncEventingBasicConsumer)sender).Channel;
        var messageId = delivery.BasicProperties.MessageId ?? "(no id)";

        EmailMessage? message;
        try
        {
            message = JsonSerializer.Deserialize<EmailMessage>(delivery.Body.Span, JsonSerializerOptions.Web);
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "Message {MessageId} on {Queue} is not a valid EmailMessage and is discarded.",
                messageId, QueueNames.Email);
            message = null;
        }

        if (message is null || string.IsNullOrWhiteSpace(message.To))
        {
            // A malformed message can never succeed, so it is rejected instead of being retried forever.
            await channel.BasicRejectAsync(delivery.DeliveryTag, requeue: false);
            return;
        }

        logger.LogInformation("Received e-mail {MessageId} for {To} with subject \"{Subject}\".",
            messageId, message.To, message.Subject);

        await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false);
    }

    private async Task<IConnection> ConnectWithRetryAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = settings.Host,
            Port = settings.Port,
            UserName = settings.Username,
            Password = settings.Password,
            ClientProvidedName = "DentalRes.Worker",
            // After a network failure the client reconnects and re-registers this consumer by itself.
            AutomaticRecoveryEnabled = true,
            TopologyRecoveryEnabled = true
        };

        var delay = TimeSpan.FromSeconds(1);
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                var connection = await factory.CreateConnectionAsync(stoppingToken);
                logger.LogInformation("Connected to RabbitMQ at {Host}:{Port}.", settings.Host, settings.Port);
                return connection;
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning(exception, "Connecting to RabbitMQ at {Host}:{Port} failed (attempt {Attempt}). Retrying in {Delay} s.",
                    settings.Host, settings.Port, attempt, delay.TotalSeconds);
                await Task.Delay(delay, stoppingToken);
                delay = TimeSpan.FromTicks(Math.Min(delay.Ticks * 2, MaxConnectDelay.Ticks));
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);

        if (_channel is not null)
        {
            await _channel.CloseAsync(cancellationToken);
            await _channel.DisposeAsync();
        }

        if (_connection is not null)
        {
            await _connection.CloseAsync(cancellationToken);
            await _connection.DisposeAsync();
        }
    }
}
