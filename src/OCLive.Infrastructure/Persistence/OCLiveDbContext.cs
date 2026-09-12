using Microsoft.EntityFrameworkCore;
using OCLive.Core.Users;

namespace OCLive.Infrastructure.Persistence;

public sealed class OCLiveDbContext(DbContextOptions<OCLiveDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<PasswordCredential> PasswordCredentials => Set<PasswordCredential>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OCLiveDbContext).Assembly);
    }
}
