using System.ComponentModel.DataAnnotations;
using LRentACar.Core;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class CustomerService(IDbContextFactory<RentalsDbContext> contextFactory) : ICustomerService
{
    public async Task<CustomerListPage> GetCustomersAsync(CustomerListFilter? filter = null, CancellationToken ct = default)
    {
        filter ??= new CustomerListFilter();
        var search = RentalRecordMapping.Search(filter.Search);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var query = db.Customers.AsNoTracking();
        if (search.Length > 0)
            query = query.Where(c => (c.FirstName + " " + c.LastName).Contains(search) || c.MobilePhone.Contains(search)
                || c.IdentityDocumentNumber.Contains(search) || c.LicenseNumber.Contains(search) || c.Email.Contains(search));
        var count = await query.CountAsync(ct);
        var page = RentalRecordMapping.Page(filter.Page, count, CustomerListFilter.ResultsPerPage);
        var items = await query.OrderBy(c => c.FirstName).ThenBy(c => c.LastName).ThenBy(c => c.Id)
            .Skip((page - 1) * CustomerListFilter.ResultsPerPage).Take(CustomerListFilter.ResultsPerPage)
            .Select(c => new CustomerListItem(c.Id, c.FirstName + " " + c.LastName, c.MobilePhone,
                c.IdentityDocumentNumber, c.LicenseNumber, c.City)).ToListAsync(ct);
        return new CustomerListPage(items, count, page, CustomerListFilter.ResultsPerPage);
    }

    public async Task<CustomerDetail?> GetCustomerAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var customer = await db.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, ct);
        if (customer is null) return null;
        var documents = await db.CustomerDocuments.AsNoTracking().Where(d => d.CustomerId == id)
            .OrderByDescending(d => d.UploadedAtUtc).ThenByDescending(d => d.Id).ToListAsync(ct);
        var rentals = await db.RentalServices.AsNoTracking().Where(r => r.CustomerId == id)
            .OrderByDescending(r => r.CreatedAtUtc).Take(100).ToListAsync(ct);
        return new CustomerDetail(ToEditor(customer), documents, rentals.Select(RentalRecordMapping.ListItem).ToArray());
    }

    public async Task<Guid?> FindReservationCustomerAsync(ReservationCustomer customer, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(customer);
        var firstName = Clean(customer.FirstName);
        var lastName = Clean(customer.LastName);
        var phone = NormalizePhone(customer.MobilePhone);
        if (firstName.Length == 0 || lastName.Length == 0 || phone is null) return null;
        var firstNameSearch = firstName.ToUpperInvariant();
        var lastNameSearch = lastName.ToUpperInvariant();
        var phoneParts = PhoneNumbers.Split(phone);
        var phones = new List<string> { phone, phone[1..], "00" + phone[1..] };
        if (phoneParts.Country.Code == PhoneCountries.Default.Code) phones.Add(phoneParts.NationalNumber);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        // A shared contact number is insufficient. Only one complete name and phone
        // match may be selected; ambiguous matches remain an explicit choice.
        var matches = await db.Customers.AsNoTracking()
            .Where(c => c.FirstName.Trim().ToUpper() == firstNameSearch && c.LastName.Trim().ToUpper() == lastNameSearch
                && phones.Contains(c.MobilePhone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace(".", "")))
            .Select(c => new { c.Id, c.FirstName, c.LastName, c.MobilePhone })
            .Take(2).ToListAsync(ct);
        if (matches.Count != 1) return null;
        var match = matches[0];
        return string.Equals(Clean(match.FirstName), firstName, StringComparison.OrdinalIgnoreCase)
            && string.Equals(Clean(match.LastName), lastName, StringComparison.OrdinalIgnoreCase)
            && string.Equals(NormalizePhone(match.MobilePhone), phone, StringComparison.Ordinal)
                ? match.Id : null;
    }

    public async Task<Guid> SaveCustomerAsync(CustomerEditor source, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        var editor = Normalize(source);
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(editor, new ValidationContext(editor), results, true))
            throw new CatalogValidationException(string.Join(" ", results.Select(r => r.ErrorMessage)));
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var customer = editor.Id == Guid.Empty ? new Customer { CreatedAtUtc = DateTime.UtcNow }
            : await db.Customers.SingleOrDefaultAsync(c => c.Id == editor.Id, ct)
                ?? throw new CatalogValidationException(RentalManagementText.Get("CustomerNotFound"));
        if (editor.Id == Guid.Empty) db.Customers.Add(customer);
        else
        {
            if (editor.RowVersion.Length == 0)
                throw new CatalogValidationException(RentalManagementText.Get("RecordChanged"));
            db.Entry(customer).Property(c => c.RowVersion).OriginalValue = editor.RowVersion;
        }
        Copy(editor, customer);
        customer.UpdatedAtUtc = DateTime.UtcNow;
        var normalizedNumber = new string(editor.IdentityDocumentNumber.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        customer.NormalizedIdentityDocument = normalizedNumber.Length == 0 ? null : $"{editor.IdentityDocumentType}:{normalizedNumber}";
        if (customer.NormalizedIdentityDocument is { } identity
            && await db.Customers.AnyAsync(c => c.Id != customer.Id && c.NormalizedIdentityDocument == identity, ct))
            throw new CatalogValidationException(RentalManagementText.Get("DuplicateIdentity"));
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new CatalogValidationException(RentalManagementText.Get("RecordChanged"), exception);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new CatalogValidationException(RentalManagementText.Get("DuplicateIdentity"), exception);
        }
        source.Id = customer.Id;
        source.RowVersion = customer.RowVersion;
        return customer.Id;
    }

    private static CustomerEditor Normalize(CustomerEditor source)
    {
        var customer = new CustomerEditor
        {
            Id = source.Id, RowVersion = source.RowVersion ?? [], FirstName = Clean(source.FirstName), LastName = Clean(source.LastName),
            Email = Clean(source.Email), MobilePhone = Clean(source.MobilePhone), Address = Clean(source.Address), City = Clean(source.City),
            IdentityDocumentType = Clean(source.IdentityDocumentType), IdentityDocumentNumber = Clean(source.IdentityDocumentNumber),
            LicenseNumber = Clean(source.LicenseNumber), LicenseCountry = Clean(source.LicenseCountry), LicenseExpiresOn = source.LicenseExpiresOn,
            BirthDate = source.BirthDate, EmergencyContactName = Clean(source.EmergencyContactName), EmergencyContactPhone = Clean(source.EmergencyContactPhone),
            Notes = Clean(source.Notes)
        };
        var values = new[] { customer.FirstName, customer.LastName, customer.Email, customer.MobilePhone, customer.City,
            customer.IdentityDocumentNumber, customer.LicenseNumber, customer.LicenseCountry, customer.EmergencyContactName, customer.EmergencyContactPhone };
        var multiline = new[] { customer.Address, customer.Notes };
        if (values.Any(v => v.Any(char.IsControl)) || multiline.Any(value => value.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t'))))
            throw new CatalogValidationException(RentalManagementText.Get("InvalidCharacters"));
        return customer;
    }

    internal static CustomerEditor ToEditor(Customer customer) => new()
    {
        Id = customer.Id, RowVersion = customer.RowVersion, FirstName = customer.FirstName, LastName = customer.LastName,
        Email = customer.Email, MobilePhone = customer.MobilePhone, Address = customer.Address, City = customer.City,
        IdentityDocumentType = customer.IdentityDocumentType, IdentityDocumentNumber = customer.IdentityDocumentNumber,
        LicenseNumber = customer.LicenseNumber, LicenseCountry = customer.LicenseCountry, LicenseExpiresOn = customer.LicenseExpiresOn,
        BirthDate = customer.BirthDate, EmergencyContactName = customer.EmergencyContactName, EmergencyContactPhone = customer.EmergencyContactPhone,
        Notes = customer.Notes
    };

    private static void Copy(CustomerEditor source, Customer target)
    {
        target.FirstName = source.FirstName; target.LastName = source.LastName; target.Email = source.Email;
        target.MobilePhone = source.MobilePhone; target.Address = source.Address; target.City = source.City;
        target.IdentityDocumentType = source.IdentityDocumentType; target.IdentityDocumentNumber = source.IdentityDocumentNumber;
        target.LicenseNumber = source.LicenseNumber; target.LicenseCountry = source.LicenseCountry; target.LicenseExpiresOn = source.LicenseExpiresOn;
        target.BirthDate = source.BirthDate; target.EmergencyContactName = source.EmergencyContactName;
        target.EmergencyContactPhone = source.EmergencyContactPhone; target.Notes = source.Notes;
    }

    private static string? NormalizePhone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var parts = PhoneNumbers.Split(value);
        return PhoneNumbers.IsPossible(parts.Country, parts.NationalNumber)
            ? PhoneNumbers.Compose(parts.Country, parts.NationalNumber) : null;
    }

    private static string Clean(string? value) => value?.Trim() ?? string.Empty;
}
