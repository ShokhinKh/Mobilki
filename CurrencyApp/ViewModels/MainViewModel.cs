using CurrencyApp.Models;
using CurrencyApp.Services;
using System.Globalization;
using System.Text.Json;

namespace CurrencyApp.ViewModels;

public class MainViewModel : BindableObject
{
    readonly RateService service = new();
    CancellationTokenSource? request;
    Rates? rates;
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
        if (saved.Length > 0)
        {
            try { Apply(JsonSerializer.Deserialize<Rates>(saved)!); }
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

    public string Quote => first == null || second == null ? "" :
        $"1 {first.CharCode} = {first.Rate / second.Rate:0.########} {second.CharCode}";

    void Calculate()
    {
        updating = true;
        string input = fromLeft ? left : right;
        string result = "";
        if (first != null && second != null)
        {
            decimal rate = fromLeft ? first.Rate / second.Rate : second.Rate / first.Rate;
            if (decimal.TryParse(input.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal amount))
            {
                try { result = (amount * rate).ToString("0.########"); }
                catch (OverflowException) { result = ""; }
            }
            Preferences.Set("first", first.CharCode);
            Preferences.Set("second", second.CharCode);
        }
        if (fromLeft) right = result;
        else left = result;
        OnPropertyChanged(fromLeft ? nameof(Right) : nameof(Left));
        OnPropertyChanged(nameof(Quote));
        updating = false;
        Preferences.Set("left", left);
        Preferences.Set("right", right);
        Preferences.Set("fromLeft", fromLeft);
    }

    void Apply(Rates data)
    {
        updating = true;
        rates = data;
        Currencies = data.Valute.Values.OrderBy(c => c.CharCode).ToList();
        first = data.Valute.GetValueOrDefault(Preferences.Get("first", "RUB")) ?? data.Valute["RUB"];
        second = data.Valute.GetValueOrDefault(Preferences.Get("second", "USD")) ?? Currencies[0];
        OnPropertyChanged(nameof(Currencies));
        OnPropertyChanged(nameof(First));
        OnPropertyChanged(nameof(Second));
        Calculate();
    }

    async Task Load()
    {
        request?.Cancel();
        var current = new CancellationTokenSource();
        request = current;
        Status = rates == null ? "Загрузка…" : $"Загрузка… Пока показан курс за {rates.Date:dd.MM.yyyy}";
        OnPropertyChanged(nameof(Status));
        try
        {
            var data = await service.Load(selectedDate, current.Token);
            if (current.IsCancellationRequested) return;
            Apply(data);
            Preferences.Set("rates", JsonSerializer.Serialize(data));
            Status = $"Курс за {data.Date:dd.MM.yyyy}";
        }
        catch (Exception)
        {
            if (current.IsCancellationRequested) return;
            Status = rates == null ? "Не удалось получить курсы. Повторите загрузку." :
                $"Не удалось обновить. Сохранённый курс за {rates.Date:dd.MM.yyyy}";
        }
        finally
        {
            if (request == current) request = null;
            current.Dispose();
        }
        OnPropertyChanged(nameof(Status));
    }
}
