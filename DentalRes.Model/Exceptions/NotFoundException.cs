namespace DentalRes.Model.Exceptions;

/// <summary>
/// The requested record does not exist. Mapped to HTTP 404.
/// </summary>
public class NotFoundException(string message) : Exception(message);
