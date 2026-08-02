using Project6RapidApiNight.Dtos.BookingDtos;
namespace Project6RapidApiNight.ViewModels;
public sealed class HotelListViewModel { public string Destination { get; set; } = string.Empty; public List<HotelSummaryDto> Hotels { get; set; } = []; }
