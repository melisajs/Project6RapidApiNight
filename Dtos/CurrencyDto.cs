namespace Project6RapidApiNight.Dtos
{
    public class CurrencyDto
    {
        public bool success { get; set; }
        public CurrencyQueryDto query { get; set; }
        public CurrencyInfoDto info { get; set; }
        public string date { get; set; }
        public decimal result { get; set; }
    }

    public class CurrencyQueryDto
    {
        public string from { get; set; }
        public string to { get; set; }
        public decimal amount { get; set; }
    }

    public class CurrencyInfoDto
    {
        public decimal rate { get; set; }
        public long timestamp { get; set; }
    }
}