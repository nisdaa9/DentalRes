using DentalRes.Model.Responses;
using DentalRes.Services.Database;
using Mapster;

namespace DentalRes.Services.Mapping;

public class UserMappingRegister : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // Role names instead of the link table; requires UserRoles.Role to be loaded.
        config.NewConfig<User, UserResponse>()
            .Map(dest => dest.Roles, src => src.UserRoles.Select(ur => ur.Role.Name).ToList());
    }
}
