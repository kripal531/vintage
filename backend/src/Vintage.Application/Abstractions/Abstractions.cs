using Microsoft.EntityFrameworkCore;
using Vintage.Domain.Entities;

namespace Vintage.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<Destination> Destinations { get; }
    DbSet<TourCategory> TourCategories { get; }
    DbSet<Tour> Tours { get; }
    DbSet<TourItineraryDay> TourItineraryDays { get; }
    DbSet<GalleryItem> GalleryItems { get; }
    DbSet<Enquiry> Enquiries { get; }
    DbSet<EnquiryNote> EnquiryNotes { get; }
    DbSet<Testimonial> Testimonials { get; }
    DbSet<BlogCategory> BlogCategories { get; }
    DbSet<BlogPost> BlogPosts { get; }
    DbSet<Faq> Faqs { get; }
    DbSet<ContentPage> ContentPages { get; }
    DbSet<SiteSetting> SiteSettings { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>Sends transactional email. Implementations must never throw: they log and return false on failure.</summary>
public interface IEmailSender
{
    Task<bool> SendAsync(string to, string subject, string textBody, CancellationToken ct = default);
    Task<bool> SendToAdminAsync(string subject, string textBody, CancellationToken ct = default);
}

public record StoredFile(string Url, string FileName, long Size, string ContentType);

public interface IFileStorage
{
    /// <summary>Validates and stores an image; throws AppValidationException when the file is not acceptable.</summary>
    Task<StoredFile> SaveImageAsync(Stream content, string originalFileName, long length, CancellationToken ct = default);
}
