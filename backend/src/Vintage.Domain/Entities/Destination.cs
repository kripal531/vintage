using Vintage.Domain.Common;

namespace Vintage.Domain.Entities;

public class Destination : BaseEntity
{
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
    /// <summary>True while practical details (permits, seasons, rules) still need verifying by the owner.</summary>
    public bool NeedsVerification { get; set; } = true;
    public string? VerificationNotes { get; set; }
    public string? HeroImageUrl { get; set; }
    public string? HeroImageAlt { get; set; }
    public bool IsFeatured { get; set; }
    public int SortOrder { get; set; }
    public PublishStatus Status { get; set; } = PublishStatus.Draft;

    public ICollection<Tour> Tours { get; set; } = [];
    public ICollection<GalleryItem> GalleryItems { get; set; } = [];
    public ICollection<Faq> Faqs { get; set; } = [];
}
