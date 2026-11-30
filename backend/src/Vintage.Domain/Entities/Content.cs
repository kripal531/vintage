using Vintage.Domain.Common;

namespace Vintage.Domain.Entities;

/// <summary>A photo with caption/story for the Gallery and Travel Journal; optionally linked to a destination or tour.</summary>
public class GalleryItem : BaseEntity
{
    public string? Title { get; set; }
    public string ImageUrl { get; set; } = "";
    public string AltText { get; set; } = "";
    public string? Caption { get; set; }
    public string? Story { get; set; }
    public string? Theme { get; set; }
    public int? DestinationId { get; set; }
    public Destination? Destination { get; set; }
    public int? TourId { get; set; }
    public Tour? Tour { get; set; }
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
}

public class Testimonial : BaseEntity
{
    public string GuestName { get; set; } = "";
    public string? GuestCountry { get; set; }
    public string? TripName { get; set; }
    public string? TravelDate { get; set; }
    public string Content { get; set; } = "";
    public int? Rating { get; set; }
    /// <summary>The owner has confirmed this review came from a real guest. Required before publishing.</summary>
    public bool IsVerified { get; set; }
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
}

public class BlogCategory : BaseEntity
{
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string? Description { get; set; }
    public ICollection<BlogPost> Posts { get; set; } = [];
}

public class BlogPost : BaseEntity
{
    public string Title { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Excerpt { get; set; } = "";
    public string Content { get; set; } = "";
    public string? CoverImageUrl { get; set; }
    public string? CoverImageAlt { get; set; }
    public string? MetaDescription { get; set; }
    public string AuthorName { get; set; } = "Navneet Singh";
    public int? CategoryId { get; set; }
    public BlogCategory? Category { get; set; }
    public PublishStatus Status { get; set; } = PublishStatus.Draft;
    public DateTime? PublishedAt { get; set; }
}

public class Faq : BaseEntity
{
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
    public string? Topic { get; set; }
    public int? DestinationId { get; set; }
    public Destination? Destination { get; set; }
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>Editable static pages: about, privacy, terms, cancellation, etc.</summary>
public class ContentPage : BaseEntity
{
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string? MetaDescription { get; set; }
    /// <summary>Shown as a warning in admin until the owner has reviewed the wording.</summary>
    public bool NeedsOwnerReview { get; set; } = true;
}

public class SiteSetting : BaseEntity
{
    public string Key { get; set; } = "";
    public string? Value { get; set; }
    public string Label { get; set; } = "";
    public string Group { get; set; } = "General";
    public bool IsPublic { get; set; } = true;
    public int SortOrder { get; set; }
}
