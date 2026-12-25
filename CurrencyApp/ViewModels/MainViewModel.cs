using CurrencyApp.Models;
using CurrencyApp.Services;
using System.Globalization;
using System.Text.Json;

namespace CurrencyApp.ViewModels;

public class MainViewModel : BindableObject
{
    readonly RateService service = new();
    CancellationTokenSource? request;
    string rateDate = "";
    public bool Ready { get; private set; }
    bool updating;
    bool fromLeft;
    DateTime selectedDate;
    Currency? first, second;
    string left, right;
    public DateTime Today => DateTime.Today;
    public List<Currency> Currencies { get; private set; } = new();
    public string Status { get; private set; } = "";
    public Command Refresh { get; }

    public MainViewModel()
    {
        selectedDate = Preferences.Get("date", Today).Date;
        left = Preferences.Get("left", "1");
        right = Preferences.Get("right", "");
        fromLeft = Preferences.Get("fromLeft", true);
        Refresh = new Command(async () => await Load());

        string saved = Preferences.Get("rates", "");
        if (saved.Length > 0 && Preferences.Get("savedDay", "") == DayKey)
        {
            try
            {
                var cached = JsonSerializer.Deserialize<Rates>(saved);
                if (cached != null) Apply(cached);
            }
            catch (JsonException) { Preferences.Remove("rates"); }
        }
        _ = Load();
    }

    public DateTime SelectedDate
    {
        get => selectedDate;
        set
        {
            if (selectedDate == value.Date) return;
            selectedDate = value.Date;
            Preferences.Set("date", selectedDate);
            Ready = false;
            OnPropertyChanged(nameof(Ready));
            OnPropertyChanged();
            _ = Load();
        }
    }

    public Currency? First
    {
        get => first;
        set
        {
            if (updating || value == null || first == value) return;
            first = value;
            OnPropertyChanged();
            Calculate();
        }
    }

    public Currency? Second
    {
        get => second;
        set
        {
            if (updating || value == null || second == value) return;
            second = value;
            OnPropertyChanged();
            Calculate();
        }
    }

    public string Left
    {
        get => left;
        set
        {
            if (updating || left == value) return;
            left = value ?? "";
            fromLeft = true;
            Calculate();
        }
    }

    public string Right
    {
        get => right;
        set
        {
            if (updating || right == value) return;
            right = value ?? "";
            fromLeft = false;
            Calculate();
        }
    }

    public string Quote { get; private set; } = "";

    // Сначала переводим сумму в рубли, затем в нужную валюту.
    string ConvertAmount(string text, Currency source, Currency target)
    {
        text = text.Trim().Replace(',', '.');
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
                              CultureInfo.InvariantCulture, out decimal amount))
            return "";

        try
        {
            decimal result = amount * source.Rate / target.Rate;
            return result.ToString("0.########");
        }
        catch (OverflowException) { return ""; }
    }

    void Calculate()
    {
        if (first == null || second == null) return;

        updating = true;
        if (fromLeft)
        {
            right = ConvertAmount(left, first, second);
            OnPropertyChanged(nameof(Right));
        }
        else
        {
            left = ConvertAmount(right, second, first);
            OnPropertyChanged(nameof(Left));
        }

        Quote = $"1 {first.CharCode} = {first.Rate / second.Rate:0.########} {second.CharCode}";
        OnPropertyChanged(nameof(Quote));
        updating = false;

        Preferences.Set("first", first.CharCode);
        Preferences.Set("second", second.CharCode);
        Preferences.Set("left", left);
        Preferences.Set("right", right);
        Preferences.Set("fromLeft", fromLeft);
    }

    void Apply(Rates data)
    {
        updating = true;

        Currencies = data.Valute.Values.OrderBy(c => c.CharCode).ToList();
        first = data.Valute.GetValueOrDefault(Preferences.Get("first", "RUB")) ?? data.Valute["RUB"];
        second = data.Valute.GetValueOrDefault(Preferences.Get("second", "USD")) ?? Currencies[0];
        OnPropertyChanged(nameof(Currencies));
        OnPropertyChanged(nameof(First));
        OnPropertyChanged(nameof(Second));
        Calculate();
        Ready = true;
        OnPropertyChanged(nameof(Ready));
        rateDate = data.Date.ToString("dd.MM.yyyy");
        ShowStatus($"Курс за {rateDate}");
    }

    string DayKey => RateService.Weekday(selectedDate).ToString("yyyyMMdd");

    void ShowStatus(string message)
    {
        Status = message;
        OnPropertyChanged(nameof(Status));
    }

    async Task Load()
    {
        request?.Cancel();
        var current = new CancellationTokenSource();
        request = current;
        if (!Ready) ShowStatus("Загрузка…");

        try
        {
            var data = await service.Load(selectedDate, current.Token);
            if (current.IsCancellationRequested) return;

            Apply(data);
            Preferences.Set("rates", JsonSerializer.Serialize(data));
            Preferences.Set("savedDay", DayKey);
        }
        catch (Exception)
        {
            if (current.IsCancellationRequested) return;
            if (Ready)
                ShowStatus("Сохранённый курс за " + rateDate);
            else
                ShowStatus("Не удалось загрузить курс. Проверь интернет и повтори запрос.");
        }
        finally
        {
            if (request == current) request = null;
            current.Dispose();
        }
    }
}
