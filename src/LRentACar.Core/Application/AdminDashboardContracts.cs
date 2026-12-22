namespace LRentACar.Core;

// Operational figures always describe the current fleet, independently of the financial filters.
public sealed record DashboardFleetSummary(int TotalUnits, int RentedUnits, int AvailableUnits, int Models,
    int UnregisteredUnits);

// Contracted value includes rental charges and additional charges, excludes deposits, and does not record payment.
public sealed record DashboardPeriodSummary(int RentalCount, decimal ContractedValue,
    int PreviousMonthRentalCount, decimal PreviousMonthContractedValue);

public sealed record DashboardAttentionSummary(int PickupsNext7Days, int ReturnsNext7Days,
    int PendingClosure, int UnreviewedRequests);

public sealed record DashboardMonthSummary(int Month, int RentalCount, decimal ContractedValue);

public sealed record DashboardVehicleRanking(Guid VehicleId, string VehicleName, int RentalCount,
    decimal ContractedValue);

public sealed record DashboardReturnItem(Guid Id, string Number, Guid VehicleId, string VehicleName,
    string? VehiclePlate, DateOnly ReturnDate);

public sealed record AdminDashboardReport(int Year, int Month, string Currency, DateOnly Today,
    DateTimeOffset GeneratedAtUtc, DashboardFleetSummary Fleet, DashboardPeriodSummary SelectedMonth,
    DashboardAttentionSummary Attention, IReadOnlyList<DashboardMonthSummary> Months,
    IReadOnlyList<DashboardVehicleRanking> TopVehicles, IReadOnlyList<DashboardReturnItem> UpcomingReturns);

public interface IAdminDashboardService
{
    Task<AdminDashboardReport> GetAsync(int year, int month, string currency, CancellationToken ct = default);
}
