using CurrencyApp.Models;
using System.Net;
using System.Net.Http.Json;

namespace CurrencyApp.Services;

public class RateService
{
    static readonly HttpClient client = new() { Timeout = TimeSpan.FromSeconds(15) };

    public async Task<Rates> Load(DateTime date, CancellationToken token)
    {
        while (date >= new DateTime(1992, 7, 1))
        {
            string url = $"https://www.cbr-xml-daily.ru/archive/{date:yyyy'/'MM'/'dd}/daily_json.js";
            using var response = await client.GetAsync(url, token);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                date = date.AddDays(-1);
                await Task.Delay(350, token);
                continue;
            }

            response.EnsureSuccessStatusCode();
            var data = await response.Content.ReadFromJsonAsync<Rates>(cancellationToken: token);
            if (data == null || data.Valute.Count == 0 || data.Date == default ||
                data.Valute.Values.Any(c => c.Nominal <= 0 || c.Value <= 0))
                throw new InvalidDataException();

            data.Valute["RUB"] = new Currency
            {
                CharCode = "RUB", Name = "Российский рубль", Value = 1, Nominal = 1
            };
            return data;
        }
        throw new InvalidDataException();
    }
}
