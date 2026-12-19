using System.Text.Json;
using DentalRes.Model.Configuration;
using DentalRes.Services.Interfaces;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace DentalRes.Services.Messaging;

/// <summary>
/// Publishes messages to RabbitMQ over a single, long-lived connection. Registered as a Singleton:
/// opening a connection per message would be slow and exhaust the broker.
/// The connection is opened on the first publish and recovers automatically after network failures.
/// </summary>
public sealed class RabbitMqPublisher(RabbitMqSettings settings, ILogger<RabbitMqPublisher> logger)
    : IMessagePublisher, IAsyncDisposable
{
    private readonly ConnectionFactory _factory = new()
    {
        HostName = settings.Host,
        Port = settings.Port,
        UserName = settings.Username,
        Password = settings.Password,
        ClientProvidedName = "DentalRes.WebAPI",
        AutomaticRecoveryEnabled = true
    };

    // A channel must not be used by two threads at once, so publishing is serialized.
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly HashSet<string> _declaredQueues = [];

    private IConnection? _connection;
    private IChannel? _channel;

    public async Task PublishAsync<T>(string queueName, T message, CancellationToken cancellationToken = default)
        where T : class
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(message, JsonSerializerOptions.Web);
        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            MessageId = Guid.NewGuid().ToString(),
            Type = typeof(T).Name,
            Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
        };

        await _lock.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetChannelAsync(cancellationToken);
            await DeclareQueueAsync(channel, queueName, cancellationToken);

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: queueName,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken);

            logger.LogInformation("Published {MessageType} {MessageId} to queue {Queue}.",
                properties.Type, properties.MessageId, queueName);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Publishing {MessageType} to queue {Queue} failed.", properties.Type, queueName);
            throw;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel is { IsOpen: true })
        {
            return _channel;
        }

        if (_connection is not { IsOpen: true })
        {
            if (_connection is not null)
            {
                await _connection.DisposeAsync();
            }

            _connection = await _factory.CreateConnectionAsync(cancellationToken);
            _declaredQueues.Clear();
            logger.LogInformation("Connected to RabbitMQ at {Host}:{Port}.", settings.Host, settings.Port);
        }

        if (_channel is not null)
        {
            await _channel.DisposeAsync();
        }

        // Publisher confirms: BasicPublishAsync completes only after the broker has accepted the message.
        _channel = await _connection.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
            cancellationToken);
        return _channel;
    }

    private async Task DeclareQueueAsync(IChannel channel, string queueName, CancellationToken cancellationToken)
    {
        if (_declaredQueues.Contains(queueName))
        {
            return;
        }

        // Durable queue: messages survive a broker restart. The Worker declares it with the same arguments.
        await channel.QueueDeclareAsync(queueName, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: cancellationToken);
        _declaredQueues.Add(queueName);
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.DisposeAsync();
        }

        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }

        _lock.Dispose();
    }
}
