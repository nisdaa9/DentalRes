namespace DentalRes.Model.Messaging;

/// <summary>
/// RabbitMQ queue names shared by the API (publisher) and the Worker (consumer).
/// </summary>
public static class QueueNames
{
    public const string Email = "dentalres.email";
}
