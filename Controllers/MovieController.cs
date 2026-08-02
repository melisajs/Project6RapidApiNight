using Microsoft.AspNetCore.Mvc;
using Project6RapidApiNight.Services.Interfaces;

namespace Project6RapidApiNight.Controllers
{
    public class MovieController(IMovieApiService movieService) : Controller
    {
        public async Task<IActionResult> MovieList()
        {
            return View((await movieService.GetTopMoviesAsync()).ToList());
        }
    }
}
