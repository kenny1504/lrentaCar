using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LRentACar.Core;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class ReservationService(
    IDbContextFactory<RentalsDbContext> contextFactory, ReservationEmailNotifier? emailNotifier = null) : IReservationService
{
    private const string BusinessTimeZone = "America/Managua";
    private static readonly TimeZoneInfo Managua = TimeZoneInfo.FindSystemTimeZoneById(BusinessTimeZone);

    public async Task<ReservationQuote> QuoteAsync(ReservationSelection selection, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(selection);
        var normalizedSelection = NormalizeSelection(selection);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var (quote, _) = await BuildQuoteAsync(db, normalizedSelection, ct);
        await VehicleAvailabilityQueries.EnsureAvailableAsync(db, quote.VehicleId, quote.PickupAt, quote.ReturnAt, ct);
        return quote;
    }

    public async Task<ReservationReceipt> CreateAsync(ReservationSubmission submission, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(submission);
        ArgumentNullException.ThrowIfNull(submission.Selection);
        ArgumentNullException.ThrowIfNull(submission.Customer);
        if (submission.SubmissionId == Guid.Empty)
            throw new CatalogValidationException("Recarga la página para iniciar una reserva válida.");
        var selection = NormalizeSelection(submission.Selection);
        submission = submission with { Selection = selection };
        var customer = NormalizeCustomer(submission.Customer);
        var fingerprint = Fingerprint(submission, customer);

        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var existing = await db.Reservations.AsNoTracking().SingleOrDefaultAsync(r => r.SubmissionId == submission.SubmissionId, ct);
        if (existing is not null) return ExistingReceipt(existing, fingerprint);

        // Keep the catalogue values used for the final quote stable until the record is saved.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        await RentalVehicleLock.AcquireAsync(db, selection.VehicleId, ct);
        // A simultaneous retry may have waited while the original request was saved.
        existing = await db.Reservations.AsNoTracking().SingleOrDefaultAsync(r => r.SubmissionId == submission.SubmissionId, ct);
        if (existing is not null)
        {
            await transaction.CommitAsync(ct);
            return ExistingReceipt(existing, fingerprint);
        }
        var (quote, settings) = await BuildQuoteAsync(db, submission.Selection, ct);
        await VehicleAvailabilityQueries.EnsureAvailableAsync(db, quote.VehicleId, quote.PickupAt, quote.ReturnAt, ct);
        if (quote.UnitPrice != submission.ExpectedUnitPrice || quote.Total != submission.ExpectedTotal)
            throw new CatalogValidationException("La tarifa cambió. Vuelve al resumen para revisar el importe actualizado antes de confirmar.");
        if (quote.DepositUsd != submission.ExpectedDepositUsd || quote.InsuranceIncluded != submission.ExpectedInsuranceIncluded)
            throw new CatalogValidationException(ReservationMessageText.Get("ConditionsChanged"));
        var phone = WhatsAppDigits(settings.WhatsAppNumber);

        var reservation = CreateRecord(submission.SubmissionId, fingerprint, quote, customer, phone);
        db.Reservations.Add(reservation);
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            await transaction.RollbackAsync(ct);
            await using var retryDb = await contextFactory.CreateDbContextAsync(ct);
            var duplicate = await retryDb.Reservations.AsNoTracking().SingleOrDefaultAsync(r => r.SubmissionId == submission.SubmissionId, ct);
            if (duplicate is null) throw;
            return ExistingReceipt(duplicate, fingerprint);
        }
        var receipt = ToReceipt(reservation);
        if (emailNotifier is not null)
            await emailNotifier.NotifyCreatedAsync(reservation, settings);
        return receipt;
    }

    internal static async Task<(ReservationQuote Quote, BusinessSettings Settings)> BuildQuoteAsync(
        RentalsDbContext db, ReservationSelection selection, CancellationToken ct, bool requirePublished = true,
        DateOnly? retainedPickupDate = null)
    {
        var settings = await db.BusinessSettings.AsNoTracking().SingleAsync(ct);
        var currency = selection.Currency?.Trim().ToUpperInvariant();
        var period = selection.Period?.Trim().ToLowerInvariant();
        if (currency is not ("USD" or "NIO") || (currency == "USD" ? !settings.UsdEnabled : !settings.NioEnabled))
            throw new CatalogValidationException(RentalManagementText.Get("CurrencyInvalid"));
        if (period is not ("day" or "hour") || (period == "day" ? !settings.DailyRentalEnabled : !settings.HourlyRentalEnabled))
            throw new CatalogValidationException(RentalManagementText.Get("PeriodInvalid"));
        var vehicle = await db.Vehicles.AsNoTracking().Include(v => v.Photos.OrderBy(p => p.SortOrder))
            .SingleOrDefaultAsync(v => v.Id == selection.VehicleId && (!requirePublished || v.IsPublished), ct)
            ?? throw new CatalogValidationException(RentalManagementText.Get(requirePublished ? "VehicleNotPublished" : "VehicleNotFound"));
        var pickupPlace = ReservationPlaces.Find(selection.PickupPlaceCode)
            ?? throw new CatalogValidationException(ReservationMessageText.Get("PickupPlaceInvalid"));
        var returnPlace = ReservationPlaces.Find(selection.ReturnPlaceCode)
            ?? throw new CatalogValidationException(ReservationMessageText.Get("ReturnPlaceInvalid"));
        var local = pickupPlace.Kind == ReservationPlaceKind.Local || returnPlace.Kind == ReservationPlaceKind.Local
            ? await db.Locations.AsNoTracking().OrderByDescending(l => l.IsPrimary).ThenBy(l => l.Name).FirstOrDefaultAsync(ct)
            : null;
        var pickup = PlaceSnapshot(pickupPlace, local, selection.PickupAddress);
        var returned = PlaceSnapshot(returnPlace, local, selection.ReturnAddress);

        if (vehicle.DepositUsd is not > 0)
            throw new CatalogValidationException(ReservationMessageText.Get("DepositNotConfigured"));
        var minimumDays = settings.MinimumRentalDays;
        var units = RentalUnits(selection.PickupDate, selection.ReturnDate, period, minimumDays, retainedPickupDate);
        // Keep the existing storage shape; midnight represents a date, not a promised pickup time.
        var pickupAt = selection.PickupDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var returnAt = selection.ReturnDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var price = VehiclePricing.GetPrice(vehicle, currency, period);
        if (price is not > 0)
            throw new CatalogValidationException(RentalManagementText.Get("RateMissing"));
        var total = decimal.Round(price.Value * units, 2, MidpointRounding.AwayFromZero);
        if (total > 9999999999999999.99m)
            throw new CatalogValidationException(RentalManagementText.Get("AmountTooLarge"));
        return (new ReservationQuote(vehicle.Id, vehicle.Name, vehicle.Slug, vehicle.Photos.FirstOrDefault()?.Path,
            pickupPlace.Code, pickup.Id, pickup.Name, pickup.Address, returnPlace.Code, returned.Id, returned.Name, returned.Address,
            pickupAt, returnAt, BusinessTimeZone, currency, period, units, minimumDays, price.Value, total,
            vehicle.DepositUsd, settings.InsuranceIncluded), settings);
    }

    internal static (Guid? Id, string Name, string Address) PlaceSnapshot(ReservationPlace place, Location? local, string requestedAddress) =>
        place.Kind == ReservationPlaceKind.Local
            ? local is null ? (null, place.Name, string.Empty) : (local.Id, local.Name, local.Address)
            : (null, place.Name, requestedAddress);

    internal static ReservationSelection NormalizeSelection(ReservationSelection source)
    {
        var pickupPlace = ReservationPlaces.Find(source.PickupPlaceCode)
            ?? throw new CatalogValidationException(ReservationMessageText.Get("PickupPlaceInvalid"));
        var returnPlace = ReservationPlaces.Find(source.ReturnPlaceCode)
            ?? throw new CatalogValidationException(ReservationMessageText.Get("ReturnPlaceInvalid"));
        return new ReservationSelection
        {
            VehicleId = source.VehicleId,
            PickupPlaceCode = pickupPlace.Code,
            ReturnPlaceCode = returnPlace.Code,
            PickupAddress = RequestedAddress(pickupPlace, source.PickupAddress, "PickupAddressTooLong"),
            ReturnAddress = RequestedAddress(returnPlace, source.ReturnAddress, "ReturnAddressTooLong"),
            PickupDate = source.PickupDate,
            ReturnDate = source.ReturnDate,
            Currency = source.Currency,
            Period = source.Period
        };
    }

    private static string RequestedAddress(ReservationPlace place, string? value, string lengthErrorKey)
    {
        if (place.Kind == ReservationPlaceKind.Local) return string.Empty;
        var address = Clean(value);
        if (address.Length > ReservationSelection.MaximumAddressLength)
            throw new CatalogValidationException(ReservationMessageText.Get(lengthErrorKey));
        if (address.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t')))
            throw new CatalogValidationException(ReservationMessageText.Get("PlaceAddressInvalidCharacters"));
        return address;
    }

    private static int RentalUnits(DateOnly pickupDate, DateOnly returnDate, string period, int? minimumDays,
        DateOnly? retainedPickupDate = null)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Managua));
        if (pickupDate < today && pickupDate != retainedPickupDate)
            throw new CatalogValidationException(ReservationMessageText.Get("PickupDatePast"));
        if (returnDate <= pickupDate)
            throw new CatalogValidationException(ReservationMessageText.Get("ReturnDateAfterPickup"));
        var rentalDays = returnDate.DayNumber - pickupDate.DayNumber;
        if (minimumDays is { } days && rentalDays < days)
            throw new CatalogValidationException(ReservationMessageText.Get(days == 1 ? "MinimumRentalDay" : "MinimumRentalDays", days));
        return period == "hour" ? checked(rentalDays * 24) : rentalDays;
    }

    private static ReservationCustomer NormalizeCustomer(ReservationCustomer source)
    {
        var customer = new ReservationCustomer
        {
            FirstName = Clean(source.FirstName), LastName = Clean(source.LastName), Email = Clean(source.Email),
            MobilePhone = Clean(source.MobilePhone), Address = Clean(source.Address), City = Clean(source.City), Notes = Clean(source.Notes)
        };
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(customer, new ValidationContext(customer), results, true))
            throw new CatalogValidationException(string.Join(" ", results.Select(r => r.ErrorMessage)));
        var singleLineFields = new[] { customer.FirstName, customer.LastName, customer.Email, customer.MobilePhone, customer.Address, customer.City };
        if (singleLineFields.Any(value => value.Any(char.IsControl)) || customer.Notes.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t')))
            throw new CatalogValidationException("Revisa los datos del cliente y retira los caracteres de control.");
        return customer;
    }

    private static string WhatsAppDigits(string? configured)
    {
        var digits = new string((configured ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
        if (digits.Length is < 8 or > 15)
            throw new CatalogValidationException("El negocio debe configurar su WhatsApp de contacto antes de recibir reservas.");
        return digits;
    }

    private static string Fingerprint(ReservationSubmission submission, ReservationCustomer customer)
    {
        var request = new
        {
            submission.Selection.VehicleId,
            PickupPlaceCode = submission.Selection.PickupPlaceCode?.Trim().ToLowerInvariant(),
            ReturnPlaceCode = submission.Selection.ReturnPlaceCode?.Trim().ToLowerInvariant(),
            submission.Selection.PickupDate, submission.Selection.ReturnDate,
            Currency = submission.Selection.Currency?.Trim().ToUpperInvariant(), Period = submission.Selection.Period?.Trim().ToLowerInvariant(),
            Customer = customer, submission.ExpectedUnitPrice, submission.ExpectedTotal
        };
        // Preserve the fingerprint format of submissions saved before policy snapshots existed.
        var bytes = submission.ExpectedDepositUsd is null && submission.ExpectedInsuranceIncluded is null
            ? JsonSerializer.SerializeToUtf8Bytes(request)
            : JsonSerializer.SerializeToUtf8Bytes(new { Request = request, submission.ExpectedDepositUsd, submission.ExpectedInsuranceIncluded });
        // Empty or office-only addresses keep the format of previously registered submissions.
        if (submission.Selection.PickupAddress.Length > 0 || submission.Selection.ReturnAddress.Length > 0)
            bytes = JsonSerializer.SerializeToUtf8Bytes(new
            {
                RequestFingerprint = Convert.ToHexString(SHA256.HashData(bytes)),
                submission.Selection.PickupAddress,
                submission.Selection.ReturnAddress
            });
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    private static Reservation CreateRecord(Guid submissionId, string fingerprint, ReservationQuote quote, ReservationCustomer customer, string phone) => new()
    {
        SubmissionId = submissionId, SubmissionFingerprint = fingerprint, CreatedAtUtc = DateTime.UtcNow,
        VehicleId = quote.VehicleId, VehicleName = quote.VehicleName, VehicleSlug = quote.VehicleSlug, VehiclePhotoPath = quote.VehiclePhotoPath,
        PickupPlaceCode = quote.PickupPlaceCode, PickupLocationId = quote.PickupLocationId, PickupLocationName = quote.PickupLocationName, PickupLocationAddress = quote.PickupLocationAddress,
        ReturnPlaceCode = quote.ReturnPlaceCode, ReturnLocationId = quote.ReturnLocationId, ReturnLocationName = quote.ReturnLocationName, ReturnLocationAddress = quote.ReturnLocationAddress,
        PickupAt = quote.PickupAt, ReturnAt = quote.ReturnAt, TimeZoneId = quote.TimeZoneId,
        Currency = quote.Currency, Period = quote.Period, RentalUnits = quote.RentalUnits, MinimumRentalDays = quote.MinimumRentalDays,
        UnitPrice = quote.UnitPrice, Total = quote.Total, DepositUsd = quote.DepositUsd, InsuranceIncluded = quote.InsuranceIncluded,
        CustomerFirstName = customer.FirstName, CustomerLastName = customer.LastName,
        CustomerEmail = customer.Email, CustomerMobilePhone = customer.MobilePhone, CustomerAddress = customer.Address,
        CustomerCity = customer.City, Notes = customer.Notes, WhatsAppNumber = phone
    };

    private static ReservationReceipt ExistingReceipt(Reservation reservation, string fingerprint)
    {
        if (!string.Equals(reservation.SubmissionFingerprint, fingerprint, StringComparison.Ordinal))
            throw new CatalogValidationException("Esta solicitud ya fue registrada con otros datos. Inicia una nueva reserva desde el catálogo.");
        return ToReceipt(reservation);
    }

    private static ReservationReceipt ToReceipt(Reservation reservation)
    {
        var number = ReservationSnapshots.Number(reservation.Id);
        var name = ReservationSnapshots.CustomerName(reservation.CustomerFirstName, reservation.CustomerLastName);
        var quote = ReservationSnapshots.Quote(reservation);
        var message = new StringBuilder()
            .AppendLine(ReservationMessageText.Get("Introduction"))
            .AppendLine(ReservationMessageText.Get("ReservationNumber", number))
            .AppendLine(ReservationMessageText.Get("Vehicle", quote.VehicleName));
        if (name.Length > 0)
            message.AppendLine(ReservationMessageText.Get("Customer", name));
        message.AppendLine(ReservationMessageText.Get("CustomerWhatsApp", reservation.CustomerMobilePhone))
            .AppendLine(ReservationMessageText.Get("Pickup", quote.PickupAt.ToString("d", CultureInfo.CurrentCulture), ReservationMessageText.PlaceName(quote.PickupLocationName)));
        if (!string.IsNullOrWhiteSpace(quote.PickupLocationAddress))
            message.AppendLine(ReservationMessageText.Get("PickupAddress", quote.PickupLocationAddress));
        message.AppendLine(ReservationMessageText.Get("Return", quote.ReturnAt.ToString("d", CultureInfo.CurrentCulture), ReservationMessageText.PlaceName(quote.ReturnLocationName)));
        if (!string.IsNullOrWhiteSpace(quote.ReturnLocationAddress))
            message.AppendLine(ReservationMessageText.Get("ReturnAddress", quote.ReturnLocationAddress));
        message.AppendLine(ReservationMessageText.Get("Rental", quote.RentalUnits,
                ReservationMessageText.Get(quote.Period == "hour"
                    ? quote.RentalUnits == 1 ? "Hour" : "Hours"
                    : quote.RentalUnits == 1 ? "Day" : "Days")))
            .AppendLine(ReservationMessageText.Get("Total", quote.Currency, quote.Total.ToString("N2", CultureInfo.CurrentCulture)));
        if (quote.DepositUsd is { } deposit)
            message.AppendLine(ReservationMessageText.Get("Deposit", deposit.ToString("N2", CultureInfo.CurrentCulture)));
        if (quote.InsuranceIncluded == true)
            message.AppendLine(ReservationMessageText.Get("InsuranceIncluded"));
        var payment = quote.PaymentTotals;
        var pendingLocationCharge = ReservationLocationCharges.RequiresAssessment(quote);
        if (payment.TotalUsd is { } totalUsd)
            message.AppendLine(ReservationMessageText.Get(pendingLocationCharge ? "PaymentTotalBeforeLocationChargeUsd" : "PaymentTotalUsd", totalUsd.ToString("N2", CultureInfo.CurrentCulture)));
        else if (payment.UsesSeparateCurrencies && payment.DepositUsd is { } depositUsd)
            message.AppendLine(ReservationMessageText.Get(pendingLocationCharge ? "PaymentTotalBeforeLocationChargeSeparateCurrencies" : "PaymentTotalSeparateCurrencies", payment.RentalCurrency,
                payment.RentalSubtotal.ToString("N2", CultureInfo.CurrentCulture), depositUsd.ToString("N2", CultureInfo.CurrentCulture)));
        else if (!payment.HasKnownDeposit)
            message.AppendLine(ReservationMessageText.Get("PaymentTotalUnknownDeposit"));
        if (pendingLocationCharge)
            message.AppendLine(ReservationMessageText.Get("LocationChargeNotice"));
        message.Append(ReservationMessageText.Get("ConfirmationPending"));
        var url = $"https://web.whatsapp.com/send?phone={reservation.WhatsAppNumber}&text={Uri.EscapeDataString(message.ToString())}";
        return new ReservationReceipt(number, quote, name, url);
    }

    private static string Clean(string? value) => value?.Trim() ?? string.Empty;
}
