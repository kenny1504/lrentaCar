using LRentACar.Core;
using LRentACar.Web.Presentation;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Globalization;

namespace LRentACar.Web.Components.Pages.Admin;

public partial class RateCalculatorDialog
{
    private static readonly DayOfWeek[] Weekdays = [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday];
    private static readonly DateOnly LastMonth = new(9998, 12, 1);
    private readonly string _id = $"rate-{Guid.NewGuid():N}";
    private ElementReference _dialog;
    private IJSObjectReference? _module, _controller;
    private DotNetObjectReference<RateCalculatorDialog>? _reference;
    private CancellationTokenSource? _loadRequest, _quoteRequest;
    private IReadOnlyList<Vehicle> _vehicles = [];
    private BusinessSettings _settings = new();
    private RateCalculatorQuote? _quote;
    private Guid _vehicleId;
    private string _currency = "USD", _period = "day";
    private DateOnly? _pickup, _return;
    private DateOnly _month = new(BusinessCalendar.Today.Year, BusinessCalendar.Today.Month, 1);
    private bool _open, _loading, _calculating, _choosingReturn, _disposed, _dateError;
    private string? _loadError, _quoteError;
    private string Id(string part) => $"{_id}-{part}";
    private static DateOnly FirstMonth => new(BusinessCalendar.Today.Year, BusinessCalendar.Today.Month, 1);
    private int LeadingDays => ((int)_month.DayOfWeek + 6) % 7;
    private int WeekCount => (LeadingDays + DateTime.DaysInMonth(_month.Year, _month.Month) + 6) / 7;
    private IReadOnlyList<SearchableSelectOption> VehicleOptions => _vehicles.OrderBy(v => v.Name).Select(v => new SearchableSelectOption(v.Id.ToString(), v.Name)).ToArray();
    private IReadOnlyList<SearchableSelectOption> CurrencyOptions => new[] { "USD", "NIO" }.Where(c => c == "USD" ? _settings.UsdEnabled : _settings.NioEnabled).Select(c => new SearchableSelectOption(c, c)).ToArray();
    private IReadOnlyList<SearchableSelectOption> PeriodOptions => new[] { "day", "hour" }.Where(p => p == "day" ? _settings.DailyRentalEnabled : _settings.HourlyRentalEnabled).Select(p => new SearchableSelectOption(p, RateCalculatorText.Get(p == "day" ? "Daily" : "Hourly"))).ToArray();

