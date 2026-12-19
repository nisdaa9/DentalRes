using DentalRes.Services.Auth;
using DentalRes.Services.Interfaces;
using DentalRes.Services.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace DentalRes.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the application services. Services that use the DbContext are Scoped,
    /// so they share the request's DbContext; stateless services are Singletons.
    /// </summary>
    public static IServiceCollection AddDentalResServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddMemoryCache();

        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenRevocationService, TokenRevocationService>();

        return services;
    }
}
