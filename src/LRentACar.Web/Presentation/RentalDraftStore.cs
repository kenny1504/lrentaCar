using LRentACar.Core;
using Microsoft.Extensions.Caching.Memory;

namespace LRentACar.Web.Presentation;

// Short-lived, administrator-bound drafts preserve a manual service while its customer
// file is edited. Personal details stay on the server, outside URLs and browser storage.
public sealed class RentalDraftStore(IMemoryCache cache)
{
    public RentalEditorDraft? Get(string administrator, Guid id) => cache.Get<RentalEditorDraft>(("rental-draft", administrator, id));
    public void Save(string administrator, Guid id, RentalEditorDraft draft) => cache.Set(("rental-draft", administrator, id), draft, TimeSpan.FromMinutes(30));
    public void Remove(string administrator, Guid id) => cache.Remove(("rental-draft", administrator, id));
}

public sealed record RentalEditorDraft(ReservationSelection Selection, Guid CustomerId, long? ReservationId, string Notes, Guid SubmissionId,
    IReadOnlyList<RentalChargeDraft>? AdditionalCharges = null, Guid? VehicleUnitId = null,
    int? HandoverOdometerKm = null, int? HandoverFuelPercent = null,
    Guid? RentalId = null, byte[]? RentalRowVersion = null, bool RefreshCustomerSnapshot = false,
    IReadOnlyList<RentalChargeDraft>? Discounts = null);

public sealed record RentalChargeDraft(string Description, string Amount);
