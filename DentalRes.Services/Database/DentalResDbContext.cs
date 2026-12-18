using Microsoft.EntityFrameworkCore;

namespace DentalRes.Services.Database;

public class DentalResDbContext(DbContextOptions<DentalResDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Picks up every IEntityTypeConfiguration<T> defined in this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DentalResDbContext).Assembly);
    }
}
