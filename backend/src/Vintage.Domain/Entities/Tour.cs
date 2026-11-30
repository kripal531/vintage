using Vintage.Domain.Common;

namespace Vintage.Domain.Entities;

public class TourCategory : BaseEntity
{
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public ICollection<Tour> Tours { get; set; } = [];
}

public class Tour : BaseEntity
{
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
    public ActivityLevel ActivityLevel { get; set; } = ActivityLevel.Moderate;
    /// <summary>Optional public price. Null means "Price on request".</summary>
    public decimal? PriceFrom { get; set; }
    public string? PriceCurrency { get; set; }
    public string? PriceNote { get; set; }
    public AvailabilityStatus Availability { get; set; } = AvailabilityStatus.OnRequest;
    public string? HeroImageUrl { get; set; }
    public string? HeroImageAlt { get; set; }
    public bool IsFeatured { get; set; }
    public int SortOrder { get; set; }
    public PublishStatus Status { get; set; } = PublishStatus.Draft;

    public int? DestinationId { get; set; }
    public Destination? Destination { get; set; }
    public int? CategoryId { get; set; }
    public TourCategory? Category { get; set; }

    public ICollection<TourItineraryDay> ItineraryDays { get; set; } = [];
    public ICollection<GalleryItem> GalleryItems { get; set; } = [];
}

public class TourItineraryDay : BaseEntity
{
    public int TourId { get; set; }
    public Tour? Tour { get; set; }
    public int DayNumber { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? Overnight { get; set; }
    public string? Meals { get; set; }
}
