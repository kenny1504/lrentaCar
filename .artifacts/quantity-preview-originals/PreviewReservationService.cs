using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json;
using LRentACar.Core;

namespace VisualPreview;

// UI review adapter only: no SQL, no external message and no production persistence claim.
// Duration checks mirror the reservation contract only to exercise Razor success/error states.
internal sealed class PreviewReservationService(PreviewCatalog catalog) : IReservationService, IAdminReservationService
{
    private readonly object _sync = new();
    private readonly Dictionary<Guid, (string Fingerprint, ReservationReceipt Receipt, AdminReservationDetail Detail)> _receipts = [];

    public async Task<ReservationQuote> QuoteAsync(ReservationSelection selection, CancellationToken ct = default)
    {
        var vehicle = (await catalog.GetVehiclesAsync(ct: ct)).SingleOrDefault(item => item.Id == selection.VehicleId)
            ?? throw new CatalogValidationException("El vehículo ya no está publicado.");
        var content = await catalog.GetBusinessContentAsync(ct);
        var pickupPlace = ReservationPlaces.Find(selection.PickupPlaceCode)
            ?? throw new CatalogValidationException("Selecciona un lugar de retiro disponible.");
        var returnPlace = ReservationPlaces.Find(selection.ReturnPlaceCode)
            ?? throw new CatalogValidationException("Selecciona un lugar de devolución disponible.");
        var pickupLocation = pickupPlace.Kind == ReservationPlaceKind.Local
            ? content.Locations.OrderByDescending(item => item.IsPrimary).FirstOrDefault() : null;
        var returnLocation = returnPlace.Kind == ReservationPlaceKind.Local
            ? content.Locations.OrderByDescending(item => item.IsPrimary).FirstOrDefault() : null;
        if (selection.Currency is not ("USD" or "NIO") || selection.Currency == "USD" && !content.Settings.UsdEnabled || selection.Currency == "NIO" && !content.Settings.NioEnabled)
            throw new CatalogValidationException("Selecciona una moneda habilitada.");
        if (selection.Period is not ("day" or "hour") || selection.Period == "day" && !content.Settings.DailyRentalEnabled || selection.Period == "hour" && !content.Settings.HourlyRentalEnabled)
            throw new CatalogValidationException("Selecciona una modalidad habilitada.");
        var unitPrice = VehiclePricing.GetPrice(vehicle, selection.Currency, selection.Period);
        if (unitPrice is not > 0) throw new CatalogValidationException("El vehículo no tiene una tarifa para esta selección.");
        if (vehicle.DepositUsd is not > 0)
            throw new CatalogValidationException(RentalPolicyText.DepositRequired);
        var pickupAt = selection.PickupDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var returnAt = selection.ReturnDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Managua")));
        if (selection.PickupDate < today) throw new CatalogValidationException("La fecha de retiro debe ser hoy o una fecha futura, según la fecha de Nicaragua.");
        var rentalDays = selection.ReturnDate.DayNumber - selection.PickupDate.DayNumber;
        if (rentalDays <= 0) throw new CatalogValidationException("La devolución debe ser posterior al retiro.");
        var minimum = content.Settings.MinimumRentalDays;
        if (rentalDays < minimum)
            throw new CatalogValidationException($"Este vehículo requiere un mínimo de {minimum} días de renta.");
        var units = checked(selection.Period == "hour" ? rentalDays * 24 : rentalDays);
        return new ReservationQuote(vehicle.Id, vehicle.Name, vehicle.Slug, vehicle.Photos.OrderBy(photo => photo.SortOrder).FirstOrDefault()?.Path,
            pickupPlace.Code, pickupLocation?.Id, pickupLocation?.Name ?? pickupPlace.Name,
            pickupPlace.Kind == ReservationPlaceKind.Local ? pickupLocation?.Address ?? string.Empty : selection.PickupAddress?.Trim() ?? string.Empty,
            returnPlace.Code, returnLocation?.Id, returnLocation?.Name ?? returnPlace.Name,
            returnPlace.Kind == ReservationPlaceKind.Local ? returnLocation?.Address ?? string.Empty : selection.ReturnAddress?.Trim() ?? string.Empty,
            pickupAt, returnAt, "America/Managua", selection.Currency, selection.Period, units, minimum,
            unitPrice.Value, decimal.Round(unitPrice.Value * units, 2, MidpointRounding.AwayFromZero),
            vehicle.DepositUsd, content.Settings.InsuranceIncluded);
    }

