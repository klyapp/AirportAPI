using AirportAPI.DTOs;
using AirportAPI.Models;
using AirportAPI.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AirportAPI.Controllers;

// Управление аэропортами.
[ApiController]
[Route("api/[controller]")]
public class AirportController : ControllerBase
{
    private readonly IAirportService _airportService;
    private readonly IMapper _mapper;

    public AirportController(
        IAirportService airportService,
        IMapper mapper)
    {
        _airportService = airportService;
        _mapper = mapper;
    }

    // Получить список всех аэропортов.
    // <response code="200">Список аэропортов.</response>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AirportDto>>> GetAll()
    {
        var airports = await _airportService.GetAllAsync();

        return Ok(_mapper.Map<IEnumerable<AirportDto>>(airports));
    }

    // Получить аэропорт по идентификатору.
    // <param name="id">Идентификатор аэропорта.</param>
    // <response code="200">Аэропорт найден.</response>
    // <response code="404">Аэропорт не найден.</response>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AirportDto>> GetById(int id)
    {
        var airport = await _airportService.GetByIdAsync(id);

        if (airport == null)
            return NotFound();

        return Ok(_mapper.Map<AirportDto>(airport));
    }
    
    // Создать новый аэропорт.
    // <response code="201">Аэропорт успешно создан.</response>
    // <response code="400">Некорректные данные.</response>
    [HttpPost]
    public async Task<ActionResult<AirportDto>> Create(CreateAirportDto dto)
    {
        var airport = _mapper.Map<Airport>(dto);

        await _airportService.AddAsync(airport);

        var result = _mapper.Map<AirportDto>(airport);

        return CreatedAtAction(
            nameof(GetById),
            new { id = airport.Id },
            result);
    }

    // Обновить аэропорт.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateAirportDto dto)
    {
        var airport = await _airportService.GetByIdAsync(id);

        if (airport == null)
            return NotFound();

        _mapper.Map(dto, airport);

        await _airportService.UpdateAsync(airport);

        return NoContent();
    }
    
    // Удалить аэропорт.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _airportService.DeleteAsync(id);

        return NoContent();
    }
}