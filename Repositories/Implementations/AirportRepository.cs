using AirportAPI.Data;
using AirportAPI.Models;
using AirportAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AirportAPI.Repositories.Implementations;

public class AirportRepository : IAirportRepository
{
    private readonly AirportDbContext _context;

    public AirportRepository(AirportDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Airport>> GetAllAsync()
    {
        return await _context.Airports.ToListAsync();
    }

    public async Task<Airport?> GetByIdAsync(int id)
    {
        return await _context.Airports.FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(Airport airport)
    {
        await _context.Airports.AddAsync(airport);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var airport = await _context.Airports.FindAsync(id);

        if (airport == null)
            return;

        _context.Airports.Remove(airport);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateAsync(Airport airport)
    {
        _context.Airports.Update(airport);
        await _context.SaveChangesAsync();
    }
}