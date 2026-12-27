using Microsoft.EntityFrameworkCore;

namespace HandMe.Infrastructure.Persistence;

public sealed class HandMeDbContext(DbContextOptions<HandMeDbContext> options) : DbContext(options)
{
}