    public async Task<ReservationReceipt> CreateAsync(ReservationSubmission submission, CancellationToken ct = default)
    {
        var customer = new ReservationCustomer
        {
            FirstName = submission.Customer.FirstName?.Trim() ?? string.Empty,
            LastName = submission.Customer.LastName?.Trim() ?? string.Empty,
            Email = submission.Customer.Email?.Trim() ?? string.Empty,
            MobilePhone = submission.Customer.MobilePhone?.Trim() ?? string.Empty,
            Address = submission.Customer.Address?.Trim() ?? string.Empty,
            City = submission.Customer.City?.Trim() ?? string.Empty,
            Notes = submission.Customer.Notes?.Trim() ?? string.Empty
        };
        var validation = new List<ValidationResult>();
        if (!Validator.TryValidateObject(customer, new ValidationContext(customer), validation, true))
            throw new CatalogValidationException(validation[0].ErrorMessage ?? "Completa los datos del cliente.");
        var singleLineFields = new[] { customer.FirstName, customer.LastName, customer.Email, customer.MobilePhone, customer.Address, customer.City };
        if (singleLineFields.Any(value => value.Any(char.IsControl)) || customer.Notes.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t')))
            throw new CatalogValidationException("Revisa los datos del cliente y retira los caracteres de control.");
        var fingerprint = JsonSerializer.Serialize(submission with { Customer = customer });
        lock (_sync)
        {
            if (_receipts.TryGetValue(submission.SubmissionId, out var previous))
                return previous.Fingerprint == fingerprint ? previous.Receipt : throw new CatalogValidationException("Esta solicitud de prueba ya fue utilizada.");
        }
        var quote = await QuoteAsync(submission.Selection, ct);
        if (quote.UnitPrice != submission.ExpectedUnitPrice || quote.Total != submission.ExpectedTotal)
            throw new CatalogValidationException("La tarifa cambió. Vuelve al resumen para revisar el importe.");
        if (quote.DepositUsd != submission.ExpectedDepositUsd || quote.InsuranceIncluded != submission.ExpectedInsuranceIncluded)
            throw new CatalogValidationException("Las condiciones de renta cambiaron. Vuelve al resumen para revisarlas antes de confirmar.");
        lock (_sync)
        {
            if (_receipts.TryGetValue(submission.SubmissionId, out var previous))
                return previous.Fingerprint == fingerprint ? previous.Receipt : throw new CatalogValidationException("Esta solicitud de prueba ya fue utilizada.");
            var id = (long)_receipts.Count + 1;
            var number = $"PREVIEW-{id:D4}";
            var receipt = new ReservationReceipt(number, quote, $"{customer.FirstName} {customer.LastName}".Trim(),
                ReceiptUrl(number, quote));
            var detail = new AdminReservationDetail(id, number, DateTime.UtcNow, "Registered", quote, customer, "50500000000");
            _receipts.Add(submission.SubmissionId, (fingerprint, receipt, detail));
            return receipt;
        }
    }

    public Task<ReservationListPage> GetReservationsAsync(ReservationListFilter? filter = null, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var search = filter?.Search?.Trim() ?? string.Empty;
        if (search.Length > ReservationListFilter.MaximumSearchLength)
            throw new CatalogValidationException("La búsqueda admite hasta 120 caracteres.");
        lock (_sync)
        {
            IEnumerable<AdminReservationDetail> rows = _receipts.Values.Select(item => item.Detail);
            if (!string.IsNullOrWhiteSpace(filter?.Status))
            {
                if (!ReservationStatuses.IsValid(filter.Status)) throw new CatalogValidationException(RentalManagementText.Get("StatusInvalid"));
                rows = rows.Where(row => row.Status == filter.Status);
            }
            if (search.Length > 0)
            {
                var digits = new string(search.Where(char.IsAsciiDigit).ToArray());
                rows = rows.Where(row => $"{row.ReservationNumber} {row.Id} {row.Quote.VehicleName} {row.Customer.FirstName} {row.Customer.LastName} {row.Customer.MobilePhone}"
                    .Contains(search, StringComparison.OrdinalIgnoreCase)
                    || digits.Length > 0 && new string(row.Customer.MobilePhone.Where(char.IsAsciiDigit).ToArray()).Contains(digits, StringComparison.Ordinal));
            }
            var ordered = rows.OrderByDescending(row => row.CreatedAtUtc).ThenByDescending(row => row.Id).ToArray();
            var pageSize = ReservationListFilter.ResultsPerPage;
            var totalPages = ordered.Length == 0 ? 1 : (ordered.Length - 1) / pageSize + 1;
            var page = Math.Clamp(filter?.Page ?? 1, 1, totalPages);
            IReadOnlyList<ReservationListItem> items = ordered.Skip((page - 1) * pageSize).Take(pageSize).Select(row =>
                new ReservationListItem(row.Id, row.ReservationNumber, row.CreatedAtUtc, row.Status, row.Quote.VehicleName,
                    DateOnly.FromDateTime(row.Quote.PickupAt), DateOnly.FromDateTime(row.Quote.ReturnAt), row.Quote.Currency,
                    row.Quote.Total, $"{row.Customer.FirstName} {row.Customer.LastName}".Trim(), row.Customer.MobilePhone, row.RentalId)).ToArray();
            return Task.FromResult(new ReservationListPage(items, ordered.Length, page, pageSize));
        }
    }

    public Task<AdminReservationDetail?> GetReservationAsync(long id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var row = _receipts.Values.Select(item => item.Detail).SingleOrDefault(item => item.Id == id);
            if (row is null) return Task.FromResult<AdminReservationDetail?>(null);
            var customer = JsonSerializer.Deserialize<ReservationCustomer>(JsonSerializer.Serialize(row.Customer))!;
            return Task.FromResult<AdminReservationDetail?>(row with { Customer = customer });
        }
    }

