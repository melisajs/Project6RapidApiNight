namespace Project6RapidApiNight.Dtos.CurrencyDtos;

public sealed class CurrencyRateDto
{
    public string Pair { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public decimal Change { get; set; }
}
