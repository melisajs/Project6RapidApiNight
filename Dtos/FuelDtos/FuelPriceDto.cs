namespace Project6RapidApiNight.Dtos.FuelDtos;
public sealed class FuelPriceDto
{
    public string Type { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "EUR/L";
    public string Country { get; set; } = string.Empty;
}
