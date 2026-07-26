using AirportAPI.Models;

namespace AirportAPI.Repositories.Interfaces;

public interface IAirportRepository
{
    Task<IEnumerable<Airport>> GetAllAsync();

    Task<Airport?> GetByIdAsync(int id);

    Task AddAsync(Airport airport);

    Task UpdateAsync(Airport airport);

    Task DeleteAsync(int id);
}