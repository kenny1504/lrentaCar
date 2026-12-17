using System.Globalization;
using LRentACar.Core;
using LRentACar.Web.Presentation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.JSInterop;

namespace LRentACar.Web.Components.Pages;

public partial class Reservation : IAsyncDisposable
{
    [Parameter] public string Slug { get; set; } = "";
    [SupplyParameterFromQuery(Name = "currency")] public string? Currency { get; set; }
    [SupplyParameterFromQuery(Name = "period")] public string? Period { get; set; }
    [SupplyParameterFromQuery(Name = "returnUrl")] public string? ReturnUrl { get; set; }
    [Inject] private ICatalogService Catalog { get; set; } = default!;
    [Inject] private IReservationService Reservations { get; set; } = default!;
    [Inject] private IVehicleAvailabilityService Availability { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    [Inject] private IJSRuntime JS { get; set; } = default!;
    [Inject] private ILogger<Reservation> Logger { get; set; } = default!;

    private BusinessContent _business = new(new BusinessSettings(), [], []);
    private Vehicle? _vehicle;
    private ReservationSelection _selection = new();
    private readonly ReservationCustomer _customer = new();
    private ReservationQuote? _quote;
    private ReservationReceipt? _receipt;
    private VehicleAvailability? _availability;
    private string? _availabilityError;
    private bool _checkingAvailability;
    private long _availabilityRevision;
    private EditContext _customerContext = default!;
    private readonly Guid _submissionId = Guid.NewGuid();
    private int _step = 1;
    private bool _loading = true, _busy, _focusHeading, _focusError, _focusInvalid;
    private string? _error;
    private ElementReference _heading, _errorElement;
    private IJSObjectReference? _accessibility;
    private DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Managua")));
    private string DateMinimum => Today.ToString("yyyy-MM-dd");
    private bool HasConfiguration => CatalogDisplay.WhatsApp(_business.Settings) is not null;
    private bool HasRate => _vehicle is not null && VehiclePricing.GetPrice(_vehicle, _selection.Currency, _selection.Period) is > 0;
    private bool HasAvailableUnits => !_checkingAvailability && _availability is { IsAvailable: true };
    private string AvailabilityText => PublicText.Get(_availability is { AvailableUnits: 1 }
        ? "VehicleOneUnitAvailable" : "VehicleUnitsAvailable", _availability?.AvailableUnits ?? 0);
    private string StepTitle => PublicText.Get(_receipt is not null ? "Reserva registrada" : _step switch { 1 => "Reserva tu vehículo", 2 => "Revisa tu reserva", _ => "Completa tus datos" });
    private string MissingConfigurationText => PublicText.Get("La rentadora debe configurar su número de WhatsApp.");
    private string VehicleUrl => QueryHelpers.AddQueryString($"/vehiculos/{Uri.EscapeDataString(_vehicle?.Slug ?? Slug)}",
        new Dictionary<string, string?>
        {
            ["currency"] = _selection.Currency,
            ["period"] = _selection.Period,
            ["lang"] = PublicText.Language,
            ["returnUrl"] = CatalogNavigation.ReturnUrl(ReturnUrl)
        });

    protected override async Task OnInitializedAsync()
    {
        _customerContext = new EditContext(_customer);
        try
        {
            _vehicle = await Catalog.GetVehicleBySlugAsync(Slug);
            if (_vehicle is null) { Navigation.NotFound(); return; }
            _business = await Catalog.GetBusinessContentAsync();
            var pickup = Today.AddDays(1);
            _selection = new ReservationSelection
            {
                VehicleId = _vehicle.Id,
                PickupPlaceCode = ReservationPlaces.LocalCode,
                ReturnPlaceCode = ReservationPlaces.LocalCode,
                PickupDate = pickup,
                ReturnDate = pickup.AddDays(_business.Settings.MinimumRentalDays),
                Currency = CatalogDisplay.Currency(_business.Settings, Currency),
                Period = CatalogDisplay.RentalPeriod(_business.Settings, Period)
            };
            await CheckAvailabilityAsync();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "No se pudo cargar el formulario de reserva.");
            _error = "No pudimos cargar la reserva. Recarga la página para intentarlo de nuevo.";
        }
        finally { _loading = false; }
    }

