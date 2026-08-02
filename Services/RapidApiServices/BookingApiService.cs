using Newtonsoft.Json.Linq;
using Project6RapidApiNight.Dtos.BookingDtos;
using Project6RapidApiNight.Services.Interfaces;

namespace Project6RapidApiNight.Services.RapidApiServices;

public sealed class BookingApiService(IHttpClientFactory factory, IConfiguration configuration, ILogger<BookingApiService> logger)
    : RapidApiServiceBase(factory, configuration, logger), IBookingApiService
{
    private string Host => Configuration["RapidApi:BookingHost"] ?? string.Empty;
    private string BaseUrl => Configuration["RapidApi:BookingBaseUrl"] ?? string.Empty;
    public async Task<DestinationDto?> FindDestinationAsync(string city, CancellationToken cancellationToken = default)
    {
        var json = await GetJsonAsync(Url(BaseUrl, "searchDestination", ("query", city)), Host, cancellationToken);
        var item = json?.SelectToken("data[0]") ?? json?.SelectToken("[0]");
        if (item is null) return null;
        return new DestinationDto { DestinationId = Text(item, "dest_id", "destId", "id"), SearchType = Text(item, "search_type", "searchType"), Name = Text(item, "name", "city_name") };
    }
    public async Task<IReadOnlyList<HotelSummaryDto>> SearchHotelsAsync(DestinationDto destination, DateTime checkIn, DateTime checkOut, int guests, CancellationToken cancellationToken = default)
    {
        var json = await GetJsonAsync(Url(BaseUrl, "searchHotels", ("dest_id", destination.DestinationId), ("search_type", destination.SearchType), ("arrival_date", checkIn.ToString("yyyy-MM-dd")), ("departure_date", checkOut.ToString("yyyy-MM-dd")), ("adults", guests.ToString()), ("room_qty", "1"), ("page_number", "1"), ("languagecode", "en-us"), ("currency_code", "EUR")), Host, cancellationToken);
        var items = json?.SelectToken("data.hotels") as JArray ?? json?.SelectToken("data.result") as JArray ?? json?.SelectToken("result") as JArray;
        if (items is null) return [];
        var hotels=items.Take(20).Select(MapHotel).Where(x=>x.HotelId>0).ToList();
        var missing=hotels.Where(x=>string.IsNullOrWhiteSpace(x.ImageUrl)).ToList();
        await Parallel.ForEachAsync(missing,new ParallelOptions{MaxDegreeOfParallelism=4,CancellationToken=cancellationToken},async(hotel,token)=>{hotel.ImageUrl=(await GetHotelPhotosAsync(hotel.HotelId,token)).FirstOrDefault()??string.Empty;});
        return hotels;
    }
    public async Task<HotelDetailDto?> GetHotelDetailAsync(long hotelId, DateTime checkIn, DateTime checkOut, int guests, CancellationToken cancellationToken = default)
    {
        var json = await GetJsonAsync(Url(BaseUrl, "getHotelDetails", ("hotel_id", hotelId.ToString()), ("arrival_date", checkIn.ToString("yyyy-MM-dd")), ("departure_date", checkOut.ToString("yyyy-MM-dd")), ("adults", Math.Max(1,guests).ToString()), ("children_age", "0,17"), ("room_qty", "1"), ("languagecode", "en-us"), ("currency_code", "EUR")), Host, cancellationToken);
        if(json?.SelectToken("status")?.Value<bool>()==false)return null;
        var item = json?.SelectToken("data") ?? json;
        if (item is null) return null;
        var photos = (item.SelectToken("photos") as JArray)?.Select(x => Text(x, "url", "url_max1280", "photoUri")).Where(x => x.Length > 0).Take(8).ToList() ?? [];
        if(photos.Count<3)photos=(await GetHotelPhotosAsync(hotelId,cancellationToken)).Take(8).ToList();
        var facilities = (item.SelectToken("facilities_block.facilities") as JArray ?? item.SelectToken("facilities") as JArray)?.Select(x => Text(x, "name", "facility_name")).Where(x => x.Length > 0).ToList() ?? [];
        var type=Text(item,"accommodation_type_name","property_type");var district=Text(item,"district");var city=Text(item,"city_name_en","city");var description=Text(item,"description","hotel_text.description");
        if(string.IsNullOrWhiteSpace(description))description=$"{type} in {district}, {city}. {string.Join(", ",facilities.Take(4))}.";
        return new HotelDetailDto { HotelId = hotelId, Name = Text(item, "hotel_name", "name", "title"), Rating = Decimal(item, "booking_home.quality_class", "class", "rating"), ReviewScore = Decimal(item, "review_score", "reviewScore"), Address = Text(item, "address", "address_trans"), City = city, Description = description, CheckIn = Text(item, "arrival_date"), CheckOut = Text(item, "departure_date"), Facilities = facilities, Photos = photos, LocationInformation = district, ContactInformation = Text(item, "url", "phone", "email"), PricePerNight = Decimal(item, "product_price_breakdown.gross_amount_per_night.value", "priceBreakdown.grossPrice.value", "price") };
    }
    public async Task<IReadOnlyList<string>> GetHotelPhotosAsync(long hotelId,CancellationToken cancellationToken=default)
    {
        var json=await GetJsonAsync(Url(BaseUrl,"getHotelPhotos",("hotel_id",hotelId.ToString())),Host,cancellationToken);
        var items=json?.SelectToken("data") as JArray??json?.SelectToken("data.photos") as JArray??json?.SelectToken("photos") as JArray;
        return items?.Select(x=>Text(x,"url","url_max1280","photoUri")).Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct().ToList()??[];
    }
    private static HotelSummaryDto MapHotel(JToken item)
    {
        var property = item.SelectToken("property") ?? item;
        return new HotelSummaryDto { HotelId = (long)Decimal(property, "id", "hotel_id", "hotelId"), Name = Text(property, "name", "hotel_name"), ImageUrl = Text(property, "photoUrls[0]", "main_photo_url", "image.url"), Rating = Decimal(property, "propertyClass", "class", "rating"), ReviewScore = Decimal(property, "reviewScore", "review_score"), Description = Text(property, "wishlistName", "description"), Location = Text(property, "countryCode", "city", "address"), DistanceFromCenter = Decimal(property, "distanceFromCenter", "distance_to_cc"), Price = Decimal(property, "priceBreakdown.grossPrice.value", "min_total_price", "price"), Currency = Text(property, "priceBreakdown.grossPrice.currency", "currency_code") is var c && c.Length > 0 ? c : "EUR", PropertyType = Text(property, "propertyType", "accommodation_type_name") is var t && t.Length > 0 ? t : "Hotel" };
    }
}
