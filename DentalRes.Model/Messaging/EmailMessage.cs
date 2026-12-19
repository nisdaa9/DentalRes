namespace DentalRes.Model.Messaging;

/// <summary>
/// An e-mail the Worker should send. Published by the API to <see cref="QueueNames.Email"/>.
/// </summary>
/// <param name="To">Recipient address.</param>
/// <param name="Subject">Subject line.</param>
/// <param name="HtmlBody">Message body as HTML.</param>
public sealed record EmailMessage(string To, string Subject, string HtmlBody);
