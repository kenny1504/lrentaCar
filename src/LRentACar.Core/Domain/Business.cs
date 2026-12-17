using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LRentACar.Core;

public sealed class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Escribe el nombre de la categoría."), StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string Slug { get; set; } = string.Empty;

    [Range(0, 100000)]
    public int SortOrder { get; set; }
}

public sealed class BusinessSettings : IValidatableObject
{
    public int Id { get; set; } = 1;

    [Required(ErrorMessage = "Escribe el nombre del negocio."), StringLength(120)]
    public string Name { get; set; } = "L Rent A Car";

    [StringLength(220)]
    public string Tagline { get; set; } = string.Empty;

    [StringLength(6000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [StringLength(40)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(40)]
    public string WhatsAppNumber { get; set; } = string.Empty;

    [StringLength(500)]
    public string OpeningHours { get; set; } = string.Empty;

    [StringLength(2048)]
    public string LogoPath { get; set; } = string.Empty;

    public bool UsdEnabled { get; set; } = true;
    public bool NioEnabled { get; set; } = true;
    public bool DailyRentalEnabled { get; set; } = true;
    public bool HourlyRentalEnabled { get; set; } = true;
    public bool InsuranceIncluded { get; set; } = true;

    [Range(1, 365, ErrorMessageResourceType = typeof(RentalPolicyText), ErrorMessageResourceName = nameof(RentalPolicyText.MinimumRange))]
    public int MinimumRentalDays { get; set; } = 2;

    [Range(0, 1000, ErrorMessageResourceType = typeof(RentalPolicyText), ErrorMessageResourceName = nameof(RentalPolicyText.YearsInBusinessRange))]
    public int YearsInBusiness { get; set; } = 13;

    [Range(1, 9999, ErrorMessageResourceType = typeof(RentalPolicyText), ErrorMessageResourceName = nameof(RentalPolicyText.ReferenceYearRange))]
    public int YearsInBusinessReferenceYear { get; set; } = BusinessCalendar.CurrentYear;

    [NotMapped]
    public int CurrentYearsInBusiness => GetYearsInBusiness(BusinessCalendar.CurrentYear);

    public int GetYearsInBusiness(int year) => YearsInBusiness + Math.Max(0, year - YearsInBusinessReferenceYear);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!UsdEnabled && !NioEnabled)
            yield return new ValidationResult("Habilita al menos una moneda.", [nameof(UsdEnabled), nameof(NioEnabled)]);
        if (!DailyRentalEnabled && !HourlyRentalEnabled)
            yield return new ValidationResult("Habilita al menos una modalidad de renta.", [nameof(DailyRentalEnabled), nameof(HourlyRentalEnabled)]);
        if (!string.IsNullOrWhiteSpace(Email) && !new EmailAddressAttribute().IsValid(Email))
            yield return new ValidationResult("Escribe un correo válido.", [nameof(Email)]);
    }
}

public sealed class Location
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Escribe el nombre de la ubicación."), StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe la dirección."), StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [StringLength(2048)]
    public string MapUrl { get; set; } = string.Empty;

    [StringLength(40)]
    public string Phone { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }
}

public sealed class SocialLink
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Escribe el nombre de la red social."), StringLength(60)]
    public string Platform { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe el enlace de la red social."), StringLength(2048)]
    public string Url { get; set; } = string.Empty;

    [Range(0, 100000)]
    public int SortOrder { get; set; }
}

public sealed class AdminUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
