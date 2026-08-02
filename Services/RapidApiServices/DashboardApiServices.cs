using Newtonsoft.Json.Linq;
using Project6RapidApiNight.Dtos.CryptoDtos;
using Project6RapidApiNight.Dtos.CurrencyDtos;
using Project6RapidApiNight.Dtos.FoodDtos;
using Project6RapidApiNight.Dtos.NewsDtos;
using Project6RapidApiNight.Dtos.WeatherDtos;
using Project6RapidApiNight.Dtos.FuelDtos;
using Project6RapidApiNight.Services.Interfaces;

namespace Project6RapidApiNight.Services.RapidApiServices;

public sealed class WeatherApiService(IHttpClientFactory f, IConfiguration c, ILogger<WeatherApiService> l) : RapidApiServiceBase(f,c,l), IWeatherApiService
{
    public async Task<WeatherDto?> GetCurrentAsync(string city, CancellationToken ct = default) { var j=await GetJsonAsync(Url(c["RapidApi:WeatherBaseUrl"]!,"current.json",("q",city)),c["RapidApi:WeatherHost"]!,ct); if(j is null)return null; return new(){City=Text(j,"location.name"),Temperature=Decimal(j,"current.temp_c"),Description=Text(j,"current.condition.text"),IconUrl=Text(j,"current.condition.icon"),Humidity=(int)Decimal(j,"current.humidity"),WindSpeed=Decimal(j,"current.wind_kph")}; }
}
public sealed class CurrencyApiService(IHttpClientFactory f, IConfiguration c, ILogger<CurrencyApiService> l) : RapidApiServiceBase(f,c,l), ICurrencyApiService
{
    public async Task<decimal?> ConvertAsync(string from,string to,decimal amount,CancellationToken ct=default){var j=await GetJsonAsync(Url(c["RapidApi:CurrencyBaseUrl"]!,"convert",("from",from),("to",to),("amount",amount.ToString(System.Globalization.CultureInfo.InvariantCulture))),c["RapidApi:CurrencyHost"]!,ct);return j is null?null:Decimal(j,"result");}
    public async Task<IReadOnlyList<CurrencyRateDto>> GetEuroRatesAsync(CancellationToken ct=default){var list=new List<CurrencyRateDto>();foreach(var code in new[]{"USD","EUR"}){var v=await ConvertAsync(code,"TRY",1,ct);if(v.HasValue)list.Add(new(){Pair=$"{code} / TRY",Value=v.Value});}return list;}
}
public sealed class CryptoApiService(IHttpClientFactory f,IConfiguration c,ILogger<CryptoApiService> l):RapidApiServiceBase(f,c,l),ICryptoApiService
{
    public async Task<IReadOnlyList<CryptoDto>> GetMarketAsync(CancellationToken ct=default){var j=await GetJsonAsync(Url(c["RapidApi:CryptoBaseUrl"]!,"coins",("referenceCurrencyUuid","yhjMzLPhuIDl"),("limit","50")),c["RapidApi:CryptoHost"]!,ct);var a=j?.SelectToken("data.coins") as JArray;if(a is null)return[];var symbols=new[]{"BTC","ETH","SOL","BNB"};return a.Where(x=>symbols.Contains(Text(x,"symbol"))).Select(x=>new CryptoDto{Name=Text(x,"name"),Symbol=Text(x,"symbol"),Price=Decimal(x,"price"),Change24Hours=Decimal(x,"change"),IconUrl=Text(x,"iconUrl")}).ToList();}
}
public sealed class NewsApiService(IHttpClientFactory f,IConfiguration c,ILogger<NewsApiService> l):RapidApiServiceBase(f,c,l),INewsApiService
{
    public async Task<IReadOnlyList<NewsDto>> GetLatestAsync(CancellationToken ct=default){var j=await GetJsonAsync(Url(c["RapidApi:NewsBaseUrl"]!,"search",("query","international travel"),("country","US"),("lang","en")),c["RapidApi:NewsHost"]!,ct);var a=j?.SelectToken("data") as JArray??j?.SelectToken("articles") as JArray;if(a is null)return[];return a.Take(4).Select(x=>new NewsDto{Headline=Text(x,"title","headline"),Source=Text(x,"source_name","source.name","source"),ImageUrl=Text(x,"photo_url","urlToImage","image"),Url=Text(x,"link","url"),PublishedAt=DateTime.TryParse(Text(x,"published_datetime_utc","publishedAt"),out var d)?d:null}).ToList();}
}
public sealed class FoodApiService(IHttpClientFactory f,IConfiguration c,ILogger<FoodApiService> l):RapidApiServiceBase(f,c,l),IFoodApiService
{
    public async Task<FoodDto?> GetFoodOfTheDayAsync(CancellationToken ct=default)
    {
        var j=await GetJsonAsync(Url(c["RapidApi:FoodBaseUrl"]!,"",("type","random-recipe"),("category","Main Course"),("limit","1")),c["RapidApi:FoodHost"]!,ct);
        var x=j?.SelectToken("data[0]")??j?.SelectToken("recipes[0]")??j?.SelectToken("results[0]")??j?.SelectToken("data")??j;
        if(x is null)return null;
        var description=Text(x,"description","instructions","summary");
        return new(){Name=Text(x,"name","title","recipe_name"),PhotoUrl=Text(x,"image","image_url","photo","thumbnail"),Category=Text(x,"category","category.name"),Cuisine=Text(x,"cuisine","cuisine.name","area"),Description=description.Length>220?description[..220]+"…":description,RecipeUrl=Text(x,"url","source_url","source","video_url")};
    }
}
public sealed class FuelApiService(IHttpClientFactory f,IConfiguration c,ILogger<FuelApiService> l):RapidApiServiceBase(f,c,l),IFuelApiService
{
    public async Task<IReadOnlyList<FuelPriceDto>> GetPricesAsync(CancellationToken ct=default)
    {
        var country=c["RapidApi:FuelCountry"]??"United Kingdom";
        var j=await GetJsonAsync(Url(c["RapidApi:FuelBaseUrl"]!,"",("page","1"),("limit","100")),c["RapidApi:FuelHost"]!,ct);
        var stations=j?.SelectToken("data") as JArray;if(stations is null)return[];
        var values=new List<FuelPriceDto>();
        foreach(var (label,code) in new[]{("Petrol E10","E10"),("Premium Petrol E5","E5"),("Diesel B7","B7")})
        {
            var prices=stations.Select(x=>Decimal(x,$"prices.{code}")).Where(x=>x>0).ToList();
            if(prices.Count>0)values.Add(new(){Type=label,Price=Math.Round(prices.Average()/100m,2),Country=country,Currency="GBP/L"});
        }
        return values;
    }
}
