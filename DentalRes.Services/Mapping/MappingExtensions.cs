using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace DentalRes.Services.Mapping;

public static class MappingExtensions
{
    /// <summary>
    /// Registers Mapster. Properties with the same name are mapped by convention; every mapping that
    /// needs extra rules (e.g. Grad.Naziv to GradNaziv) goes into an IRegister class in this assembly.
    /// </summary>
    public static IServiceCollection AddDentalResMapping(this IServiceCollection services)
    {
        var config = new TypeAdapterConfig();
        config.Scan(typeof(MappingExtensions).Assembly);

        // Builds every registered mapping now, so a broken mapping fails at startup instead of on a request.
        config.Compile();

        services.AddSingleton(config);
        services.AddSingleton<IMapper>(new Mapper(config));
        return services;
    }
}
