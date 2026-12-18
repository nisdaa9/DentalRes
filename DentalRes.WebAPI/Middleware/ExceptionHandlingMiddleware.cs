using DentalRes.Model.Exceptions;
using DentalRes.Model.Responses;

namespace DentalRes.WebAPI.Middleware;

/// <summary>
/// Catches every exception thrown while handling a request and turns it into an <see cref="ErrorResponse"/>
/// with the matching HTTP status. Technical details are only returned in the Development environment.
/// </summary>
public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    private const string UnexpectedErrorMessage =
        "Došlo je do neočekivane greške na serveru. Pokušajte ponovo kasnije.";

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            BusinessException => (StatusCodes.Status400BadRequest, exception.Message),
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, UnexpectedErrorMessage)
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path} (trace {TraceId}).",
                context.Request.Method, context.Request.Path, context.TraceIdentifier);
        }
        else
        {
            logger.LogWarning("{ExceptionType} for {Method} {Path} (trace {TraceId}): {Message}",
                exception.GetType().Name, context.Request.Method, context.Request.Path,
                context.TraceIdentifier, exception.Message);
        }

        var detail = environment.IsDevelopment() ? exception.ToString() : null;

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(
            new ErrorResponse(message, context.TraceIdentifier, detail),
            context.RequestAborted);
    }
}
