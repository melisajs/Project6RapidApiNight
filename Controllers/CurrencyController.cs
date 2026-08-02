using Microsoft.AspNetCore.Mvc;
using Project6RapidApiNight.Services.Interfaces;

namespace Project6RapidApiNight.Controllers
{
    public class CurrencyController(ICurrencyApiService currencyService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View(await currencyService.ConvertAsync("USD", "EUR", 1));
        }
    }
}
