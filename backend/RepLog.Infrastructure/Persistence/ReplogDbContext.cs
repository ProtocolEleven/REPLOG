using Microsoft.EntityFrameworkCore;
using RepLog.Domain.Entities;

namespace RepLog.Infrastructure.Persistence;

public class RepLogDbContext(DbContextOptions<RepLogDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RepLogDbContext).Assembly);
    }
}