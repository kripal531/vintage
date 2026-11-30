using System.ComponentModel.DataAnnotations;
using Vintage.Domain.Common;
using Vintage.Domain.Entities;

namespace Vintage.Application.Dtos;

// ---------- Shared ----------
public record GalleryItemDto(int Id, string? Title, string ImageUrl, string AltText, string? Caption, string? Story,
    string? Theme, int? DestinationId, string? DestinationName, string? DestinationSlug, int? TourId, string? TourTitle,
    string? TourSlug, bool IsPublished, int SortOrder);

public record FaqDto(int Id, string Question, string Answer, string? Topic, int? DestinationId, string? DestinationName,
    bool IsPublished, int SortOrder);

// ---------- Destinations ----------
public record DestinationCardDto(int Id, string Name, string Slug, string Country, string? Region, string? Tagline,
    string Summary, string? SuggestedDuration, string? HeroImageUrl, string? HeroImageAlt, bool IsFeatured, int TourCount);

public record DestinationAdminListItemDto(int Id, string Name, string Slug, string Country, PublishStatus Status,
    bool IsFeatured, bool NeedsVerification, int SortOrder, DateTime UpdatedAt);

public class DestinationDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Country { get; set; } = "";
    public string? Region { get; set; }
    public string? Tagline { get; set; }
    public string Summary { get; set; } = "";
    public string? Overview { get; set; }
    public string? BestTimeToVisit { get; set; }
    public List<string> Highlights { get; set; } = [];
    public string? Culture { get; set; }
    public string? SuggestedDuration { get; set; }
    public string? TravelNotes { get; set; }
    public bool NeedsVerification { get; set; }
    public string? VerificationNotes { get; set; }
    public string? HeroImageUrl { get; set; }
    public string? HeroImageAlt { get; set; }
    public bool IsFeatured { get; set; }
    public int SortOrder { get; set; }
    public PublishStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<GalleryItemDto> Gallery { get; set; } = [];
    public List<FaqDto> Faqs { get; set; } = [];
    public List<TourCardDto> Tours { get; set; } = [];
}

public class DestinationUpsertDto
{
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [StringLength(140)] public string? Slug { get; set; }
    [Required, StringLength(80)] public string Country { get; set; } = "";
    [StringLength(120)] public string? Region { get; set; }
    [StringLength(200)] public string? Tagline { get; set; }
    [Required, StringLength(600)] public string Summary { get; set; } = "";
    [StringLength(20000)] public string? Overview { get; set; }
    [StringLength(4000)] public string? BestTimeToVisit { get; set; }
    public List<string>? Highlights { get; set; }
    [StringLength(20000)] public string? Culture { get; set; }
    [StringLength(120)] public string? SuggestedDuration { get; set; }
    [StringLength(20000)] public string? TravelNotes { get; set; }
    public bool NeedsVerification { get; set; } = true;
    [StringLength(600)] public string? VerificationNotes { get; set; }
    [StringLength(500)] public string? HeroImageUrl { get; set; }
    [StringLength(250)] public string? HeroImageAlt { get; set; }
    public bool IsFeatured { get; set; }
    [Range(0, 10000)] public int SortOrder { get; set; }
    public PublishStatus Status { get; set; }
}

// ---------- Tours ----------
public record CategoryDto(int Id, string Name, string Slug, string? Description, int SortOrder, int ItemCount);

public class CategoryUpsertDto
{
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [StringLength(100)] public string? Slug { get; set; }
    [StringLength(300)] public string? Description { get; set; }
    [Range(0, 10000)] public int SortOrder { get; set; }
}

public record TourCardDto(int Id, string Title, string Slug, string Summary, int DurationDays, string? Route,
    ActivityLevel ActivityLevel, decimal? PriceFrom, string? PriceCurrency, AvailabilityStatus Availability,
    string? HeroImageUrl, string? HeroImageAlt, bool IsFeatured, string? DestinationName, string? DestinationSlug,
    string? CategoryName, string? CategorySlug);

