namespace DentalRes.Services.Interfaces;

public interface IMessagePublisher
{
    /// <summary>
    /// Serializes the message as JSON and publishes it to the queue. Completes when the broker
    /// has confirmed that it stored the message.
    /// </summary>
    Task PublishAsync<T>(string queueName, T message, CancellationToken cancellationToken = default)
        where T : class;
}
