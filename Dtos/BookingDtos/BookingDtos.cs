namespace Project6RapidApiNight.Dtos.BookingDtos;

public sealed class DestinationDto
{
    public string DestinationId { get; set; } = string.Empty;
    public string SearchType { get; set; } = "CITY";
    public string Name { get; set; } = string.Empty;
}

public sealed class HotelSummaryDto
{
    public long HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public decimal ReviewScore { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal? DistanceFromCenter { get; set; }
    public List<string> Facilities { get; set; } = [];
    public decimal Price { get; set; }
    public string Currency { get; set; } = "EUR";
    public string PropertyType { get; set; } = "Hotel";
}

public sealed class HotelDetailDto
{
    public long HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public decimal ReviewScore { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CheckIn { get; set; } = string.Empty;
    public string CheckOut { get; set; } = string.Empty;
    public List<string> Facilities { get; set; } = [];
    public List<string> Policies { get; set; } = [];
    public List<string> Photos { get; set; } = [];
    public string LocationInformation { get; set; } = string.Empty;
    public string ContactInformation { get; set; } = string.Empty;
    public decimal? PricePerNight { get; set; }
}
