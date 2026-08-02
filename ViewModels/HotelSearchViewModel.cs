using System.ComponentModel.DataAnnotations;
using Project6RapidApiNight.Dtos.BookingDtos;

namespace Project6RapidApiNight.ViewModels;

public sealed class HotelSearchViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Destination is required.")]
    public string Destination { get; set; } = string.Empty;
    [Required, DataType(DataType.Date)] public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);
    [Required, DataType(DataType.Date)] public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(3);
    [Range(1, 20, ErrorMessage = "Guest count must be at least 1.")] public int GuestCount { get; set; } = 2;
    public List<HotelSummaryDto> HotelResults { get; set; } = [];
    public string? ErrorMessage { get; set; }
    public bool HasSearched { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CheckInDate.Date < DateTime.Today) yield return new("Check-in cannot be earlier than today.", [nameof(CheckInDate)]);
        if (CheckOutDate.Date <= CheckInDate.Date) yield return new("Check-out must be after check-in.", [nameof(CheckOutDate)]);
    }
}
