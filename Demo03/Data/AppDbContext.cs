using Demo03.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo03.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Plan> Plans => Set<Plan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Plan>().HasData(
            new Plan
            {
                Id = 1,
                Name = "Standard",
                Description = "Test",
                DurationDays = 90,
                Price = 1000.00m,
                IsActive = true
            },
            new Plan
            {
                Id = 2,
                Name = "Premium",
                Description = "Test",
                DurationDays = 180,
                Price = 1800.00m,
                IsActive = false
            },
            new Plan
            {
                Id = 3,
                Name = "Basic",
                Description = "Test",
                DurationDays = 30,
                Price = 500.00m,
                IsActive = true
            });

        base.OnModelCreating(modelBuilder);
    }
}
