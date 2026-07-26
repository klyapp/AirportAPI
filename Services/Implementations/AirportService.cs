using AirportAPI.Models;
using AirportAPI.Repositories.Interfaces;
using AirportAPI.Services.Interfaces;

namespace AirportAPI.Services.Implementations;

public class AirportService : IAirportService
{
    private readonly IAirportRepository _repository;
    

    public AirportService(IAirportRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Airport>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Airport?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(Airport airport)
    {
        await _repository.AddAsync(airport);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
    
    public async Task UpdateAsync(Airport airport)
    {
        await _repository.UpdateAsync(airport);
    }
}