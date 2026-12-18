namespace DentalRes.Model.Exceptions;

/// <summary>
/// A business rule was violated (e.g. booking an occupied slot). Mapped to HTTP 400.
/// The message is shown to the user, so it must be clear and user friendly.
/// </summary>
public class BusinessException(string message) : Exception(message);
