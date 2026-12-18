using System.Text.Json.Serialization;

namespace DentalRes.Model.Responses;

/// <summary>
/// Standard error body returned by the API for every failed request.
/// </summary>
/// <param name="Message">User friendly description of the error.</param>
/// <param name="TraceId">Request identifier, also written to the server log, used to find the matching log entry.</param>
/// <param name="Detail">Technical details (exception type and stack trace); only filled in the Development environment.</param>
public sealed record ErrorResponse(
    string Message,
    string TraceId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Detail = null);
