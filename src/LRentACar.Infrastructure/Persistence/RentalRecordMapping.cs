using System.Text.Json;
using LRentACar.Core;

namespace LRentACar.Infrastructure;

internal static class RentalRecordMapping
{
    internal static RentalListItem ListItem(RentalServiceRecord rental) => new(rental.Id, rental.Number, rental.Status, rental.CreatedAtUtc,
        rental.CustomerName, rental.VehicleName, DateOnly.FromDateTime(rental.PickupAt), DateOnly.FromDateTime(rental.ReturnAt),
        rental.Currency, rental.Total, rental.ReservationId, rental.VehiclePlate);

    internal static RentalDetail Detail(RentalServiceRecord rental) => new(rental.Id, rental.Number, rental.Status,
        rental.CreatedAtUtc, rental.UpdatedAtUtc, rental.ReservationId, rental.CustomerId,
        JsonSerializer.Deserialize<ReservationQuote>(rental.QuoteSnapshotJson) ?? throw new InvalidDataException("Missing rental quote snapshot."),
        JsonSerializer.Deserialize<RentalCustomerSnapshot>(rental.CustomerSnapshotJson) ?? throw new InvalidDataException("Missing rental customer snapshot."),
        JsonSerializer.Deserialize<RentalDocumentSnapshot[]>(rental.DocumentsSnapshotJson) ?? [], rental.Notes, rental.RowVersion,
        JsonSerializer.Deserialize<RentalAdditionalCharge[]>(rental.AdditionalChargesJson)
            ?? throw new InvalidDataException("Missing rental additional charges snapshot."), rental.VehicleUnitId, rental.VehiclePlate,
        rental.HandoverOdometerKm, rental.HandoverFuelPercent,
        JsonSerializer.Deserialize<RentalDiscount[]>(rental.DiscountsJson)
            ?? throw new InvalidDataException("Missing rental discounts snapshot."));

    internal static RentalCustomerSnapshot CustomerSnapshot(Customer c) => new(c.FirstName, c.LastName, c.Email, c.MobilePhone,
        c.Address, c.City, c.IdentityDocumentType, c.IdentityDocumentNumber, c.LicenseNumber, c.LicenseCountry, c.LicenseExpiresOn,
        c.BirthDate, c.EmergencyContactName, c.EmergencyContactPhone);

    internal static string Search(string? value)
    {
        var search = value?.Trim() ?? string.Empty;
        if (search.Length > 120) throw new CatalogValidationException(RentalManagementText.Get("SearchTooLong"));
        return search;
    }

    internal static int Page(int page, int count, int pageSize) => Math.Clamp(page, 1, count == 0 ? 1 : (count - 1) / pageSize + 1);
}
