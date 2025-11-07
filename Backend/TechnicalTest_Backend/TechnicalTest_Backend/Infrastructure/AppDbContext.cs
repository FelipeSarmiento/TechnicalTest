using Microsoft.EntityFrameworkCore;
using TechnicalTest_Backend.Domain.Models;

namespace TechnicalTest_Backend.Domain;

public class AppDbContext : DbContext
{
    public DbSet<Sensor> sensors => Set<Sensor>();
    public DbSet<Alert> alerts => Set<Alert>();
    public DbSet<Config> configs => Set<Config>();
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sensor>()
            .HasMany(s => s.Alerts)
            .WithOne(a => a.Sensor)
            .HasForeignKey(a => a.SensorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Sensor>()
            .HasOne(s => s.Config)
            .WithOne(c => c.Sensor)
            .HasForeignKey<Config>(c => c.SensorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
    
}