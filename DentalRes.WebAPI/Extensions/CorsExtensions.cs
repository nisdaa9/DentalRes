using DentalRes.Model.Configuration;

namespace DentalRes.WebAPI.Extensions;

public static class CorsExtensions
{
    public const string PolicyName = "DentalResCors";

    /// <summary>
    /// The single CORS policy of the API. Only the origins listed in CORS_ALLOWED_ORIGINS may call it from a browser.
    /// </summary>
    public static IServiceCollection AddDentalResCors(this IServiceCollection services, CorsSettings settings)
    {
        services.AddCors(options => options.AddPolicy(PolicyName, policy => policy
            .WithOrigins(settings.AllowedOrigins.ToArray())
            .AllowAnyHeader()
            .AllowAnyMethod()));

        return services;
    }
}
