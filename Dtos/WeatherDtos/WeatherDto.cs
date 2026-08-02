using Newtonsoft.Json;

namespace Project6RapidApiNight.Dtos.WeatherDtos;

public sealed class WeatherDto
{
    public string City { get; set; } = string.Empty;
    public decimal Temperature { get; set; }
    public string Description { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    public int Humidity { get; set; }
    public decimal WindSpeed { get; set; }
}

internal sealed class WeatherApiResponse
{
    [JsonProperty("location")] public WeatherLocation? Location { get; set; }
    [JsonProperty("current")] public WeatherCurrent? Current { get; set; }
}
internal sealed class WeatherLocation { [JsonProperty("name")] public string Name { get; set; } = string.Empty; }
internal sealed class WeatherCurrent
{
    [JsonProperty("temp_c")] public decimal TempC { get; set; }
    [JsonProperty("humidity")] public int Humidity { get; set; }
    [JsonProperty("wind_kph")] public decimal WindKph { get; set; }
    [JsonProperty("condition")] public WeatherCondition? Condition { get; set; }
}
internal sealed class WeatherCondition
{
    [JsonProperty("text")] public string Text { get; set; } = string.Empty;
    [JsonProperty("icon")] public string Icon { get; set; } = string.Empty;
}
