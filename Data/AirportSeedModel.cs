namespace AirportAPI.Data.SeedModels;

public class AirportSeedModel
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public double Lat { get; set; }

    public double Lon { get; set; }
}