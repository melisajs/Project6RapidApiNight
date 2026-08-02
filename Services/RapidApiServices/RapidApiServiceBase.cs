using System.Net;
using Newtonsoft.Json.Linq;

namespace Project6RapidApiNight.Services.RapidApiServices;

public abstract class RapidApiServiceBase
{
    private readonly IHttpClientFactory _factory;
    protected readonly IConfiguration Configuration;
    protected readonly ILogger Logger;
    protected RapidApiServiceBase(IHttpClientFactory factory, IConfiguration configuration, ILogger logger)
    { _factory = factory; Configuration = configuration; Logger = logger; }

    protected async Task<JToken?> GetJsonAsync(string url, string host, CancellationToken cancellationToken)
    {
        var key = Configuration["RapidApi:ApiKey"];
        if (string.IsNullOrWhiteSpace(key) || key == "YOUR_RAPIDAPI_KEY")
        { Logger.LogWarning("RapidAPI is not configured for host {Host}.", host); return null; }
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("x-rapidapi-key", key);
            request.Headers.TryAddWithoutValidation("x-rapidapi-host", host);
            using var response = await _factory.CreateClient().SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                Logger.LogWarning("RapidAPI {Host} returned {StatusCode}.", host, (int)response.StatusCode);
                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or HttpStatusCode.NotFound || (int)response.StatusCode == 429) return null;
                return null;
            }
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return string.IsNullOrWhiteSpace(body) ? null : JToken.Parse(body);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or Newtonsoft.Json.JsonException)
        { Logger.LogError(exception, "RapidAPI request to {Host} failed.", host); return null; }
    }

    protected static string Url(string baseUrl, string path, params (string Key, string Value)[] query)
    {
        var values = string.Join("&", query.Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value)}"));
        return $"{baseUrl.TrimEnd('/')}/{path.TrimStart('/')}?{values}";
    }
    protected static string Text(JToken? token, params string[] paths)
    { foreach (var path in paths) { var value = token?.SelectToken(path)?.ToString(); if (!string.IsNullOrWhiteSpace(value)) return value; } return string.Empty; }
    protected static decimal Decimal(JToken? token, params string[] paths)
    {
        foreach (var path in paths)
        {
            var selected=token?.SelectToken(path);
            if(selected is JValue { Type: JTokenType.Integer or JTokenType.Float } number)
                return Convert.ToDecimal(number.Value, System.Globalization.CultureInfo.InvariantCulture);
            if(decimal.TryParse(selected?.ToString(),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var value))
                return value;
        }
        return 0;
    }
}
