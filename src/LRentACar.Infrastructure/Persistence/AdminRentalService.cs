using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using LRentACar.Core;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class AdminRentalService(IDbContextFactory<RentalsDbContext> contextFactory) : IAdminRentalService
{
    public async Task<RentalListPage> GetRentalsAsync(RentalListFilter? filter = null, CancellationToken ct = default)
    {
        filter ??= new RentalListFilter();
        var search = RentalRecordMapping.Search(filter.Search);
        var status = filter.Status?.Trim();
        if (!string.IsNullOrEmpty(status) && !RentalStatuses.IsValid(status))
            throw Error("StatusInvalid");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var query = db.RentalServices.AsNoTracking();
        if (filter.CustomerId is { } customerId) query = query.Where(r => r.CustomerId == customerId);
        if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
        if (search.Length > 0) query = query.Where(r => r.Number.Contains(search) || r.CustomerName.Contains(search)
            || r.VehicleName.Contains(search) || r.VehiclePlate != null && r.VehiclePlate.Contains(search));
        var count = await query.CountAsync(ct);
        var page = RentalRecordMapping.Page(filter.Page, count, RentalListFilter.ResultsPerPage);
        var rows = await query.OrderByDescending(r => r.CreatedAtUtc).ThenBy(r => r.Id)
            .Skip((page - 1) * RentalListFilter.ResultsPerPage).Take(RentalListFilter.ResultsPerPage).ToListAsync(ct);
        return new RentalListPage(rows.Select(RentalRecordMapping.ListItem).ToArray(), count, page, RentalListFilter.ResultsPerPage);
    }

    public async Task<RentalDetail?> GetRentalAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var rental = await db.RentalServices.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id, ct);
        return rental is null ? null : RentalRecordMapping.Detail(rental);
    }

    public async Task<ReservationQuote> GetQuoteAsync(ReservationSelection selection, long? reservationId = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(selection);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var quote = await BuildQuoteAsync(db, selection, reservationId, ct);
        await CheckAvailabilityAsync(db, quote, ct);
        return quote;
    }

    public async Task<ReservationQuote> GetEditQuoteAsync(Guid id, ReservationSelection selection, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(selection);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var rental = await db.RentalServices.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id, ct)
            ?? throw Error("RentalNotFound");
        EnsureEditable(rental);
        var quote = await BuildEditQuoteAsync(db, rental, selection, ct);
        if (rental.Status == RentalStatuses.Confirmed && !SameDatesAndVehicle(rental, quote))
            await VehicleAvailabilityQueries.EnsureAvailableAsync(db, quote.VehicleId, quote.PickupAt, quote.ReturnAt, ct, id);
        return quote;
    }

    public async Task<IReadOnlyList<RentalVehicleUnitOption>> GetAvailableVehicleUnitsForEditAsync(Guid id, Guid vehicleId,
        DateOnly pickupDate, DateOnly returnDate, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var rental = await db.RentalServices.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id, ct)
            ?? throw Error("RentalNotFound");
        EnsureEditable(rental);
        RentalEditing.ValidateDates(DateOnly.FromDateTime(rental.PickupAt), pickupDate, returnDate);
        var pickup = pickupDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var returned = returnDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var retainedRange = rental.VehicleId == vehicleId && rental.PickupAt == pickup && rental.ReturnAt == returned;
        if (!retainedRange) await EnsureUnitRegistrationAsync(db, vehicleId, ct);
        var requiresAvailability = rental.Status == RentalStatuses.Confirmed;
        var options = new List<RentalVehicleUnitOption>();
        if (!requiresAvailability || (await VehicleAvailabilityQueries.GetAsync(db, vehicleId, pickup, returned, ct,
                excludedRentalId: id)).IsAvailable)
        {
            options = await db.VehicleUnits.AsNoTracking().Where(unit => unit.VehicleId == vehicleId && unit.IsActive
                    && (!requiresAvailability || !db.RentalServices.Any(r => r.Id != id && r.VehicleUnitId == unit.Id
                        && r.Status == RentalStatuses.Confirmed && r.PickupAt < returned && r.ReturnAt > pickup)))
                .OrderBy(unit => unit.Plate).Select(unit => new RentalVehicleUnitOption(unit.Id, unit.Plate)).ToListAsync(ct);
        }
        if (retainedRange && rental.VehicleUnitId is { } retainedUnit)
        {
            var plate = rental.VehiclePlate ?? await db.VehicleUnits.AsNoTracking().Where(unit => unit.Id == retainedUnit)
                .Select(unit => unit.Plate).SingleOrDefaultAsync(ct);
            if (!string.IsNullOrWhiteSpace(plate))
            {
                options.RemoveAll(option => option.Id == retainedUnit);
                options.Insert(0, new RentalVehicleUnitOption(retainedUnit, plate));
            }
        }
        return options;
    }

    public async Task<IReadOnlyList<RentalVehicleUnitOption>> GetAvailableVehicleUnitsAsync(Guid vehicleId,
        DateOnly pickupDate, DateOnly returnDate, CancellationToken ct = default)
    {
        if (pickupDate < BusinessCalendar.Today)
            throw new CatalogValidationException(ReservationMessageText.Get("PickupDatePast"));
        if (returnDate <= pickupDate)
            throw new CatalogValidationException(ReservationMessageText.Get("ReturnDateAfterPickup"));
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var pickup = pickupDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var returned = returnDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var availability = await VehicleAvailabilityQueries.GetAsync(db, vehicleId, pickup, returned, ct);
        await EnsureUnitRegistrationAsync(db, vehicleId, ct);
        if (!availability.IsAvailable) return [];
        // Unassigned historical rentals still consume aggregate capacity; assigned rentals also block their exact unit.
        return await db.VehicleUnits.AsNoTracking().Where(unit => unit.VehicleId == vehicleId && unit.IsActive
                && !db.RentalServices.Any(r => r.VehicleUnitId == unit.Id && r.Status == RentalStatuses.Confirmed
                    && r.PickupAt < returned && r.ReturnAt > pickup))
            .OrderBy(unit => unit.Plate).Select(unit => new RentalVehicleUnitOption(unit.Id, unit.Plate)).ToListAsync(ct);
    }

    public async Task<Guid> CreateRentalAsync(RentalSubmission submission, CancellationToken ct = default)
    {
        submission = NormalizeSubmission(submission);
        if (submission.SubmissionId == Guid.Empty || submission.CustomerId == Guid.Empty)
            throw Error("SubmissionInvalid");
        var additionalCharges = RentalAdditionalCharges.Validate(submission.AdditionalCharges);
        var discounts = RentalDiscounts.Validate(submission.Discounts);
        submission = submission with { AdditionalCharges = additionalCharges, Discounts = discounts.Count == 0 ? null : discounts };
        var fingerprint = Fingerprint(submission);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        // Locks are acquired before any reservation/availability read. Every writer follows this order.
        await RentalVehicleLock.AcquireResourceAsync(db, $"rental-submission:{submission.SubmissionId:N}", ct);
        var existing = await db.RentalServices.AsNoTracking().SingleOrDefaultAsync(r => r.SubmissionId == submission.SubmissionId, ct);
        if (existing is not null)
        {
            if (existing.SubmissionFingerprint != fingerprint) throw Error("SubmissionChanged");
            await transaction.CommitAsync(ct);
            return existing.Id;
        }
        if (submission.ReservationId is { } sourceId) await RentalVehicleLock.AcquireResourceAsync(db, $"rental-reservation:{sourceId}", ct);
        var quote = await BuildQuoteAsync(db, submission.Selection, submission.ReservationId, ct);
        var serviceTotal = RentalDiscounts.ServiceTotal(quote, additionalCharges, discounts);
        await RentalVehicleLock.AcquireAsync(db, quote.VehicleId, ct);
        await CheckAvailabilityAsync(db, quote, ct);
        var vehicleUnit = await GetSelectedUnitAsync(db, submission.VehicleUnitId, quote, ct);
        ValidateExpectedQuote(quote, submission);
        var customer = await db.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == submission.CustomerId, ct)
            ?? throw Error("CustomerNotFound");
        var documents = await db.CustomerDocuments.AsNoTracking().Where(d => d.CustomerId == customer.Id)
            .OrderByDescending(d => d.UploadedAtUtc).ThenByDescending(d => d.Id).ToListAsync(ct);
        ValidateCustomer(customer, quote, documents);
        var latestDocuments = documents.GroupBy(d => d.Kind).Select(g => g.First()).ToArray();
        var now = DateTime.UtcNow;
        var rental = new RentalServiceRecord
        {
            SubmissionId = submission.SubmissionId, SubmissionFingerprint = fingerprint,
            Number = $"CT-{submission.SubmissionId:N}", CreatedAtUtc = now, UpdatedAtUtc = now,
            ReservationId = submission.ReservationId, CustomerId = customer.Id, VehicleId = quote.VehicleId,
            VehicleUnitId = vehicleUnit.Id, VehiclePlate = vehicleUnit.Plate,
            VehicleName = quote.VehicleName, CustomerName = ReservationSnapshots.CustomerName(customer.FirstName, customer.LastName),
            PickupAt = quote.PickupAt, ReturnAt = quote.ReturnAt, Currency = quote.Currency, Total = serviceTotal,
            AdditionalChargesTotal = RentalAdditionalCharges.Total(additionalCharges), AdditionalChargesJson = JsonSerializer.Serialize(additionalCharges),
            DiscountsTotal = RentalDiscounts.Total(discounts), DiscountsJson = JsonSerializer.Serialize(discounts),
            QuoteSnapshotJson = JsonSerializer.Serialize(quote), CustomerSnapshotJson = JsonSerializer.Serialize(RentalRecordMapping.CustomerSnapshot(customer)),
            DocumentsSnapshotJson = JsonSerializer.Serialize(latestDocuments.Select(d => new RentalDocumentSnapshot(d.Id, d.Kind, d.UploadedAtUtc))),
            Notes = submission.Notes,
            HandoverOdometerKm = submission.HandoverOdometerKm, HandoverFuelPercent = submission.HandoverFuelPercent
        };
        if (submission.ReservationId is { } reservationId)
        {
            var changed = await db.Reservations.Where(r => r.Id == reservationId
                    && (r.Status == ReservationStatuses.Registered || r.Status == ReservationStatuses.Reviewed))
                .ExecuteUpdateAsync(setters => setters.SetProperty(r => r.Status, ReservationStatuses.Contracted), ct);
            if (changed != 1) throw Error("ReservationNotConvertible");
        }
        db.RentalServices.Add(rental);
        try { await db.SaveChangesAsync(ct); await transaction.CommitAsync(ct); }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new CatalogValidationException(RentalManagementText.Get("ReservationAlreadyContracted"), exception);
        }
        return rental.Id;
    }

    public async Task UpdateRentalAsync(Guid id, RentalSubmission submission, byte[] rowVersion, CancellationToken ct = default)
    {
        submission = NormalizeSubmission(submission);
        if (submission.CustomerId == Guid.Empty) throw Error("SubmissionInvalid");
        if (rowVersion is not { Length: > 0 }) throw Error("RecordChanged");
        var additionalCharges = RentalAdditionalCharges.Validate(submission.AdditionalCharges);
        var discounts = RentalDiscounts.Validate(submission.Discounts);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        var originalVehicleId = await db.RentalServices.AsNoTracking().Where(r => r.Id == id)
            .Select(r => (Guid?)r.VehicleId).SingleOrDefaultAsync(ct) ?? throw Error("RentalNotFound");
        // Moving a rental locks both inventories in the same order, including opposite-direction moves.
        foreach (var vehicleId in new[] { originalVehicleId, submission.Selection.VehicleId }.Distinct().Order())
            await RentalVehicleLock.AcquireAsync(db, vehicleId, ct);
        var rental = await db.RentalServices.SingleAsync(r => r.Id == id, ct);
        EnsureEditable(rental);
        if (rental.VehicleId != originalVehicleId || !rental.RowVersion.AsSpan().SequenceEqual(rowVersion))
            throw Error("RecordChanged");
        var quote = await BuildEditQuoteAsync(db, rental, submission.Selection, ct);
        ValidateExpectedQuote(quote, submission);
        var serviceTotal = RentalDiscounts.ServiceTotal(quote, additionalCharges, discounts);
        var sameAssignment = SameDatesAndVehicle(rental, quote) && rental.VehicleUnitId == submission.VehicleUnitId;
        if (!sameAssignment)
        {
            if (rental.Status == RentalStatuses.Confirmed)
                await VehicleAvailabilityQueries.EnsureAvailableAsync(db, quote.VehicleId, quote.PickupAt, quote.ReturnAt, ct, id);
            var unit = await GetSelectedUnitAsync(db, submission.VehicleUnitId, quote, ct, id,
                requireAvailable: rental.Status == RentalStatuses.Confirmed);
            rental.VehicleUnitId = unit.Id;
            rental.VehiclePlate = unit.Plate;
        }
        await UpdateCustomerSnapshotAsync(db, rental, submission, quote, ct);
        db.Entry(rental).Property(r => r.RowVersion).OriginalValue = rowVersion;
        rental.VehicleId = quote.VehicleId;
        rental.VehicleName = quote.VehicleName;
        rental.PickupAt = quote.PickupAt;
        rental.ReturnAt = quote.ReturnAt;
        rental.Currency = quote.Currency;
        rental.Total = serviceTotal;
        rental.AdditionalChargesTotal = RentalAdditionalCharges.Total(additionalCharges);
        rental.AdditionalChargesJson = JsonSerializer.Serialize(additionalCharges);
        rental.DiscountsTotal = RentalDiscounts.Total(discounts);
        rental.DiscountsJson = JsonSerializer.Serialize(discounts);
        rental.QuoteSnapshotJson = JsonSerializer.Serialize(quote);
        rental.Notes = submission.Notes;
        rental.HandoverOdometerKm = submission.HandoverOdometerKm;
        rental.HandoverFuelPercent = submission.HandoverFuelPercent;
        rental.UpdatedAtUtc = DateTime.UtcNow;
        try { await db.SaveChangesAsync(ct); await transaction.CommitAsync(ct); }
        catch (DbUpdateConcurrencyException exception)
        { throw new CatalogValidationException(RentalManagementText.Get("RecordChanged"), exception); }
    }

    public async Task UpdateAdditionalChargesAsync(Guid id, IReadOnlyList<RentalAdditionalCharge> charges, byte[] rowVersion, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(charges);
        var normalized = RentalAdditionalCharges.Validate(charges);
        if (rowVersion is not { Length: > 0 }) throw Error("RecordChanged");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var rental = await db.RentalServices.SingleOrDefaultAsync(r => r.Id == id, ct) ?? throw Error("RentalNotFound");
        if (rental.Status is not (RentalStatuses.Confirmed or RentalStatuses.Completed)) throw Error("ChargesUpdateNotAllowed");
        var quote = JsonSerializer.Deserialize<ReservationQuote>(rental.QuoteSnapshotJson)
            ?? throw new InvalidDataException("Missing rental quote snapshot.");
        var discounts = JsonSerializer.Deserialize<RentalDiscount[]>(rental.DiscountsJson)
            ?? throw new InvalidDataException("Missing rental discounts snapshot.");
        db.Entry(rental).Property(r => r.RowVersion).OriginalValue = rowVersion;
        rental.Total = RentalDiscounts.ServiceTotal(quote, normalized, discounts);
        rental.AdditionalChargesTotal = RentalAdditionalCharges.Total(normalized);
        rental.AdditionalChargesJson = JsonSerializer.Serialize(normalized);
        rental.UpdatedAtUtc = DateTime.UtcNow;
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException exception) { throw new CatalogValidationException(RentalManagementText.Get("RecordChanged"), exception); }
    }

    public async Task UpdateDiscountsAsync(Guid id, IReadOnlyList<RentalDiscount> discounts, byte[] rowVersion, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(discounts);
        var normalized = RentalDiscounts.Validate(discounts);
        if (rowVersion is not { Length: > 0 }) throw Error("RecordChanged");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var rental = await db.RentalServices.SingleOrDefaultAsync(r => r.Id == id, ct) ?? throw Error("RentalNotFound");
        if (rental.Status is not (RentalStatuses.Confirmed or RentalStatuses.Completed)) throw Error("DiscountsUpdateNotAllowed");
        var quote = JsonSerializer.Deserialize<ReservationQuote>(rental.QuoteSnapshotJson)
            ?? throw new InvalidDataException("Missing rental quote snapshot.");
        var charges = JsonSerializer.Deserialize<RentalAdditionalCharge[]>(rental.AdditionalChargesJson)
            ?? throw new InvalidDataException("Missing rental additional charges snapshot.");
        db.Entry(rental).Property(r => r.RowVersion).OriginalValue = rowVersion;
        rental.Total = RentalDiscounts.ServiceTotal(quote, charges, normalized);
        rental.DiscountsTotal = RentalDiscounts.Total(normalized);
        rental.DiscountsJson = JsonSerializer.Serialize(normalized);
        rental.UpdatedAtUtc = DateTime.UtcNow;
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException exception) { throw new CatalogValidationException(RentalManagementText.Get("RecordChanged"), exception); }
    }

    public async Task ChangeStatusAsync(Guid id, string status, byte[] rowVersion, CancellationToken ct = default)
    {
        if (status is not (RentalStatuses.Completed or RentalStatuses.Cancelled)) throw Error("StatusInvalid");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        var vehicleId = await db.RentalServices.AsNoTracking().Where(r => r.Id == id).Select(r => (Guid?)r.VehicleId).SingleOrDefaultAsync(ct)
            ?? throw Error("RentalNotFound");
        await RentalVehicleLock.AcquireAsync(db, vehicleId, ct);
        var rental = await db.RentalServices.SingleAsync(r => r.Id == id, ct);
        if (rental.VehicleId != vehicleId) throw Error("RecordChanged");
        if (rental.Status == status) { await transaction.CommitAsync(ct); return; }
        if (rental.Status != RentalStatuses.Confirmed) throw Error("RentalStateTransitionInvalid");
        if (rowVersion is not { Length: > 0 }) throw Error("RecordChanged");
        db.Entry(rental).Property(r => r.RowVersion).OriginalValue = rowVersion;
        rental.Status = status;
        rental.UpdatedAtUtc = DateTime.UtcNow;
        try { await db.SaveChangesAsync(ct); await transaction.CommitAsync(ct); }
        catch (DbUpdateConcurrencyException exception) { throw new CatalogValidationException(RentalManagementText.Get("RecordChanged"), exception); }
    }

    private static async Task<ReservationQuote> BuildQuoteAsync(RentalsDbContext db, ReservationSelection selection, long? reservationId, CancellationToken ct)
    {
        if (reservationId is not { } id)
            return (await ReservationService.BuildQuoteAsync(db, ReservationService.NormalizeSelection(selection), ct, requirePublished: false)).Quote;
        var reservation = await db.Reservations.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id, ct)
            ?? throw Error("ReservationNotFound");
        if (reservation.Status is not (ReservationStatuses.Registered or ReservationStatuses.Reviewed)
            || await db.RentalServices.AnyAsync(r => r.ReservationId == id, ct))
            throw Error("ReservationNotConvertible");
        if (!await db.Vehicles.AnyAsync(v => v.Id == reservation.VehicleId, ct)) throw Error("VehicleNotFound");
        var quote = ReservationSnapshots.Quote(reservation);
        if (ReservationRentalConversion.GetDateErrorMessage(quote) is { } dateError)
            throw new CatalogValidationException(dateError);
        if (quote.DepositUsd is not > 0 || quote.MinimumRentalDays is null) throw Error("HistoricalConditionsMissing");
        return quote;
    }

    private static async Task<ReservationQuote> BuildEditQuoteAsync(RentalsDbContext db, RentalServiceRecord rental,
        ReservationSelection selection, CancellationToken ct)
    {
        var original = JsonSerializer.Deserialize<ReservationQuote>(rental.QuoteSnapshotJson)
            ?? throw new InvalidDataException("Missing rental quote snapshot.");
        var normalized = ReservationService.NormalizeSelection(selection);
        var originalPickup = DateOnly.FromDateTime(original.PickupAt);
        RentalEditing.ValidateDates(originalPickup, normalized.PickupDate, normalized.ReturnDate);
        if (!RentalEditing.UsesStoredPricing(original, normalized))
            return (await ReservationService.BuildQuoteAsync(db, normalized, ct, requirePublished: false,
                retainedPickupDate: originalPickup)).Quote;

        var quote = RentalEditing.WithDates(original, normalized);
        var pickupChanged = !SamePlace(original.PickupPlaceCode, original.PickupLocationAddress,
            normalized.PickupPlaceCode, normalized.PickupAddress);
        var returnChanged = !SamePlace(original.ReturnPlaceCode, original.ReturnLocationAddress,
            normalized.ReturnPlaceCode, normalized.ReturnAddress);
        if (!pickupChanged && !returnChanged) return quote;
        var local = pickupChanged && normalized.PickupPlaceCode == ReservationPlaces.LocalCode
                || returnChanged && normalized.ReturnPlaceCode == ReservationPlaces.LocalCode
            ? await db.Locations.AsNoTracking().OrderByDescending(l => l.IsPrimary).ThenBy(l => l.Name).FirstOrDefaultAsync(ct)
            : null;
        if (pickupChanged)
        {
            var place = ReservationPlaces.Find(normalized.PickupPlaceCode)
                ?? throw new CatalogValidationException(ReservationMessageText.Get("PickupPlaceInvalid"));
            var snapshot = ReservationService.PlaceSnapshot(place, local, normalized.PickupAddress);
            quote = quote with { PickupPlaceCode = place.Code, PickupLocationId = snapshot.Id,
                PickupLocationName = snapshot.Name, PickupLocationAddress = snapshot.Address };
        }
        if (returnChanged)
        {
            var place = ReservationPlaces.Find(normalized.ReturnPlaceCode)
                ?? throw new CatalogValidationException(ReservationMessageText.Get("ReturnPlaceInvalid"));
            var snapshot = ReservationService.PlaceSnapshot(place, local, normalized.ReturnAddress);
            quote = quote with { ReturnPlaceCode = place.Code, ReturnLocationId = snapshot.Id,
                ReturnLocationName = snapshot.Name, ReturnLocationAddress = snapshot.Address };
        }
        return quote;
    }

    private static bool SamePlace(string originalCode, string originalAddress, string code, string address) =>
        string.Equals(originalCode, code, StringComparison.OrdinalIgnoreCase)
        && (code == ReservationPlaces.LocalCode || originalAddress == address);

    private static bool SameDatesAndVehicle(RentalServiceRecord rental, ReservationQuote quote) =>
        rental.VehicleId == quote.VehicleId && rental.PickupAt == quote.PickupAt && rental.ReturnAt == quote.ReturnAt;

    private static async Task UpdateCustomerSnapshotAsync(RentalsDbContext db, RentalServiceRecord rental,
        RentalSubmission submission, ReservationQuote quote, CancellationToken ct)
    {
        if (rental.CustomerId == submission.CustomerId && !submission.RefreshCustomerSnapshot)
        {
            var snapshot = JsonSerializer.Deserialize<RentalCustomerSnapshot>(rental.CustomerSnapshotJson)
                ?? throw new InvalidDataException("Missing rental customer snapshot.");
            var documents = JsonSerializer.Deserialize<RentalDocumentSnapshot[]>(rental.DocumentsSnapshotJson) ?? [];
            var error = CustomerRentalReadiness.GetErrorMessage(RentalEditing.CustomerEditor(snapshot),
                documents.Any(d => d.Kind == CustomerDocumentKind.LicenseFront), DateOnly.FromDateTime(quote.ReturnAt));
            if (error is not null) throw new CatalogValidationException(error);
            return;
        }
        var customer = await db.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == submission.CustomerId, ct)
            ?? throw Error("CustomerNotFound");
        var currentDocuments = await db.CustomerDocuments.AsNoTracking().Where(d => d.CustomerId == customer.Id)
            .OrderByDescending(d => d.UploadedAtUtc).ThenByDescending(d => d.Id).ToListAsync(ct);
        ValidateCustomer(customer, quote, currentDocuments);
        rental.CustomerId = customer.Id;
        rental.CustomerName = ReservationSnapshots.CustomerName(customer.FirstName, customer.LastName);
        rental.CustomerSnapshotJson = JsonSerializer.Serialize(RentalRecordMapping.CustomerSnapshot(customer));
        rental.DocumentsSnapshotJson = JsonSerializer.Serialize(currentDocuments.GroupBy(d => d.Kind).Select(g => g.First())
            .Select(d => new RentalDocumentSnapshot(d.Id, d.Kind, d.UploadedAtUtc)));
    }

    private static RentalSubmission NormalizeSubmission(RentalSubmission submission)
    {
        ArgumentNullException.ThrowIfNull(submission);
        ArgumentNullException.ThrowIfNull(submission.Selection);
        var notes = submission.Notes?.Trim() ?? string.Empty;
        if (notes.Length > 2000 || notes.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t')))
            throw Error("NotesInvalid");
        RentalVehicleCondition.Validate(submission.HandoverOdometerKm, submission.HandoverFuelPercent);
        return submission with { Notes = notes };
    }

    private static void ValidateExpectedQuote(ReservationQuote quote, RentalSubmission submission)
    {
        if (quote.UnitPrice != submission.ExpectedUnitPrice || quote.Total != submission.ExpectedTotal
            || quote.DepositUsd != submission.ExpectedDepositUsd || quote.InsuranceIncluded != submission.ExpectedInsuranceIncluded)
            throw Error("QuoteChanged");
    }

    private static void EnsureEditable(RentalServiceRecord rental)
    {
        if (!RentalEditing.CanEdit(rental.Status)) throw Error("RentalEditNotAllowed");
    }

    private static Task CheckAvailabilityAsync(RentalsDbContext db, ReservationQuote quote, CancellationToken ct) =>
        VehicleAvailabilityQueries.EnsureAvailableAsync(db, quote.VehicleId, quote.PickupAt, quote.ReturnAt, ct);

    private static async Task<VehicleUnit> GetSelectedUnitAsync(RentalsDbContext db, Guid? unitId,
        ReservationQuote quote, CancellationToken ct, Guid? excludedRentalId = null, bool requireAvailable = true)
    {
        await EnsureUnitRegistrationAsync(db, quote.VehicleId, ct);
        if (unitId is not { } id || id == Guid.Empty)
            throw new CatalogValidationException(VehiclePlateText.Get("UnitRequired"));
        var unit = await db.VehicleUnits.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id
            && u.VehicleId == quote.VehicleId && u.IsActive, ct);
        if (unit is null || requireAvailable && await db.RentalServices.AnyAsync(r => r.Id != excludedRentalId && r.VehicleUnitId == id
                && r.Status == RentalStatuses.Confirmed && r.PickupAt < quote.ReturnAt && r.ReturnAt > quote.PickupAt, ct))
            throw new CatalogValidationException(VehiclePlateText.Get("UnitUnavailable"));
        return unit;
    }

    private static async Task EnsureUnitRegistrationAsync(RentalsDbContext db, Guid vehicleId, CancellationToken ct)
    {
        var registration = await db.Vehicles.AsNoTracking().Where(vehicle => vehicle.Id == vehicleId)
            .Select(vehicle => new
            {
                vehicle.Quantity,
                RegisteredUnits = db.VehicleUnits.Count(unit => unit.VehicleId == vehicle.Id && unit.IsActive)
            }).SingleOrDefaultAsync(ct) ?? throw Error("VehicleNotFound");
        if (registration.RegisteredUnits != registration.Quantity)
            throw new CatalogValidationException(VehiclePlateText.Get("UnitsIncomplete"));
    }

    private static void ValidateCustomer(Customer customer, ReservationQuote quote, IReadOnlyList<CustomerDocument> documents)
    {
        var errorMessage = CustomerRentalReadiness.GetErrorMessage(CustomerService.ToEditor(customer),
            documents.Any(d => d.Kind == CustomerDocumentKind.LicenseFront), DateOnly.FromDateTime(quote.ReturnAt));
        if (errorMessage is not null) throw new CatalogValidationException(errorMessage);
    }

    private static string Fingerprint(RentalSubmission submission)
    {
        if (submission.Discounts is { Count: > 0 } || submission.HandoverOdometerKm.HasValue || submission.HandoverFuelPercent.HasValue)
            return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(submission)));
        // Preserve fingerprints made before optional handover readings were introduced.
        if (submission.VehicleUnitId.HasValue)
            return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
            {
                submission.SubmissionId, submission.CustomerId, submission.ReservationId, submission.Selection,
                submission.ExpectedUnitPrice, submission.ExpectedTotal, submission.ExpectedDepositUsd,
                submission.ExpectedInsuranceIncluded, submission.Notes, submission.AdditionalCharges, submission.VehicleUnitId
            })));
        // An empty list has the same meaning and ordered JSON fingerprint as the original contract.
        var payload = submission.AdditionalCharges is null or { Count: 0 }
            ? JsonSerializer.SerializeToUtf8Bytes(new
            {
                submission.SubmissionId, submission.CustomerId, submission.ReservationId, submission.Selection,
                submission.ExpectedUnitPrice, submission.ExpectedTotal, submission.ExpectedDepositUsd,
                submission.ExpectedInsuranceIncluded, submission.Notes
            })
            : JsonSerializer.SerializeToUtf8Bytes(new
            {
                submission.SubmissionId, submission.CustomerId, submission.ReservationId, submission.Selection,
                submission.ExpectedUnitPrice, submission.ExpectedTotal, submission.ExpectedDepositUsd,
                submission.ExpectedInsuranceIncluded, submission.Notes, submission.AdditionalCharges
            });
        return Convert.ToHexString(SHA256.HashData(payload));
    }

    private static CatalogValidationException Error(string key) => new(RentalManagementText.Get(key));
}