    private async Task DatesChangedAsync()
    {
        _quote = null;
        _error = null;
        await CheckAvailabilityAsync();
    }

    private async Task CheckAvailabilityAsync()
    {
        var revision = ++_availabilityRevision;
        _availability = null;
        _availabilityError = null;
        _checkingAvailability = false;
        if (_vehicle is null || _selection.PickupDate < Today || _selection.ReturnDate <= _selection.PickupDate) return;
        _checkingAvailability = true;
        try
        {
            var result = await Availability.GetAvailabilityAsync(_vehicle.Id, _selection.PickupDate, _selection.ReturnDate);
            if (revision == _availabilityRevision) _availability = result;
        }
        catch (CatalogValidationException ex)
        {
            if (revision == _availabilityRevision) _availabilityError = ex.Message;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "No se pudo consultar la disponibilidad del vehículo.");
            if (revision == _availabilityRevision) _availabilityError = PublicText.Get("VehicleAvailabilityCheckFailed");
        }
        finally
        {
            if (revision == _availabilityRevision) _checkingAvailability = false;
        }
    }

    private async Task ShowSummaryAsync()
    {
        if (_busy) return;
        if (!HasAvailableUnits) { GoToStep(1); return; }
        _busy = true;
        _error = null;
        try
        {
            _quote = await Reservations.QuoteAsync(_selection);
            GoToStep(2);
        }
        catch (CatalogValidationException ex) { await CheckAvailabilityAsync(); ShowError(ex.Message); }
        catch (Exception ex)
        {
            Logger.LogError(ex, "No se pudo calcular la reserva.");
            ShowError("No pudimos calcular la reserva. Tus datos se conservan; intenta de nuevo.");
        }
        finally { _busy = false; }
    }

    private void GoToStep(int step)
    {
        if (_busy && step != 2) return;
        _step = step;
        _error = null;
        _focusHeading = true;
    }

    private async Task SaveAsync()
    {
        if (_busy || _receipt is not null || _quote is null) return;
        _busy = true;
        _error = null;
        try
        {
            _receipt = await Reservations.CreateAsync(new ReservationSubmission(
                _submissionId, _selection, _customer, _quote.UnitPrice, _quote.Total, _quote.DepositUsd, _quote.InsuranceIncluded));
            _focusHeading = true;
        }
        catch (CatalogValidationException ex)
        {
            await CheckAvailabilityAsync();
            if (_availability is { IsAvailable: false }) _step = 1;
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "No se pudo completar el guardado de reserva.");
            ShowError("No pudimos confirmar el guardado. Intenta de nuevo desde esta pantalla; no se duplicará tu solicitud.");
        }
        finally { _busy = false; }
    }

    private bool _openedWhatsApp;
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        try
        {
            if (_focusHeading) { _focusHeading = false; await _heading.FocusAsync(); }
            if (_focusError) { _focusError = false; await _errorElement.FocusAsync(); }
            if (_focusInvalid)
            {
                _focusInvalid = false;
                _accessibility ??= await JS.InvokeAsync<IJSObjectReference>("import", "./js/ui-accessibility.js");
                await _accessibility.InvokeVoidAsync("focusFirstInvalid", "reservation-customer");
            }
            if (_receipt is not null && !_openedWhatsApp)
            {
                _openedWhatsApp = true;
                // Same-tab navigation avoids a popup being blocked after the asynchronous database save.
                Navigation.NavigateTo(_receipt.WhatsAppUrl, forceLoad: true);
            }
        }
        catch (JSDisconnectedException) { }
    }

    private void ShowError(string message) { _error = message; _focusError = true; }
    private void InvalidCustomer(EditContext _) { _focusInvalid = true; }
    private static string DateText(DateTime value) => value.ToString("d", CultureInfo.CurrentCulture);
    private static string UnitsText(ReservationQuote quote) => PublicText.Get(quote.Period == "hour"
        ? quote.RentalUnits == 1 ? "{0} hora" : "{0} horas"
        : quote.RentalUnits == 1 ? "{0} día" : "{0} días", quote.RentalUnits);

    private static string ReservationErrorText(string message) => PublicText.Get(message);

    public async ValueTask DisposeAsync()
    {
        if (_accessibility is null) return;
        try { await _accessibility.DisposeAsync(); }
        catch (JSDisconnectedException) { }
    }
}
