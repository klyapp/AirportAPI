using AirportAPI.Configurations;
using AirportAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AirportAPI.Data;

public class AirportDbContext : DbContext
{
    public AirportDbContext(DbContextOptions<AirportDbContext> options)
        : base(options)
    {
    }

    public DbSet<Airport> Airports => Set<Airport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AirportConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}