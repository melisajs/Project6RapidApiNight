using Project6RapidApiNight.Dtos.CryptoDtos;
using Project6RapidApiNight.Dtos.CurrencyDtos;
using Project6RapidApiNight.Dtos.FoodDtos;
using Project6RapidApiNight.Dtos.NewsDtos;
using Project6RapidApiNight.Dtos.WeatherDtos;
using Project6RapidApiNight.Dtos.FuelDtos;

namespace Project6RapidApiNight.ViewModels;

public sealed class DashboardViewModel
{
    public WeatherDto? Weather { get; set; }
    public List<CurrencyRateDto> CurrencyRates { get; set; } = [];
    public List<FuelPriceDto> FuelPrices { get; set; } = [];
    public List<CryptoDto> Cryptocurrencies { get; set; } = [];
    public List<NewsDto> News { get; set; } = [];
    public FoodDto? FoodOfTheDay { get; set; }
    public List<FootballMatchViewModel> FootballData { get; set; } = [];
    public List<string> Warnings { get; set; } = [];
}
public sealed class FootballMatchViewModel { public string HomeTeam { get; set; } = string.Empty; public string AwayTeam { get; set; } = string.Empty; public string Score { get; set; } = string.Empty; public DateTime? MatchTime { get; set; } }
