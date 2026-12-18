using DentalRes.Model.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DentalRes.Services.Database.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public const int AdminId = 1;
    public const int PatientId = 2;

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.Property(r => r.Name).IsRequired().HasMaxLength(50);
        builder.HasIndex(r => r.Name).IsUnique();

        // Roles are fixed by the application, so they are part of the schema seed.
        builder.HasData(
            new Role { Id = AdminId, Name = Roles.Admin },
            new Role { Id = PatientId, Name = Roles.Patient });
    }
}