    public async Task OpenAsync()
    {
        if (_disposed || _open) return;
        _open = true;
        await LoadAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", "./js/vehicle-availability-dialog.js");
            if (_disposed) { await _module.DisposeAsync(); return; }
            _reference = DotNetObjectReference.Create(this);
            _controller = await _module.InvokeAsync<IJSObjectReference>("create", _dialog, _reference);
            if (_disposed) { await _controller.InvokeVoidAsync("dispose"); await _controller.DisposeAsync(); return; }
        }
        if (_controller is not null) await _controller.InvokeVoidAsync("sync", _open);
    }

    private async Task LoadAsync()
    {
        _loadRequest?.Cancel();
        _loadRequest?.Dispose();
        var request = _loadRequest = new CancellationTokenSource();
        var token = request.Token;
        ClearQuote();
        _loading = true;
        _loadError = null;
        StateHasChanged();
        try
        {
            var vehicles = await AdminCatalog.GetVehiclesAsync(token);
            token.ThrowIfCancellationRequested();
            var content = await Catalog.GetBusinessContentAsync(token);
            if (request.IsCancellationRequested || _disposed) return;
            _vehicles = vehicles;
            _settings = content.Settings;
            _vehicleId = Guid.Empty;
            _currency = CatalogDisplay.Currency(_settings, "USD");
            _period = CatalogDisplay.RentalPeriod(_settings, "day");
            _pickup = BusinessCalendar.Today;
            _return = _pickup.Value.AddDays(_settings.MinimumRentalDays);
            _month = FirstMonth;
            _choosingReturn = false;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (CatalogValidationException exception) when (!request.IsCancellationRequested) { _loadError = exception.Message; }
        catch (Exception exception) when (!request.IsCancellationRequested)
        {
            Logger.LogError(exception, "Unable to load rental rate calculator options.");
            _loadError = RateCalculatorText.Get("LoadError");
        }
        finally
        {
            if (ReferenceEquals(request, _loadRequest) && !_disposed) { _loading = false; StateHasChanged(); }
        }
    }

    private async Task ChangeVehicleAsync(string value)
    {
        _vehicleId = Guid.TryParse(value, out var id) ? id : Guid.Empty;
        await CalculateAsync();
    }

    private async Task ChangeCurrencyAsync(string value)
    {
        if (!CurrencyOptions.Any(option => option.Value == value)) return;
        _currency = value;
        await CalculateAsync();
    }

    private async Task ChangePeriodAsync(string value)
    {
        if (!PeriodOptions.Any(option => option.Value == value)) return;
        _period = value;
        await CalculateAsync();
    }

    private async Task ChangePickupAsync(ChangeEventArgs args)
    {
        _pickup = ParseDate(args.Value);
        _choosingReturn = _pickup.HasValue && !_return.HasValue;
        ShowDate(_pickup);
        await CalculateAsync();
    }

    private async Task ChangeReturnAsync(ChangeEventArgs args)
    {
        _return = ParseDate(args.Value);
        _choosingReturn = false;
        ShowDate(_return);
        await CalculateAsync();
    }

    private async Task SelectDateAsync(DateOnly date)
    {
        if (date < BusinessCalendar.Today) return;
        if (_choosingReturn && _pickup is { } pickup && date > pickup)
        { _return = date; _choosingReturn = false; }
        else
        { _pickup = date; _return = null; _choosingReturn = true; }
        await CalculateAsync();
    }

    private async Task CalculateAsync()
    {
        ClearQuote();
        if (!_open || _disposed) return;
        if (_pickup is not { } pickup || _return is not { } returning) return;
        if (pickup < BusinessCalendar.Today || returning <= pickup || returning.DayNumber - pickup.DayNumber < _settings.MinimumRentalDays)
        {
            _dateError = true;
            _quoteError = pickup < BusinessCalendar.Today ? RateCalculatorText.Get("PastPickup")
                : returning <= pickup ? RateCalculatorText.Get("InvalidDates")
                : RateCalculatorText.Get("MinimumError", _settings.MinimumRentalDays);
            return;
        }
        if (_vehicleId == Guid.Empty) return;
        var request = _quoteRequest = new CancellationTokenSource();
        _calculating = true;
        StateHasChanged();
        try
        {
            var quote = await Calculator.CalculateAsync(new RateCalculatorSelection(_vehicleId, pickup, returning, _currency, _period), request.Token);
            if (!request.IsCancellationRequested && !_disposed) _quote = quote;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (CatalogValidationException exception) when (!request.IsCancellationRequested) { _quoteError = exception.Message; }
        catch (Exception exception) when (!request.IsCancellationRequested)
        {
            Logger.LogError(exception, "Unable to calculate rental rate.");
            _quoteError = RateCalculatorText.Get("CalculationError");
        }
        finally
        {
            if (ReferenceEquals(request, _quoteRequest) && !_disposed) { _calculating = false; StateHasChanged(); }
        }
    }

    private void ClearQuote()
    {
        _quoteRequest?.Cancel();
        _quoteRequest?.Dispose();
        _quoteRequest = null;
        _quote = null;
        _quoteError = null;
        _calculating = _dateError = false;
    }

    private void MoveMonth(int offset)
    {
        var month = _month.AddMonths(offset);
        if (month >= FirstMonth && month <= LastMonth) _month = month;
    }

    private void ChangeMonth(ChangeEventArgs args)
    {
        if (DateOnly.TryParseExact($"{args.Value}-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var month) && month >= FirstMonth && month <= LastMonth) _month = month;
    }

    private void ShowDate(DateOnly? date)
    {
        if (date is { } value && value >= FirstMonth) _month = new DateOnly(value.Year, value.Month, 1);
    }

    private static DateOnly? ParseDate(object? value) => DateOnly.TryParseExact(value?.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) && date.Year <= 9998 ? date : null;
    private static string? DateValue(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    private bool InRange(DateOnly date) => _pickup is { } pickup && _return is { } returning && date >= pickup && date <= returning;
    private string DayLabel(DateOnly date) => date.ToString("D", CultureInfo.CurrentCulture) + (date == _pickup ? $", {RateCalculatorText.Get("Pickup")}" : date == _return ? $", {RateCalculatorText.Get("Return")}" : InRange(date) ? $", {RateCalculatorText.Get("SelectedRange")}" : string.Empty);

    [JSInvokable] public Task RequestClose() => InvokeAsync(CloseAsync);
    private Task CloseAsync()
    {
        _open = false;
        _loadRequest?.Cancel();
        ClearQuote();
        StateHasChanged();
        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        _disposed = true;
        _loadRequest?.Cancel();
        _loadRequest?.Dispose();
        ClearQuote();
        try
        {
            if (_controller is not null) { await _controller.InvokeVoidAsync("dispose"); await _controller.DisposeAsync(); }
            if (_module is not null) await _module.DisposeAsync();
        }
        catch (JSDisconnectedException) { }
        _reference?.Dispose();
    }
}
