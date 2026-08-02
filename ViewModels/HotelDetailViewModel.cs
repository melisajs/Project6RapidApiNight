using Project6RapidApiNight.Dtos.BookingDtos;
namespace Project6RapidApiNight.ViewModels;
public sealed class HotelDetailViewModel
{
    public HotelDetailDto Hotel { get; set; } = new();
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public int NumberOfNights => Math.Max(1, (CheckOutDate.Date - CheckInDate.Date).Days);
    public decimal? EstimatedPrice => Hotel.PricePerNight * NumberOfNights;
    public string? ErrorMessage { get; set; }
}
