using Newtonsoft.Json.Linq;
using Project6RapidApiNight.Dtos;
using Project6RapidApiNight.Services.Interfaces;
namespace Project6RapidApiNight.Services.RapidApiServices;
public sealed class MovieApiService(IHttpClientFactory f,IConfiguration c,ILogger<MovieApiService> l):RapidApiServiceBase(f,c,l),IMovieApiService
{
    public async Task<IReadOnlyList<ImdbMovieDto>> GetTopMoviesAsync(CancellationToken ct=default){var j=await GetJsonAsync(c["RapidApi:MovieBaseUrl"]!,c["RapidApi:MovieHost"]!,ct);var a=j as JArray;if(a is null)return[];return a.Select(x=>new ImdbMovieDto{rank=(int)Decimal(x,"rank"),title=Text(x,"title"),image=Text(x,"image"),rating=Text(x,"rating"),imdb_link=Text(x,"imdb_link")}).ToList();}
}
