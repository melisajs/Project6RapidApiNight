using Microsoft.AspNetCore.Mvc;
using Project6RapidApiNight.Services.Interfaces;
using Project6RapidApiNight.ViewModels;
namespace Project6RapidApiNight.Controllers;
public sealed class HotelController(IBookingApiService booking,ILogger<HotelController> logger):Controller
{
    [HttpGet] public IActionResult Index()=>RedirectToAction(nameof(Search));
    [HttpGet] public IActionResult Search()=>View(new HotelSearchViewModel());
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Search(HotelSearchViewModel model,CancellationToken ct)
    {
        model.HasSearched=true;if(!ModelState.IsValid)return View(model);
        try{var destination=await booking.FindDestinationAsync(model.Destination,ct);if(destination is null||string.IsNullOrWhiteSpace(destination.DestinationId)){model.ErrorMessage="No destination was found for your search.";return View(model);}model.HotelResults=(await booking.SearchHotelsAsync(destination,model.CheckInDate,model.CheckOutDate,model.GuestCount,ct)).Take(20).ToList();if(model.HotelResults.Count==0)model.ErrorMessage="No properties matched your search. Try different dates or another destination.";}
        catch(Exception ex){logger.LogError(ex,"Hotel search failed for {Destination}.",model.Destination);model.ErrorMessage="Hotel search is temporarily unavailable. Please try again.";}
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Detail(long hotelId,DateTime? checkInDate,DateTime? checkOutDate,int guestCount=2,CancellationToken ct=default)
    {
        var checkIn=checkInDate?.Date??DateTime.Today.AddDays(1);var checkOut=checkOutDate?.Date??checkIn.AddDays(2);var model=new HotelDetailViewModel{CheckInDate=checkIn,CheckOutDate=checkOut>checkIn?checkOut:checkIn.AddDays(1),GuestCount=Math.Max(1,guestCount)};
        if(hotelId<=0){model.ErrorMessage="A valid hotel ID is required.";return View(model);}
        try{var hotel=await booking.GetHotelDetailAsync(hotelId,model.CheckInDate,model.CheckOutDate,model.GuestCount,ct);if(hotel is null)model.ErrorMessage="Hotel details are currently unavailable.";else model.Hotel=hotel;}catch(Exception ex){logger.LogError(ex,"Hotel detail failed for {HotelId}.",hotelId);model.ErrorMessage="We could not load this hotel. Please try again.";}
        return View(model);
    }
}