    public Task MarkReviewedAsync(long id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var key = _receipts.Where(pair => pair.Value.Detail.Id == id).Select(pair => (Guid?)pair.Key).SingleOrDefault();
            if (key is { } found)
            {
                var item = _receipts[found];
                if (item.Detail.Status == ReservationStatuses.Registered)
                    _receipts[found] = (item.Fingerprint, item.Receipt, item.Detail with
                    { Status = ReservationStatuses.Reviewed, ReviewedAtUtc = DateTime.UtcNow });
            }
        }
        return Task.CompletedTask;
    }

    public Task CancelReservationAsync(long id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (_sync)
        {
            var key = _receipts.Where(pair => pair.Value.Detail.Id == id).Select(pair => (Guid?)pair.Key).SingleOrDefault()
                ?? throw new CatalogValidationException(RentalManagementText.Get("ReservationNotFound"));
            var item = _receipts[key];
            if (item.Detail.Status == ReservationStatuses.Contracted)
                throw new CatalogValidationException(RentalManagementText.Get("ReservationNotConvertible"));
            _receipts[key] = (item.Fingerprint, item.Receipt, item.Detail with { Status = ReservationStatuses.Cancelled });
        }
        return Task.CompletedTask;
    }

    internal void MarkContracted(long id, Guid rentalId)
    {
        lock (_sync)
        {
            var key = _receipts.Where(pair => pair.Value.Detail.Id == id).Select(pair => (Guid?)pair.Key).SingleOrDefault()
                ?? throw new CatalogValidationException(RentalManagementText.Get("ReservationNotFound"));
            var item = _receipts[key];
            if (item.Detail.Status is not (ReservationStatuses.Registered or ReservationStatuses.Reviewed))
                throw new CatalogValidationException(RentalManagementText.Get("ReservationNotConvertible"));
            _receipts[key] = (item.Fingerprint, item.Receipt, item.Detail with
            { Status = ReservationStatuses.Contracted, RentalId = rentalId });
        }
    }

    public async Task SeedExamplesAsync(int count, CancellationToken ct = default)
    {
        if (count is < 1 or > 27) throw new ArgumentOutOfRangeException(nameof(count));
        var vehicle = await catalog.GetVehicleBySlugAsync("suzuki-swift", ct)
            ?? throw new InvalidOperationException("La vista previa necesita el Suzuki Swift del catálogo de referencia.");
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Managua")));
        for (var index = 0; index < count; index++)
        {
            var selection = new ReservationSelection
            {
                VehicleId = vehicle.Id,
                PickupPlaceCode = index == 0 ? ReservationPlaces.AirportCode : index % 2 == 0 ? ReservationPlaces.LocalCode : "managua",
                ReturnPlaceCode = index == 0 ? ReservationPlaces.LocalCode : index % 2 == 0 ? "rivas" : ReservationPlaces.LocalCode,
                PickupAddress = index == 0 ? "VISTA PREVIA: terminal simulada; sin dirección real." : string.Empty,
                PickupDate = today.AddDays(index + 1),
                ReturnDate = today.AddDays(index + 1 + Math.Max(2, vehicle.MinimumRentalDays ?? 2)),
                Currency = index % 3 == 2 ? "NIO" : "USD",
                Period = index % 3 == 2 ? "hour" : "day"
            };
            var quote = await QuoteAsync(selection, ct);
            var customer = index == 1
                ? new ReservationCustomer { MobilePhone = "+12025550123" }
                : new ReservationCustomer
                {
                    FirstName = "VISTA PREVIA", LastName = $"Solicitud simulada {index + 1}",
                    Email = "reserva@example.test", MobilePhone = "+12025550123",
                    Address = "Dirección simulada para revisión", City = "Ciudad de prueba",
                    Notes = "REGISTRO SIMULADO. Solo memoria del preview; no representa un cliente ni una reserva del negocio."
                };
            await CreateAsync(new ReservationSubmission(Guid.NewGuid(), selection, customer,
                quote.UnitPrice, quote.Total, quote.DepositUsd, quote.InsuranceIncluded), ct);
        }
    }

    public async Task SeedPaymentExamplesAsync(CancellationToken ct = default)
    {
        // Explicit screenshot fixture only. These prices never leave the disconnected preview.
        var vehicle = await catalog.GetVehicleBySlugAsync("suzuki-swift", ct)
            ?? throw new InvalidOperationException("La vista previa necesita el Suzuki Swift del catálogo de referencia.");
        vehicle.DailyUsd = 50m;
        vehicle.DepositUsd = 40m;
        await catalog.SaveVehicleAsync(vehicle, ct);
        var tomorrow = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
            TimeZoneInfo.FindSystemTimeZoneById("America/Managua"))).AddDays(1);
        ReservationQuote? usdQuote = null;
        for (var index = 0; index < 2; index++)
        {
            var selection = new ReservationSelection
            {
                VehicleId = vehicle.Id, PickupPlaceCode = ReservationPlaces.LocalCode, ReturnPlaceCode = "rivas",
                PickupDate = tomorrow, ReturnDate = tomorrow.AddDays(index == 0 ? 3 : 2),
                Currency = index == 0 ? "USD" : "NIO", Period = index == 0 ? "day" : "hour"
            };
            var quote = await QuoteAsync(selection, ct);
            if (index == 0) usdQuote = quote;
            var customer = new ReservationCustomer
            {
                FirstName = "Ejemplo simulado", LastName = index == 0 ? "Pago USD" : "Pago NIO y USD",
                MobilePhone = "+12025550123", Notes = "SIMULADO: revisión de total a pagar, exclusivamente en memoria."
            };
            await CreateAsync(new ReservationSubmission(Guid.NewGuid(), selection, customer,
                quote.UnitPrice, quote.Total, quote.DepositUsd, quote.InsuranceIncluded), ct);
        }
        var historicalQuote = usdQuote! with { DepositUsd = null, InsuranceIncluded = null, MinimumRentalDays = null };
        var historicalCustomer = new ReservationCustomer
        {
            FirstName = "Ejemplo simulado", LastName = "Histórico sin depósito registrado",
            MobilePhone = "+12025550123", Notes = "SIMULADO: snapshot histórico con depósito y seguro desconocidos. No se aplican las condiciones actuales."
        };
        lock (_sync)
        {
            const long id = 3;
            const string number = "PREVIEW-0003";
            var receipt = new ReservationReceipt(number, historicalQuote,
                $"{historicalCustomer.FirstName} {historicalCustomer.LastName}", ReceiptUrl(number, historicalQuote));
            var detail = new AdminReservationDetail(id, number, DateTime.UtcNow.AddDays(-10), "Registered",
                historicalQuote, historicalCustomer, "50500000000");
            _receipts.Add(Guid.NewGuid(), ("synthetic-historical-read-only", receipt, detail));
        }
    }

    private static string ReceiptUrl(string number, ReservationQuote quote)
    {
        var totals = quote.PaymentTotals;
        var deposit = quote.DepositUsd?.ToString("0.00", CultureInfo.InvariantCulture) ?? "unknown";
        var totalUsd = totals.TotalUsd?.ToString("0.00", CultureInfo.InvariantCulture) ?? (totals.UsesSeparateCurrencies ? "separate-currencies" : "unknown");
        return $"/__visual-preview?reservation={number}&saved=memory-only&currency={Uri.EscapeDataString(quote.Currency)}&rentalSubtotal={quote.Total.ToString("0.00", CultureInfo.InvariantCulture)}&depositUsd={deposit}&totalUsd={totalUsd}";
    }

    public object Snapshot()
    {
        lock (_sync)
            return new { SimulationOnly = true, Storage = "process-memory", Saved = _receipts.Count,
                Numbers = _receipts.Values.Select(item => item.Receipt.ReservationNumber).ToArray(), ExternalMessages = 0,
                States = _receipts.Values.Select(item => new { item.Detail.Id, item.Detail.Status, item.Detail.ReviewedAtUtc, item.Detail.RentalId }).ToArray(),
                Payments = _receipts.Values.Select(item => new { Number = item.Receipt.ReservationNumber,
                    item.Receipt.Quote.PaymentTotals, LocalHandoff = item.Receipt.WhatsAppUrl }).ToArray() };
    }
}
