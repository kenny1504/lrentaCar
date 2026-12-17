using System.Globalization;
using LRentACar.Core;

namespace LRentACar.Infrastructure;

internal static class ReservationSnapshots
{
    public static string Number(long id) => $"LR-{id.ToString("D6", CultureInfo.InvariantCulture)}";
    public static string CustomerName(string firstName, string lastName) => $"{firstName} {lastName}".Trim();

    public static ReservationQuote Quote(Reservation reservation) => new(
        reservation.VehicleId, reservation.VehicleName, reservation.VehicleSlug, reservation.VehiclePhotoPath,
        reservation.PickupPlaceCode, reservation.PickupLocationId, reservation.PickupLocationName, reservation.PickupLocationAddress,
        reservation.ReturnPlaceCode, reservation.ReturnLocationId, reservation.ReturnLocationName, reservation.ReturnLocationAddress,
        reservation.PickupAt, reservation.ReturnAt, reservation.TimeZoneId,
        reservation.Currency, reservation.Period, reservation.RentalUnits, reservation.MinimumRentalDays, reservation.UnitPrice, reservation.Total,
        reservation.DepositUsd, reservation.InsuranceIncluded);

    public static ReservationCustomer Customer(Reservation reservation) => new()
    {
        FirstName = reservation.CustomerFirstName,
        LastName = reservation.CustomerLastName,
        Email = reservation.CustomerEmail,
        MobilePhone = reservation.CustomerMobilePhone,
        Address = reservation.CustomerAddress,
        City = reservation.CustomerCity,
        Notes = reservation.Notes
    };
}
