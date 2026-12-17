using System.ComponentModel.DataAnnotations;

namespace LRentACar.Core;

public sealed class ExplorePlace
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.Required))]
    [StringLength(160, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    [Display(Name = nameof(ExploreValidationText.Title), ResourceType = typeof(ExploreValidationText))]
    public string Title { get; set; } = string.Empty;

    [StringLength(160, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string TitleEn { get; set; } = string.Empty;

    [StringLength(180, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.Required))]
    [StringLength(160, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    [Display(Name = nameof(ExploreValidationText.Region), ResourceType = typeof(ExploreValidationText))]
    public string Region { get; set; } = string.Empty;

    [StringLength(160, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string RegionEn { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.Required))]
    [StringLength(600, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    [Display(Name = nameof(ExploreValidationText.Summary), ResourceType = typeof(ExploreValidationText))]
    public string Summary { get; set; } = string.Empty;

    [StringLength(600, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string SummaryEn { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.Required))]
    [StringLength(30000, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    [Display(Name = nameof(ExploreValidationText.Body), ResourceType = typeof(ExploreValidationText))]
    public string Body { get; set; } = string.Empty;

    [StringLength(30000, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string BodyEn { get; set; } = string.Empty;

    // Plain text: one activity per line, never executable markup.
    [Required(ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.Required))]
    [StringLength(6000, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    [Display(Name = nameof(ExploreValidationText.Activities), ResourceType = typeof(ExploreValidationText))]
    public string Activities { get; set; } = string.Empty;

    [StringLength(6000, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string ActivitiesEn { get; set; } = string.Empty;

    [StringLength(2048, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string ContentSourceUrl { get; set; } = string.Empty;

    public bool IsPublished { get; set; }

    [Range(0, 100000, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.OrderRange))]
    [Display(Name = nameof(ExploreValidationText.SortOrder), ResourceType = typeof(ExploreValidationText))]
    public int SortOrder { get; set; }

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public List<ExplorePhoto> Photos { get; set; } = [];
}

public sealed class ExplorePhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlaceId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.Required))]
    [StringLength(2048, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string Path { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.Required))]
    [StringLength(250, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    [Display(Name = nameof(ExploreValidationText.AltText), ResourceType = typeof(ExploreValidationText))]
    public string AltText { get; set; } = string.Empty;

    [StringLength(250, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string AltTextEn { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string Attribution { get; set; } = string.Empty;

    [StringLength(2048, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string SourceUrl { get; set; } = string.Empty;

    [StringLength(160, ErrorMessageResourceType = typeof(ExploreValidationText), ErrorMessageResourceName = nameof(ExploreValidationText.MaximumLength))]
    public string License { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

public static class ExploreLimits
{
    public const int MinimumPublishedPhotos = 3;
    public const int MaximumPhotos = 12;
}
