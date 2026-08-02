namespace Project6RapidApiNight.Dtos.NewsDtos;

public sealed class NewsDto
{
    public string Headline { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public DateTime? PublishedAt { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
