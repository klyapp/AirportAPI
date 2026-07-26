using AirportAPI.DTOs;
using AirportAPI.Models;
using AutoMapper;

namespace AirportAPI.Mappings;

public class AirportProfile : Profile
{
    public AirportProfile()
    {
        CreateMap<Airport, AirportDto>();

        CreateMap<CreateAirportDto, Airport>();

        CreateMap<UpdateAirportDto, Airport>();
    }
}