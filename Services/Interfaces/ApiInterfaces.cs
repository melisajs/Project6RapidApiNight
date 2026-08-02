using Project6RapidApiNight.Dtos.BookingDtos;
using Project6RapidApiNight.Dtos.CryptoDtos;
using Project6RapidApiNight.Dtos.CurrencyDtos;
using Project6RapidApiNight.Dtos.FoodDtos;
using Project6RapidApiNight.Dtos.NewsDtos;
using Project6RapidApiNight.Dtos.WeatherDtos;
using Project6RapidApiNight.Dtos.FuelDtos;
using Project6RapidApiNight.Dtos;

namespace Project6RapidApiNight.Services.Interfaces;

public interface IBookingApiService
{
    Task<DestinationDto?> FindDestinationAsync(string city, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HotelSummaryDto>> SearchHotelsAsync(DestinationDto destination, DateTime checkIn, DateTime checkOut, int guests, CancellationToken cancellationToken = default);
    Task<HotelDetailDto?> GetHotelDetailAsync(long hotelId, DateTime checkIn, DateTime checkOut, int guests, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetHotelPhotosAsync(long hotelId, CancellationToken cancellationToken = default);
}
public interface IWeatherApiService { Task<WeatherDto?> GetCurrentAsync(string city, CancellationToken cancellationToken = default); }
public interface ICurrencyApiService { Task<IReadOnlyList<CurrencyRateDto>> GetEuroRatesAsync(CancellationToken cancellationToken = default); Task<decimal?> ConvertAsync(string from, string to, decimal amount, CancellationToken cancellationToken = default); }
public interface ICryptoApiService { Task<IReadOnlyList<CryptoDto>> GetMarketAsync(CancellationToken cancellationToken = default); }
public interface INewsApiService { Task<IReadOnlyList<NewsDto>> GetLatestAsync(CancellationToken cancellationToken = default); }
public interface IFoodApiService { Task<FoodDto?> GetFoodOfTheDayAsync(CancellationToken cancellationToken = default); }
public interface IFuelApiService { Task<IReadOnlyList<FuelPriceDto>> GetPricesAsync(CancellationToken cancellationToken = default); }
public interface IMovieApiService { Task<IReadOnlyList<ImdbMovieDto>> GetTopMoviesAsync(CancellationToken cancellationToken = default); }
