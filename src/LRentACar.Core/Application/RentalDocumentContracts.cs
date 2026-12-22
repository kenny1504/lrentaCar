using System.Globalization;

namespace LRentACar.Core;

public sealed record RentalDocumentData(RentalDetail Rental, BusinessContent Business);

public interface IRentalDocumentService
{
    Task<RentalDocumentData?> GetDocumentAsync(Guid rentalId, CancellationToken ct = default);
    byte[] GeneratePdf(RentalDocumentData data, CultureInfo culture);
}

public sealed record RentalDocumentField(string Label, string Value);

// Both the responsive preview and PDF consume these formatted snapshot values.
public sealed record RentalDocumentPresentation(
    string Title, string Number, string Status, string CreatedAt, string UpdatedAt, string Source,
    string BusinessName, string BusinessContact,
    IReadOnlyList<RentalDocumentField> CustomerFields,
    IReadOnlyList<RentalDocumentField> VehicleFields,
    IReadOnlyList<RentalDocumentField> TripFields,
    IReadOnlyList<RentalDocumentField> HandoverFields,
    IReadOnlyList<RentalDocumentField> Charges,
    IReadOnlyList<RentalDocumentField> SummaryFields,
    string TotalLabel, string TotalDue)
{
    public const string LogoPath = "/images/logo.png";

    public static RentalDocumentPresentation Create(RentalDocumentData data, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(culture);
        var rental = data.Rental;
        var customer = rental.Customer;
        var quote = rental.Quote;
        string Text(string key) => RentalDocumentText.GetFor(culture, key);
        string Value(string? value) => string.IsNullOrWhiteSpace(value) ? Text("NotRecorded") : value.Trim();
        string Date(DateOnly? date) => date?.ToString("d MMM yyyy", culture) ?? Text("NotRecorded");
        string Amount(decimal amount, string currency) => $"{currency} {amount.ToString("N2", culture)}";
        RentalDocumentField Field(string key, string? value) => new(Text(key), Value(value));
        var isNio = quote.Currency == "NIO";
        var totalDue = isNio ? Amount(rental.ServiceTotal, "NIO")
            : rental.PaymentTotals.TotalUsd is { } usd ? Amount(usd, "USD") : Text("DepositToConfirm");
        var business = data.Business.Settings;
        var contact = string.Join(" · ", new[] { business.Phone, business.WhatsAppNumber == business.Phone ? null : business.WhatsAppNumber, business.Email }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
        var localTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Managua");
        string Timestamp(DateTime value) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(value, DateTimeKind.Utc), localTimeZone)
            .ToString("d MMM yyyy, HH:mm", culture);
        var period = Text(quote.Period == "hour" ? "PerHour" : "PerDay");
        return new RentalDocumentPresentation(
            Text("Title"), rental.Number, Text(rental.Status is "Confirmed" or "Completed" or "Cancelled" ? rental.Status : "UnknownStatus"),
            Timestamp(rental.CreatedAtUtc), Timestamp(rental.UpdatedAtUtc),
            rental.ReservationId is { } reservationId ? $"LR-{reservationId.ToString("D6", CultureInfo.InvariantCulture)}" : Text("Manual"),
            Value(business.Name), contact,
            [
                Field("CustomerName", $"{customer.FirstName} {customer.LastName}"), Field("Phone", customer.MobilePhone),
                Field("Email", customer.Email),
                Field("IdentityType", customer.IdentityDocumentType is "NationalId" or "Passport" ? Text(customer.IdentityDocumentType) : customer.IdentityDocumentType),
                Field("IdentityNumber", customer.IdentityDocumentNumber), Field("BirthDate", Date(customer.BirthDate)),
                Field("LicenseNumber", customer.LicenseNumber), Field("LicenseCountry", customer.LicenseCountry),
                Field("LicenseExpiry", Date(customer.LicenseExpiresOn)), Field("Address", customer.Address), Field("City", customer.City),
                Field("EmergencyContact", customer.EmergencyContactName), Field("EmergencyPhone", customer.EmergencyContactPhone)
            ],
            [Field("VehicleName", quote.VehicleName), Field("Plate", rental.VehiclePlate)],
            [
                Field("PickupDate", Date(DateOnly.FromDateTime(quote.PickupAt))), Field("ReturnDate", Date(DateOnly.FromDateTime(quote.ReturnAt))),
                Field("PickupPlace", PlaceName(quote.PickupLocationName, culture)), Field("ReturnPlace", PlaceName(quote.ReturnLocationName, culture)),
                Field("PickupAddress", quote.PickupLocationAddress), Field("ReturnAddress", quote.ReturnLocationAddress)
            ],
            [
                Field("Odometer", rental.HandoverOdometerKm is { } km ? $"{km.ToString("N0", culture)} km" : null),
                Field("Fuel", rental.HandoverFuelPercent is { } fuel ? $"{fuel.ToString("N0", culture)} %" : null)
            ],
            rental.AdditionalCharges.Select(charge => new RentalDocumentField(charge.Description, Amount(charge.Amount, quote.Currency))).ToArray(),
            [
                Field("Rate", $"{Amount(quote.UnitPrice, quote.Currency)} {period}"),
                Field("Units", $"{quote.RentalUnits.ToString("N0", culture)} {Text(quote.Period == "hour" ? "Hours" : "Days")}"),
                Field("MinimumRental", quote.MinimumRentalDays is { } minimum ? $"{minimum.ToString("N0", culture)} {Text("Days")}" : null),
                Field("RentalSubtotal", Amount(quote.Total, quote.Currency)), Field("ChargesSubtotal", Amount(rental.AdditionalChargesTotal, quote.Currency)),
                Field("ServiceTotal", Amount(rental.ServiceTotal, quote.Currency)),
                .. (quote.Currency == "USD"
                    ? new[] { Field("Deposit", quote.DepositUsd is { } value ? Amount(value, "USD") : null) }
                    : Array.Empty<RentalDocumentField>()),
                Field("Insurance", Text(quote.InsuranceIncluded switch { true => "Included", false => "NotIncluded", _ => "NotRecorded" }))
            ],
            Text(isNio ? "ServiceTotal" : "TotalDue"), totalDue);
    }

    private static string PlaceName(string name, CultureInfo culture) => name switch
    {
        "En local" => RentalDocumentText.GetFor(culture, "Local"),
        "Aeropuerto" => RentalDocumentText.GetFor(culture, "Airport"),
        _ => name
    };
}
