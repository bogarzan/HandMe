using HandMe.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace HandMe.Infrastructure.Persistence;

public sealed class HandMeDbContext(DbContextOptions<HandMeDbContext> options) : DbContext(options)
{
    public DbSet<Listing> Listings => Set<Listing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HandMeDbContext).Assembly);
    }
}
