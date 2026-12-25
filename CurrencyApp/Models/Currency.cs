using System.Text.Json.Serialization;

namespace CurrencyApp.Models;

public class Currency
{
    public string CharCode { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Value { get; set; }
    public int Nominal { get; set; }

    [JsonIgnore]
    public decimal Rate => Value / Nominal;
    [JsonIgnore]
    public string Title => $"{Name} ({CharCode})";
}

public class Rates
{
    public DateTimeOffset Date { get; set; }
    public Dictionary<string, Currency> Valute { get; set; } = new();
}
