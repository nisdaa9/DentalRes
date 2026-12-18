using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DentalRes.WebAPI.Middleware;

/// <summary>
/// Request data written to the log when a request fails, so the problem can be reproduced:
/// route, query, current user and the (masked) JSON body.
/// </summary>
public sealed record RequestLogDetails(string Method, string Path, string Query, string User, string Body)
{
    private const int MaxBodyLength = 4096;
    private const string Masked = "***";

    // Values of these JSON properties are never written to the log.
    private static readonly string[] SensitiveKeyParts = ["password", "lozinka", "token", "secret"];
    private static readonly string[] SensitiveExactKeys = ["code", "kod"];

    /// <summary>
    /// Allows the JSON body to be read again after the controller has consumed it.
    /// Must be called before the request is passed on.
    /// </summary>
    public static void EnableBodyCapture(HttpRequest request)
    {
        if (IsJson(request))
        {
            request.EnableBuffering();
        }
    }

    public static async Task<RequestLogDetails> CaptureAsync(HttpContext context)
    {
        var request = context.Request;

        return new RequestLogDetails(
            request.Method,
            request.Path.Value ?? string.Empty,
            request.QueryString.Value ?? string.Empty,
            DescribeUser(context.User),
            await ReadBodyAsync(request));
    }

    private static string DescribeUser(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true)
        {
            return "anonymous";
        }

        var id = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "?";
        var name = user.Identity.Name ?? "?";
        return $"{name} (id {id})";
    }

    private static async Task<string> ReadBodyAsync(HttpRequest request)
    {
        if (!IsJson(request))
        {
            return request.ContentLength is > 0 ? $"[{request.ContentType}, {request.ContentLength} bytes]" : "[empty]";
        }

        if (!request.Body.CanSeek)
        {
            return "[not captured]";
        }

        request.Body.Position = 0;
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var buffer = new char[MaxBodyLength + 1];
        var length = await reader.ReadBlockAsync(buffer, 0, buffer.Length);
        request.Body.Position = 0;

        if (length == 0)
        {
            return "[empty]";
        }

        if (length > MaxBodyLength)
        {
            // A truncated body cannot be parsed, so it cannot be masked safely either.
            return $"[body longer than {MaxBodyLength} characters, not logged]";
        }

        return MaskSensitiveValues(new string(buffer, 0, length));
    }

    private static string MaskSensitiveValues(string json)
    {
        try
        {
            var node = JsonNode.Parse(json);
            Mask(node);
            return node?.ToJsonString(new JsonSerializerOptions { WriteIndented = false }) ?? "null";
        }
        catch (JsonException)
        {
            // Invalid JSON may still contain secrets, so only its size is logged.
            return $"[invalid JSON, {json.Length} characters]";
        }
    }

    private static void Mask(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject jsonObject:
                foreach (var key in jsonObject.Select(property => property.Key).ToList())
                {
                    if (IsSensitive(key))
                    {
                        jsonObject[key] = Masked;
                    }
                    else
                    {
                        Mask(jsonObject[key]);
                    }
                }
                break;

            case JsonArray jsonArray:
                foreach (var item in jsonArray)
                {
                    Mask(item);
                }
                break;
        }
    }

    private static bool IsSensitive(string key) =>
        SensitiveExactKeys.Contains(key, StringComparer.OrdinalIgnoreCase) ||
        SensitiveKeyParts.Any(part => key.Contains(part, StringComparison.OrdinalIgnoreCase));

    private static bool IsJson(HttpRequest request) =>
        request.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) == true;
}
