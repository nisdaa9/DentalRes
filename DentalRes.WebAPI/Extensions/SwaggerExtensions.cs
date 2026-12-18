using Microsoft.OpenApi;

namespace DentalRes.WebAPI.Extensions;

public static class SwaggerExtensions
{
    private const string BearerScheme = "Bearer";

    /// <summary>
    /// Swagger with an "Authorize" button: paste the token from /api/auth/login and every request
    /// sends it in the Authorization header.
    /// </summary>
    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "DentalRes API",
                Version = "v1",
                Description = "REST API for finding dental clinics and booking appointments."
            });

            options.AddSecurityDefinition(BearerScheme, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste only the token returned by POST /api/auth/login (without the word Bearer)."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(BearerScheme, document)] = []
            });
        });

        return services;
    }
}
