using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using LRentACar.Core;

namespace VisualPreview;

// Disconnected visual adapter. Every identity, document and rental here is synthetic process memory.
internal sealed class PreviewRentalManagement : ICustomerService, IAdminRentalService, ICustomerDocumentService
{
    private readonly PreviewReservationService _reservations;
    private readonly object _sync = new();
    private readonly Dictionary<Guid, CustomerEditor> _customers = [];
    private readonly Dictionary<Guid, (CustomerDocument Document, byte[] Content)> _documents = [];
    private readonly Dictionary<Guid, RentalDetail> _rentals = [];
    private readonly Dictionary<Guid, (string Fingerprint, Guid Id)> _submissions = [];
    private long _version = 1;
    public long MaximumFileSizeBytes => 8 * 1024 * 1024;
    private static readonly byte[] PreviewPng = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+/6S8AAAAASUVORK5CYII=");

    public PreviewRentalManagement(PreviewReservationService reservations)
    {
        _reservations = reservations;
        var complete = new CustomerEditor
        {
            Id = Guid.Parse("11111111-1111-4111-8111-111111111111"), FirstName = "VISTA PREVIA", LastName = "Expediente completo",
            Email = "cliente-completo@example.invalid", MobilePhone = "+12025550123",
            Address = "Dirección simulada; sin datos reales", City = "Ciudad simulada",
            IdentityDocumentType = "NationalId", IdentityDocumentNumber = "PREVIEW-ID-0001",
            LicenseNumber = "PREVIEW-LIC-0001", LicenseCountry = "Nicaragua",
            LicenseExpiresOn = BusinessCalendar.Today.AddYears(2), BirthDate = BusinessCalendar.Today.AddYears(-30),
            EmergencyContactName = "Contacto simulado", EmergencyContactPhone = "+12025550123",
            Notes = "VISTA PREVIA: persona ficticia, expediente completo exclusivamente para revisar la interfaz.", RowVersion = Version()
        };
        var incomplete = new CustomerEditor
        {
            Id = Guid.Parse("22222222-2222-4222-8222-222222222222"), FirstName = "VISTA PREVIA", LastName = "Expediente pendiente",
            MobilePhone = "+12025550123", Notes = "VISTA PREVIA: persona ficticia sin identidad, dirección ni licencia; permite revisar validaciones.",
            RowVersion = Version()
        };
        _customers.Add(complete.Id, complete);
        _customers.Add(incomplete.Id, incomplete);
        var license = new CustomerDocument
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa"), CustomerId = complete.Id,
            Kind = CustomerDocumentKind.LicenseFront, ContentType = "image/png", Length = PreviewPng.Length,
            UploadedAtUtc = DateTimeOffset.UtcNow
        };
        license.StorageKey = $"{license.Id:N}.png";
        _documents.Add(license.Id, (license, PreviewPng.ToArray()));
    }

    public Task<CustomerListPage> GetCustomersAsync(CustomerListFilter? filter = null, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var search = Search(filter?.Search);
        lock (_sync)
        {
            var rows = _customers.Values.Where(customer => search.Length == 0 ||
                $"{customer.FirstName} {customer.LastName} {customer.MobilePhone} {customer.IdentityDocumentNumber} {customer.LicenseNumber}"
                    .Contains(search, StringComparison.OrdinalIgnoreCase)).OrderBy(c => c.LastName).ThenBy(c => c.FirstName).ToArray();
            var page = Page(filter?.Page ?? 1, rows.Length, CustomerListFilter.ResultsPerPage);
            var items = rows.Skip((page - 1) * CustomerListFilter.ResultsPerPage).Take(CustomerListFilter.ResultsPerPage)
                .Select(c => new CustomerListItem(c.Id, $"{c.FirstName} {c.LastName}", c.MobilePhone,
                    c.IdentityDocumentNumber, c.LicenseNumber, c.City)).ToArray();
            return Task.FromResult(new CustomerListPage(items, rows.Length, page, CustomerListFilter.ResultsPerPage));
        }
    }

    public Task<CustomerDetail?> GetCustomerAsync(Guid id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (!_customers.TryGetValue(id, out var customer)) return Task.FromResult<CustomerDetail?>(null);
            return Task.FromResult<CustomerDetail?>(new CustomerDetail(Clone(customer),
                _documents.Values.Where(item => item.Document.CustomerId == id).OrderByDescending(item => item.Document.UploadedAtUtc)
                    .Select(item => Clone(item.Document)).ToArray(),
                _rentals.Values.Where(rental => rental.CustomerId == id).Select(ListItem).ToArray()));
        }
    }

    public Task<Guid?> FindReservationCustomerAsync(ReservationCustomer customer, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(customer.FirstName) || string.IsNullOrWhiteSpace(customer.LastName)
            || string.IsNullOrWhiteSpace(customer.MobilePhone)) return Task.FromResult<Guid?>(null);
        var parts = PhoneNumbers.Split(customer.MobilePhone);
        var phone = PhoneNumbers.Compose(parts.Country, parts.NationalNumber);
        lock (_sync)
        {
            var matches = _customers.Values.Where(candidate =>
            {
                var candidateParts = PhoneNumbers.Split(candidate.MobilePhone);
                return string.Equals(candidate.FirstName.Trim(), customer.FirstName.Trim(), StringComparison.OrdinalIgnoreCase)
                    && string.Equals(candidate.LastName.Trim(), customer.LastName.Trim(), StringComparison.OrdinalIgnoreCase)
                    && PhoneNumbers.Compose(candidateParts.Country, candidateParts.NationalNumber) == phone;
            }).Take(2).ToArray();
            return Task.FromResult<Guid?>(matches.Length == 1 ? matches[0].Id : null);
        }
    }

    public Task<Guid> SaveCustomerAsync(CustomerEditor customer, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(customer, new ValidationContext(customer), errors, true))
            throw new CatalogValidationException(errors[0].ErrorMessage ?? RentalManagementText.Required);
        lock (_sync)
        {
            if (customer.Id != Guid.Empty && _customers.TryGetValue(customer.Id, out var previous)
                && !previous.RowVersion.SequenceEqual(customer.RowVersion)) throw Error("RecordChanged");
            if (!string.IsNullOrWhiteSpace(customer.IdentityDocumentNumber) && _customers.Values.Any(c => c.Id != customer.Id
                && c.IdentityDocumentType == customer.IdentityDocumentType
                && c.IdentityDocumentNumber.Equals(customer.IdentityDocumentNumber.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new CatalogValidationException("VISTA PREVIA: ya existe un cliente simulado con este documento.");
            var saved = Clone(customer);
            if (saved.Id == Guid.Empty) saved.Id = Guid.NewGuid();
            saved.RowVersion = Version();
            _customers[saved.Id] = saved;
            customer.Id = saved.Id;
            customer.RowVersion = saved.RowVersion.ToArray();
            return Task.FromResult(saved.Id);
        }
    }

    public Task<RentalListPage> GetRentalsAsync(RentalListFilter? filter = null, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var search = Search(filter?.Search);
        if (!string.IsNullOrWhiteSpace(filter?.Status) && !RentalStatuses.IsValid(filter.Status)) throw Error("StatusInvalid");
        lock (_sync)
        {
            var rows = _rentals.Values.Where(rental => (string.IsNullOrWhiteSpace(filter?.Status) || rental.Status == filter.Status)
                && (search.Length == 0 || $"{rental.Number} {rental.Customer.FirstName} {rental.Customer.LastName} {rental.Quote.VehicleName}"
                    .Contains(search, StringComparison.OrdinalIgnoreCase))).OrderByDescending(rental => rental.CreatedAtUtc).ToArray();
            var page = Page(filter?.Page ?? 1, rows.Length, RentalListFilter.ResultsPerPage);
            return Task.FromResult(new RentalListPage(rows.Skip((page - 1) * RentalListFilter.ResultsPerPage)
                .Take(RentalListFilter.ResultsPerPage).Select(ListItem).ToArray(), rows.Length, page, RentalListFilter.ResultsPerPage));
        }
    }

    public Task<RentalDetail?> GetRentalAsync(Guid id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (_sync) return Task.FromResult<RentalDetail?>(_rentals.TryGetValue(id, out var rental)
            ? rental with { RowVersion = rental.RowVersion.ToArray() } : null);
    }

    public async Task<ReservationQuote> GetQuoteAsync(ReservationSelection selection, long? reservationId = null, CancellationToken ct = default)
    {
        ReservationQuote quote;
        if (reservationId is { } id)
        {
            var request = await _reservations.GetReservationAsync(id, ct) ?? throw Error("ReservationNotFound");
            if (request.Status is not (ReservationStatuses.Registered or ReservationStatuses.Reviewed)) throw Error("ReservationNotConvertible");
            quote = request.Quote;
            if (quote.DepositUsd is not > 0 || quote.MinimumRentalDays is null) throw Error("HistoricalConditionsMissing");
        }
        else quote = await _reservations.QuoteAsync(selection, ct);
        lock (_sync) CheckAvailability(quote);
        return quote;
    }

    public async Task<Guid> CreateRentalAsync(RentalSubmission submission, CancellationToken ct = default)
    {
        var fingerprint = JsonSerializer.Serialize(submission);
        lock (_sync)
            if (_submissions.TryGetValue(submission.SubmissionId, out var previous))
                return previous.Fingerprint == fingerprint ? previous.Id : throw Error("SubmissionChanged");
        var quote = await GetQuoteAsync(submission.Selection, submission.ReservationId, ct);
        var additionalCharges = RentalAdditionalCharges.Validate(submission.AdditionalCharges);
        _ = RentalAdditionalCharges.ServiceTotal(quote, additionalCharges);
        if (quote.UnitPrice != submission.ExpectedUnitPrice || quote.Total != submission.ExpectedTotal
            || quote.DepositUsd != submission.ExpectedDepositUsd || quote.InsuranceIncluded != submission.ExpectedInsuranceIncluded)
            throw Error("QuoteChanged");
        lock (_sync)
        {
            CheckAvailability(quote);
            if (!_customers.TryGetValue(submission.CustomerId, out var customer)) throw Error("CustomerNotFound");
            var required = new[] { customer.FirstName, customer.LastName, customer.MobilePhone, customer.IdentityDocumentNumber,
                customer.LicenseNumber, customer.LicenseCountry, customer.Address, customer.City };
            if (required.Any(string.IsNullOrWhiteSpace) || customer.LicenseExpiresOn is null) throw Error("CustomerIncomplete");
            if (customer.LicenseExpiresOn < DateOnly.FromDateTime(quote.ReturnAt)) throw Error("LicenseExpiresBeforeReturn");
            var documents = _documents.Values.Where(item => item.Document.CustomerId == customer.Id)
                .Select(item => item.Document).OrderByDescending(document => document.UploadedAtUtc).GroupBy(document => document.Kind)
                .Select(group => group.First()).ToArray();
            if (!documents.Any(document => document.Kind == CustomerDocumentKind.LicenseFront)) throw Error("LicensePhotoRequired");
            var now = DateTime.UtcNow;
            var id = Guid.NewGuid();
            if (submission.ReservationId is { } requestId) _reservations.MarkContracted(requestId, id);
            var snapshot = new RentalCustomerSnapshot(customer.FirstName, customer.LastName, customer.Email, customer.MobilePhone,
                customer.Address, customer.City, customer.IdentityDocumentType, customer.IdentityDocumentNumber,
                customer.LicenseNumber, customer.LicenseCountry, customer.LicenseExpiresOn, customer.BirthDate,
                customer.EmergencyContactName, customer.EmergencyContactPhone);
            var rental = new RentalDetail(id, $"PREVIEW-CT-{_rentals.Count + 1:D4}", RentalStatuses.Confirmed, now, now,
                submission.ReservationId, customer.Id, quote, snapshot, documents.Select(document =>
                    new RentalDocumentSnapshot(document.Id, document.Kind, document.UploadedAtUtc)).ToArray(), submission.Notes, Version(),
                additionalCharges);
            _rentals.Add(id, rental);
            _submissions.Add(submission.SubmissionId, (fingerprint, id));
            return id;
        }
    }

    public Task UpdateAdditionalChargesAsync(Guid id, IReadOnlyList<RentalAdditionalCharge> charges,
        byte[] rowVersion, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (_sync)
        {
            if (!_rentals.TryGetValue(id, out var rental)) throw Error("RentalNotFound");
            if (rental.Status is not (RentalStatuses.Confirmed or RentalStatuses.Completed)) throw Error("ChargesUpdateNotAllowed");
            if (!rental.RowVersion.SequenceEqual(rowVersion)) throw Error("RecordChanged");
            var normalized = RentalAdditionalCharges.Validate(charges);
            _ = RentalAdditionalCharges.ServiceTotal(rental.Quote, normalized);
            _rentals[id] = rental with
            {
                AdditionalCharges = Array.AsReadOnly(normalized.ToArray()),
                UpdatedAtUtc = DateTime.UtcNow,
                RowVersion = Version()
            };
        }
        return Task.CompletedTask;
    }

    public Task ChangeStatusAsync(Guid id, string status, byte[] rowVersion, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (status is not (RentalStatuses.Completed or RentalStatuses.Cancelled)) throw Error("StatusInvalid");
        lock (_sync)
        {
            if (!_rentals.TryGetValue(id, out var rental)) throw Error("RentalNotFound");
            if (rental.Status == status) return Task.CompletedTask;
            if (rental.Status != RentalStatuses.Confirmed) throw Error("RentalStateTransitionInvalid");
            if (!rental.RowVersion.SequenceEqual(rowVersion)) throw Error("RecordChanged");
            _rentals[id] = rental with { Status = status, UpdatedAtUtc = DateTime.UtcNow, RowVersion = Version() };
        }
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<CustomerDocumentInfo>> ListAsync(Guid customerId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (_sync) return Task.FromResult<IReadOnlyList<CustomerDocumentInfo>>(_documents.Values
            .Where(item => item.Document.CustomerId == customerId).OrderByDescending(item => item.Document.UploadedAtUtc)
            .Select(item => Info(item.Document)).ToArray());
    }

    public async Task<CustomerDocumentInfo> UploadAsync(Guid customerId, CustomerDocumentKind kind, Stream content,
        string contentType, long length, CancellationToken ct = default)
    {
        if (length <= 0 || length > MaximumFileSizeBytes || contentType is not ("image/jpeg" or "image/png") || !Enum.IsDefined(kind))
            throw new CatalogValidationException("VISTA PREVIA: utiliza una fotografía JPG/PNG de hasta 8 MB.");
        using var memory = new MemoryStream();
        var buffer = new byte[81920];
        int read;
        while ((read = await content.ReadAsync(buffer, ct)) > 0)
        {
            if (memory.Length + read > MaximumFileSizeBytes) throw new CatalogValidationException("VISTA PREVIA: máximo 8 MB por archivo.");
            await memory.WriteAsync(buffer.AsMemory(0, read), ct);
        }
        var bytes = memory.ToArray();
        if (bytes.Length != length) throw new CatalogValidationException("VISTA PREVIA: el tamaño del archivo no coincide.");
        lock (_sync)
        {
            if (!_customers.ContainsKey(customerId)) throw Error("CustomerNotFound");
            var document = new CustomerDocument
            {
                CustomerId = customerId, Kind = kind, ContentType = contentType, Length = bytes.Length, UploadedAtUtc = DateTimeOffset.UtcNow
            };
            document.StorageKey = $"{document.Id:N}{(contentType == "image/png" ? ".png" : ".jpg")}";
            _documents.Add(document.Id, (document, bytes));
            return Info(document);
        }
    }

    public Task<CustomerDocumentFile?> OpenReadAsync(Guid documentId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        lock (_sync) return Task.FromResult<CustomerDocumentFile?>(_documents.TryGetValue(documentId, out var item)
            ? new CustomerDocumentFile(new MemoryStream(item.Content, writable: false), item.Document.ContentType,
                $"VISTA-PREVIA-{item.Document.Id:N}{(item.Document.ContentType == "image/png" ? ".png" : ".jpg")}", item.Document.Length) : null);
    }

    public object Snapshot()
    {
        lock (_sync) return new { SimulationOnly = true, Storage = "process-memory", Customers = _customers.Count, Documents = _documents.Count,
            Rentals = _rentals.Values.Select(rental => new { rental.Id, rental.Number, rental.Status, rental.ReservationId,
                rental.Quote.Currency, RentalSubtotal = rental.Quote.Total, rental.AdditionalCharges,
                rental.AdditionalChargesTotal, rental.ServiceTotal, rental.PaymentTotals }).ToArray() };
    }

    private void CheckAvailability(ReservationQuote quote)
    {
        if (_rentals.Values.Any(rental => rental.Status == RentalStatuses.Confirmed && rental.Quote.VehicleId == quote.VehicleId
            && rental.Quote.PickupAt < quote.ReturnAt && rental.Quote.ReturnAt > quote.PickupAt)) throw Error("VehicleUnavailable");
    }
    private byte[] Version() => BitConverter.GetBytes(_version++);
    private static T Clone<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value))!;
    private static int Page(int page, int count, int size) => Math.Clamp(page, 1, count == 0 ? 1 : (count - 1) / size + 1);
    private static string Search(string? value)
    {
        var search = value?.Trim() ?? string.Empty;
        return search.Length <= 120 ? search : throw Error("SearchTooLong");
    }
    private static CatalogValidationException Error(string key) => new(RentalManagementText.Get(key));
    private static CustomerDocumentInfo Info(CustomerDocument document) =>
        new(document.Id, document.CustomerId, document.Kind, document.ContentType, document.Length, document.UploadedAtUtc);
    private static RentalListItem ListItem(RentalDetail rental) => new(rental.Id, rental.Number, rental.Status, rental.CreatedAtUtc,
        $"{rental.Customer.FirstName} {rental.Customer.LastName}", rental.Quote.VehicleName, DateOnly.FromDateTime(rental.Quote.PickupAt),
        DateOnly.FromDateTime(rental.Quote.ReturnAt), rental.Quote.Currency, rental.ServiceTotal, rental.ReservationId);
}
