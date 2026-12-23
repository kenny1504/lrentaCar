using System.Globalization;

namespace LRentACar.Core;

public sealed record RentalDocumentData(RentalDetail Rental, BusinessContent Business,
    int? VehicleYear = null, string? VehicleDrivetrain = null, RentalDocumentDigitalAccess? DigitalAccess = null);

public sealed record RentalDocumentDigitalAccess(string Url, byte[] QrPng);

public interface IRentalDocumentService
{
    Task<RentalDocumentData?> GetDocumentAsync(Guid rentalId, CancellationToken ct = default);
    byte[] GeneratePdf(RentalDocumentData data, CultureInfo culture);
}

public sealed record RentalDocumentField(string Label, string Value);

// Both the responsive preview and PDF consume these formatted snapshot values.
public sealed record RentalDocumentPresentation(
    string Title, string Number, string Source,
    string BusinessName, string BusinessContact,
    IReadOnlyList<RentalDocumentField> CustomerFields,
    IReadOnlyList<RentalDocumentField> VehicleFields,
    IReadOnlyList<RentalDocumentField> TripFields,
    IReadOnlyList<RentalDocumentField> HandoverFields,
    IReadOnlyList<RentalDocumentField> Charges,
    IReadOnlyList<RentalDocumentField> Discounts,
    IReadOnlyList<RentalDocumentField> SummaryFields,
    string TotalLabel, string TotalDue, RentalDocumentDigitalAccess? DigitalAccess = null)
{
    public const string LogoPath = "/images/logo.png";
    public const string DeveloperWebsiteUrl = "https://www.ksoftech.com/";
    public const string DeveloperWebsiteName = "www.ksoftech.com";

    public static RentalDocumentPresentation Create(RentalDocumentData data, CultureInfo culture, bool showMissingValueText = true)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(culture);
        var rental = data.Rental;
        var customer = rental.Customer;
        var quote = rental.Quote;
        string Text(string key) => RentalDocumentText.GetFor(culture, key);
        string Value(string? value) => string.IsNullOrWhiteSpace(value)
            ? (showMissingValueText ? Text("NotRecorded") : string.Empty)
            : value.Trim();
        string? Date(DateOnly? date) => date?.ToString("d MMM yyyy", culture);
        string Amount(decimal amount, string currency) => $"{currency} {amount.ToString("N2", culture)}";
        RentalDocumentField Field(string key, string? value) => new(Text(key), Value(value));
        var isNio = quote.Currency == "NIO";
        var totalDue = isNio ? Amount(rental.ServiceTotal, "NIO")
            : rental.PaymentTotals.TotalUsd is { } usd ? Amount(usd, "USD")
            : Text(showMissingValueText ? "DepositToConfirm" : "TotalToConfirm");
        var business = data.Business.Settings;
        var contact = string.Join(" · ", new[] { business.Phone, business.WhatsAppNumber == business.Phone ? null : business.WhatsAppNumber, business.Email }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
        var period = Text(quote.Period == "hour" ? "PerHour" : "PerDay");
        return new RentalDocumentPresentation(
            Text("Title"), rental.Number,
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
            [
                Field("VehicleName", quote.VehicleName), Field("Plate", rental.VehiclePlate),
                Field("VehicleYear", data.VehicleYear?.ToString("0", culture)), Field("Drivetrain", data.VehicleDrivetrain)
            ],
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
            rental.Discounts.Select(discount => new RentalDocumentField(discount.Description, Amount(-discount.Amount, quote.Currency))).ToArray(),
            [
                Field("Rate", $"{Amount(quote.UnitPrice, quote.Currency)} {period}"),
                Field("Units", $"{quote.RentalUnits.ToString("N0", culture)} {Text(quote.Period == "hour" ? "Hours" : "Days")}"),
                Field("MinimumRental", quote.MinimumRentalDays is { } minimum ? $"{minimum.ToString("N0", culture)} {Text("Days")}" : null),
                Field("RentalSubtotal", Amount(quote.Total, quote.Currency)), Field("ChargesSubtotal", Amount(rental.AdditionalChargesTotal, quote.Currency)),
                .. (rental.Discounts.Count > 0
                    ? new[] { Field("DiscountsSubtotal", Amount(-rental.DiscountsTotal, quote.Currency)) }
                    : Array.Empty<RentalDocumentField>()),
                Field("ServiceTotal", Amount(rental.ServiceTotal, quote.Currency)),
                .. (quote.Currency == "USD"
                    ? new[] { Field("Deposit", quote.DepositUsd is { } value ? Amount(value, "USD") : null) }
                    : Array.Empty<RentalDocumentField>()),
                Field("Insurance", quote.InsuranceIncluded switch { true => Text("Included"), false => Text("NotIncluded"), _ => null })
            ],
            Text(isNio ? "ServiceTotal" : "TotalDue"), totalDue, data.DigitalAccess);
    }

    private static string PlaceName(string name, CultureInfo culture) => name switch
    {
        "En local" => RentalDocumentText.GetFor(culture, "Local"),
        "Aeropuerto" => RentalDocumentText.GetFor(culture, "Airport"),
        _ => name
    };
}
