namespace AirportAPI.DTOs;

public class AirportDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string IataCode { get; set; } = string.Empty;
}