public record TourAdminListItemDto(int Id, string Title, string Slug, int DurationDays, string? DestinationName,
    string? CategoryName, PublishStatus Status, AvailabilityStatus Availability, bool IsFeatured, DateTime UpdatedAt);

public class ItineraryDayDto
{
    [Range(1, 365)] public int DayNumber { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = "";
    [StringLength(8000)] public string? Description { get; set; }
    [StringLength(120)] public string? Overnight { get; set; }
    [StringLength(120)] public string? Meals { get; set; }
}

public class TourDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Summary { get; set; } = "";
    public string? Description { get; set; }
    public int DurationDays { get; set; }
    public string? Route { get; set; }
    public List<string> Highlights { get; set; } = [];
    public List<string> Included { get; set; } = [];
    public List<string> Excluded { get; set; } = [];
    public string? AccommodationNotes { get; set; }
    public ActivityLevel ActivityLevel { get; set; }
    public decimal? PriceFrom { get; set; }
    public string? PriceCurrency { get; set; }
    public string? PriceNote { get; set; }
    public AvailabilityStatus Availability { get; set; }
    public string? HeroImageUrl { get; set; }
    public string? HeroImageAlt { get; set; }
    public bool IsFeatured { get; set; }
    public int SortOrder { get; set; }
    public PublishStatus Status { get; set; }
    public int? DestinationId { get; set; }
    public string? DestinationName { get; set; }
    public string? DestinationSlug { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategorySlug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ItineraryDayDto> Itinerary { get; set; } = [];
    public List<GalleryItemDto> Gallery { get; set; } = [];
}

public class TourUpsertDto
{
    [Required, StringLength(160)] public string Title { get; set; } = "";
    [StringLength(180)] public string? Slug { get; set; }
    [Required, StringLength(600)] public string Summary { get; set; } = "";
    [StringLength(20000)] public string? Description { get; set; }
    [Range(1, 365)] public int DurationDays { get; set; } = 1;
    [StringLength(300)] public string? Route { get; set; }
    public List<string>? Highlights { get; set; }
    public List<string>? Included { get; set; }
    public List<string>? Excluded { get; set; }
    [StringLength(4000)] public string? AccommodationNotes { get; set; }
    public ActivityLevel ActivityLevel { get; set; }
    [Range(0, 10_000_000)] public decimal? PriceFrom { get; set; }
    [StringLength(3, MinimumLength = 3)] public string? PriceCurrency { get; set; }
    [StringLength(200)] public string? PriceNote { get; set; }
    public AvailabilityStatus Availability { get; set; }
    [StringLength(500)] public string? HeroImageUrl { get; set; }
    [StringLength(250)] public string? HeroImageAlt { get; set; }
    public bool IsFeatured { get; set; }
    [Range(0, 10000)] public int SortOrder { get; set; }
    public PublishStatus Status { get; set; }
    public int? DestinationId { get; set; }
    public int? CategoryId { get; set; }
    public List<ItineraryDayDto>? Itinerary { get; set; }
}

public class TourQuery
{
    public string? Destination { get; set; }
    public string? Category { get; set; }
    public string? Search { get; set; }
}

// ---------- Enquiries ----------
public class EnquiryCreateDto
{
    [Required, StringLength(120, MinimumLength = 2)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
    [Required, StringLength(80)] public string Country { get; set; } = "";
    [StringLength(40), RegularExpression(@"^[0-9+()\-\s.]*$", ErrorMessage = "Phone may contain digits, spaces and + ( ) - only.")]
    public string? Phone { get; set; }
    public bool PhoneIsWhatsApp { get; set; }
    public int? DestinationId { get; set; }
    public int? TourId { get; set; }
    [StringLength(300)] public string? PreferredDestinations { get; set; }
    public DateOnly? PreferredStartDate { get; set; }
    public DateOnly? PreferredEndDate { get; set; }
    public bool FlexibleDates { get; set; }
    [Range(1, 100)] public int Travellers { get; set; } = 1;
    [Range(1, 365)] public int? DurationDays { get; set; }
    [MaxLength(20)] public List<string>? Interests { get; set; }
    [StringLength(80)] public string? BudgetRange { get; set; }
    [StringLength(80)] public string? AccommodationPreference { get; set; }
    [StringLength(5000)] public string? Message { get; set; }
    public bool ConsentGiven { get; set; }
    public EnquirySource Source { get; set; } = EnquirySource.Contact;
    /// <summary>Honeypot: must be left empty by humans.</summary>
    public string? Website { get; set; }
}

public record EnquiryConfirmationDto(string Reference, DateTime ReceivedAt, string Message);

public record EnquiryListItemDto(int Id, string Reference, string Name, string Email, string Country,
    string? DestinationName, string? TourTitle, string? PreferredDestinations, DateOnly? PreferredStartDate,
    int Travellers, EnquirySource Source, EnquiryStatus Status, DateOnly? FollowUpDate, DateTime CreatedAt);

public record EnquiryNoteDto(int Id, string Content, string AuthorEmail, DateTime CreatedAt);

public class EnquiryDetailDto
{
    public int Id { get; set; }
    public string Reference { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Country { get; set; } = "";
    public string? Phone { get; set; }
    public bool PhoneIsWhatsApp { get; set; }
    public int? DestinationId { get; set; }
    public string? DestinationName { get; set; }
    public int? TourId { get; set; }
    public string? TourTitle { get; set; }
    public string? PreferredDestinations { get; set; }
    public DateOnly? PreferredStartDate { get; set; }
    public DateOnly? PreferredEndDate { get; set; }
    public bool FlexibleDates { get; set; }
    public int Travellers { get; set; }
    public int? DurationDays { get; set; }
    public List<string> Interests { get; set; } = [];
    public string? BudgetRange { get; set; }
    public string? AccommodationPreference { get; set; }
    public string? Message { get; set; }
    public bool ConsentGiven { get; set; }
    public DateTime ConsentAt { get; set; }
    public EnquirySource Source { get; set; }
    public EnquiryStatus Status { get; set; }
    public DateOnly? FollowUpDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<EnquiryNoteDto> Notes { get; set; } = [];
}

public class EnquiryQuery : Application.Common.PageQuery
{
    public EnquiryStatus? Status { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
}

public class EnquiryUpdateDto
{
    public EnquiryStatus Status { get; set; }
    public DateOnly? FollowUpDate { get; set; }
}

public class EnquiryNoteCreateDto
{
    [Required, StringLength(4000, MinimumLength = 1)] public string Content { get; set; } = "";
}

// ---------- Testimonials ----------
public record TestimonialDto(int Id, string GuestName, string? GuestCountry, string? TripName, string? TravelDate,
    string Content, int? Rating, bool IsVerified, bool IsPublished, int SortOrder, DateTime UpdatedAt);

public class TestimonialUpsertDto
{
    [Required, StringLength(120)] public string GuestName { get; set; } = "";
    [StringLength(80)] public string? GuestCountry { get; set; }
    [StringLength(160)] public string? TripName { get; set; }
    [StringLength(40)] public string? TravelDate { get; set; }
    [Required, StringLength(2000, MinimumLength = 10)] public string Content { get; set; } = "";
    [Range(1, 5)] public int? Rating { get; set; }
    public bool IsVerified { get; set; }
    public bool IsPublished { get; set; }
    [Range(0, 10000)] public int SortOrder { get; set; }
}

// ---------- Blog ----------
public record BlogPostCardDto(int Id, string Title, string Slug, string Excerpt, string? CoverImageUrl,
    string? CoverImageAlt, string AuthorName, string? CategoryName, string? CategorySlug, DateTime? PublishedAt);

public record BlogPostAdminListItemDto(int Id, string Title, string Slug, string? CategoryName, PublishStatus Status,
    DateTime? PublishedAt, DateTime UpdatedAt);

public class BlogPostDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Excerpt { get; set; } = "";
    public string Content { get; set; } = "";
    public string? CoverImageUrl { get; set; }
    public string? CoverImageAlt { get; set; }
    public string? MetaDescription { get; set; }
    public string AuthorName { get; set; } = "";
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategorySlug { get; set; }
    public PublishStatus Status { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class BlogPostUpsertDto
{
    [Required, StringLength(200)] public string Title { get; set; } = "";
    [StringLength(220)] public string? Slug { get; set; }
    [Required, StringLength(600)] public string Excerpt { get; set; } = "";
    [Required, StringLength(100000)] public string Content { get; set; } = "";
    [StringLength(500)] public string? CoverImageUrl { get; set; }
    [StringLength(250)] public string? CoverImageAlt { get; set; }
    [StringLength(300)] public string? MetaDescription { get; set; }
    [StringLength(120)] public string? AuthorName { get; set; }
    public int? CategoryId { get; set; }
    public PublishStatus Status { get; set; }
}

public class BlogQuery : Application.Common.PageQuery
{
    public string? Category { get; set; }
}

// ---------- FAQ ----------
public class FaqUpsertDto
{
    [Required, StringLength(300)] public string Question { get; set; } = "";
    [Required, StringLength(8000)] public string Answer { get; set; } = "";
    [StringLength(80)] public string? Topic { get; set; }
    public int? DestinationId { get; set; }
    public bool IsPublished { get; set; }
    [Range(0, 10000)] public int SortOrder { get; set; }
}

// ---------- Gallery ----------
public class GalleryItemUpsertDto
{
    [StringLength(160)] public string? Title { get; set; }
    [Required, StringLength(500)] public string ImageUrl { get; set; } = "";
    [Required, StringLength(250, MinimumLength = 5)] public string AltText { get; set; } = "";
    [StringLength(500)] public string? Caption { get; set; }
    [StringLength(10000)] public string? Story { get; set; }
    [StringLength(80)] public string? Theme { get; set; }
    public int? DestinationId { get; set; }
    public int? TourId { get; set; }
    public bool IsPublished { get; set; }
    [Range(0, 10000)] public int SortOrder { get; set; }
}

public class GalleryQuery
{
    public string? Destination { get; set; }
    public string? Tour { get; set; }
    public string? Theme { get; set; }
}

// ---------- Pages & settings ----------
public record ContentPageDto(int Id, string Slug, string Title, string Content, string? MetaDescription,
    bool NeedsOwnerReview, DateTime UpdatedAt);

public class ContentPageUpsertDto
{
    [StringLength(100)] public string? Slug { get; set; }
    [Required, StringLength(160)] public string Title { get; set; } = "";
    [Required, StringLength(100000)] public string Content { get; set; } = "";
    [StringLength(300)] public string? MetaDescription { get; set; }
    public bool NeedsOwnerReview { get; set; }
}

public record SiteSettingDto(string Key, string? Value, string Label, string Group, bool IsPublic, int SortOrder);

public class SiteSettingUpdateDto
{
    [Required, StringLength(100)] public string Key { get; set; } = "";
    [StringLength(2000)] public string? Value { get; set; }
}

// ---------- Dashboard / misc ----------
public record DashboardDto(
    Dictionary<string, int> EnquiriesByStatus,
    int EnquiriesLast7Days,
    int FollowUpsDue,
    int PublishedDestinations,
    int DraftDestinations,
    int PublishedTours,
    int DraftTours,
    int PublishedPosts,
    int TestimonialsAwaitingReview,
    int PagesNeedingReview,
    int DestinationsNeedingVerification,
    IReadOnlyList<EnquiryListItemDto> RecentEnquiries);

public record SitemapEntry(string Path, DateTime? LastModified);

public record LookupDto(int Id, string Name);
