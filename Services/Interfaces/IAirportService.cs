using AirportAPI.Models;

namespace AirportAPI.Services.Interfaces;

public interface IAirportService
{
    Task<IEnumerable<Airport>> GetAllAsync();

    Task<Airport?> GetByIdAsync(int id);

    Task AddAsync(Airport airport);

    Task UpdateAsync(Airport airport);

    Task DeleteAsync(int id);
}