using Microsoft.AspNetCore.Mvc;
using Project6RapidApiNight.Services.Interfaces;
using Project6RapidApiNight.ViewModels;
namespace Project6RapidApiNight.Controllers;
public sealed class DashboardController(IWeatherApiService weather,ICurrencyApiService currency,ICryptoApiService crypto,INewsApiService news,IFoodApiService food,IFuelApiService fuel,ILogger<DashboardController> logger):Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model=new DashboardViewModel();
        try
        {
            var weatherTask=weather.GetCurrentAsync("Paris",ct);var currencyTask=currency.GetEuroRatesAsync(ct);var cryptoTask=crypto.GetMarketAsync(ct);var newsTask=news.GetLatestAsync(ct);var foodTask=food.GetFoodOfTheDayAsync(ct);var fuelTask=fuel.GetPricesAsync(ct);
            await Task.WhenAll(weatherTask,currencyTask,cryptoTask,newsTask,foodTask,fuelTask);
            model.Weather=await weatherTask;model.CurrencyRates=(await currencyTask).ToList();model.Cryptocurrencies=(await cryptoTask).ToList();model.News=(await newsTask).ToList();model.FoodOfTheDay=await foodTask;model.FuelPrices=(await fuelTask).ToList();
            if(model.Weather is null&&model.CurrencyRates.Count==0&&model.Cryptocurrencies.Count==0&&model.News.Count==0&&model.FoodOfTheDay is null&&model.FuelPrices.Count==0)model.Warnings.Add("Live data is unavailable. Configure your RapidAPI key and subscriptions, then try again.");
        }catch(Exception ex){logger.LogError(ex,"Dashboard could not be loaded.");model.Warnings.Add("We could not load all dashboard data. Please try again shortly.");}
        return View(model);
    }
}
