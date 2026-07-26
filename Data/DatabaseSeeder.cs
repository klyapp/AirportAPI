using System.Text.Json;
using AirportAPI.Data.SeedModels;
using AirportAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AirportAPI.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AirportDbContext context)
    {
        if (await context.Airports.AnyAsync())
            return;

        var filePath = Path.Combine(AppContext.BaseDirectory, "airports.json");

        if (!File.Exists(filePath))
            return;

        var json = await File.ReadAllTextAsync(filePath);

        var data = JsonSerializer.Deserialize<AirportSeedRoot>(json);

        if (data?.Airports == null)
            return;

        var airports = data.Airports.Select(a => new Airport
        {
            Name = a.Name,
            City = a.City,
            Country = a.Country,
            IataCode = a.Code,
            Latitude = a.Lat,
            Longitude = a.Lon
        });

        await context.Airports.AddRangeAsync(airports);

        await context.SaveChangesAsync();
    }
}