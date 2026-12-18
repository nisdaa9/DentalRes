namespace DentalRes.Model.Exceptions;

/// <summary>
/// The current user is authenticated but not allowed to perform the action
/// (e.g. changing another patient's appointment). Mapped to HTTP 403.
/// </summary>
public class ForbiddenException(string message) : Exception(message);
