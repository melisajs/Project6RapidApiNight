namespace Project6RapidApiNight.Dtos.CryptoDtos;

public sealed class CryptoDto
{
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Change24Hours { get; set; }
    public string IconUrl { get; set; } = string.Empty;
}
