using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vintage.Application.Abstractions;
using Vintage.Domain.Common;
using Vintage.Domain.Entities;

namespace Vintage.Infrastructure.Data;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
}

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options), IAppDbContext
{
    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<TourCategory> TourCategories => Set<TourCategory>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<TourItineraryDay> TourItineraryDays => Set<TourItineraryDay>();
    public DbSet<GalleryItem> GalleryItems => Set<GalleryItem>();
    public DbSet<Enquiry> Enquiries => Set<Enquiry>();
    public DbSet<EnquiryNote> EnquiryNotes => Set<EnquiryNote>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<BlogCategory> BlogCategories => Set<BlogCategory>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<ContentPage> ContentPages => Set<ContentPage>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Destination>(e =>
        {
            Audit(e);
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(140).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Country).HasMaxLength(80).IsRequired();
            e.Property(x => x.Region).HasMaxLength(120);
            e.Property(x => x.Tagline).HasMaxLength(200);
            e.Property(x => x.Summary).HasMaxLength(600).IsRequired();
            e.Property(x => x.BestTimeToVisit).HasMaxLength(4000);
            e.Property(x => x.SuggestedDuration).HasMaxLength(120);
            e.Property(x => x.VerificationNotes).HasMaxLength(600);
            e.Property(x => x.HeroImageUrl).HasMaxLength(500);
            e.Property(x => x.HeroImageAlt).HasMaxLength(250);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => new { x.Status, x.SortOrder });
        });

        b.Entity<TourCategory>(e =>
        {
            Audit(e);
            e.Property(x => x.Name).HasMaxLength(80).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Description).HasMaxLength(300);
        });

        b.Entity<Tour>(e =>
        {
            Audit(e);
            e.Property(x => x.Title).HasMaxLength(160).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(180).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Summary).HasMaxLength(600).IsRequired();
            e.Property(x => x.Route).HasMaxLength(300);
            e.Property(x => x.AccommodationNotes).HasMaxLength(4000);
            e.Property(x => x.ActivityLevel).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.PriceFrom).HasPrecision(12, 2);
            e.Property(x => x.PriceCurrency).HasMaxLength(3).IsFixedLength();
            e.Property(x => x.PriceNote).HasMaxLength(200);
            e.Property(x => x.Availability).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.HeroImageUrl).HasMaxLength(500);
            e.Property(x => x.HeroImageAlt).HasMaxLength(250);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.ToTable(t => t.HasCheckConstraint("ck_tours_duration_days", "duration_days BETWEEN 1 AND 365"));
            e.HasOne(x => x.Destination).WithMany(d => d.Tours).HasForeignKey(x => x.DestinationId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Category).WithMany(c => c.Tours).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => new { x.Status, x.SortOrder });
        });

        b.Entity<TourItineraryDay>(e =>
        {
            Audit(e);
            e.Property(x => x.Title).HasMaxLength(160).IsRequired();
            e.Property(x => x.Description).HasMaxLength(8000);
            e.Property(x => x.Overnight).HasMaxLength(120);
            e.Property(x => x.Meals).HasMaxLength(120);
            e.HasOne(x => x.Tour).WithMany(t => t.ItineraryDays).HasForeignKey(x => x.TourId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.TourId, x.DayNumber }).IsUnique();
        });

        b.Entity<GalleryItem>(e =>
        {
            Audit(e);
            e.Property(x => x.Title).HasMaxLength(160);
            e.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
            e.Property(x => x.AltText).HasMaxLength(250).IsRequired();
            e.Property(x => x.Caption).HasMaxLength(500);
            e.Property(x => x.Story).HasMaxLength(10000);
            e.Property(x => x.Theme).HasMaxLength(80);
            e.HasOne(x => x.Destination).WithMany(d => d.GalleryItems).HasForeignKey(x => x.DestinationId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Tour).WithMany(t => t.GalleryItems).HasForeignKey(x => x.TourId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => new { x.IsPublished, x.SortOrder });
        });

        b.Entity<Enquiry>(e =>
        {
            Audit(e);
            e.Property(x => x.Reference).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Reference).IsUnique();
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.Email).HasMaxLength(254).IsRequired();
            e.Property(x => x.Country).HasMaxLength(80).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(40);
            e.Property(x => x.PreferredDestinations).HasMaxLength(300);
            e.Property(x => x.BudgetRange).HasMaxLength(80);
            e.Property(x => x.AccommodationPreference).HasMaxLength(80);
            e.Property(x => x.Message).HasMaxLength(5000);
            e.Property(x => x.Source).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_enquiries_travellers", "travellers BETWEEN 1 AND 100");
                t.HasCheckConstraint("ck_enquiries_dates", "preferred_end_date IS NULL OR preferred_start_date IS NULL OR preferred_end_date >= preferred_start_date");
            });
            e.HasOne(x => x.Destination).WithMany().HasForeignKey(x => x.DestinationId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Tour).WithMany().HasForeignKey(x => x.TourId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => new { x.Status, x.CreatedAt });
            e.HasIndex(x => x.CreatedAt);
            e.HasIndex(x => x.Email);
        });

        b.Entity<EnquiryNote>(e =>
        {
            Audit(e);
            e.Property(x => x.Content).HasMaxLength(4000).IsRequired();
            e.Property(x => x.AuthorEmail).HasMaxLength(254).IsRequired();
            e.HasOne(x => x.Enquiry).WithMany(q => q.Notes).HasForeignKey(x => x.EnquiryId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Testimonial>(e =>
        {
            Audit(e);
            e.Property(x => x.GuestName).HasMaxLength(120).IsRequired();
            e.Property(x => x.GuestCountry).HasMaxLength(80);
            e.Property(x => x.TripName).HasMaxLength(160);
            e.Property(x => x.TravelDate).HasMaxLength(40);
            e.Property(x => x.Content).HasMaxLength(2000).IsRequired();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_testimonials_rating", "rating IS NULL OR rating BETWEEN 1 AND 5");
                t.HasCheckConstraint("ck_testimonials_publish_verified", "NOT is_published OR is_verified");
            });
            e.HasIndex(x => new { x.IsPublished, x.SortOrder });
        });

        b.Entity<BlogCategory>(e =>
        {
            Audit(e);
            e.Property(x => x.Name).HasMaxLength(80).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Description).HasMaxLength(300);
        });

        b.Entity<BlogPost>(e =>
        {
            Audit(e);
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(220).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Excerpt).HasMaxLength(600).IsRequired();
            e.Property(x => x.Content).IsRequired();
            e.Property(x => x.CoverImageUrl).HasMaxLength(500);
            e.Property(x => x.CoverImageAlt).HasMaxLength(250);
            e.Property(x => x.MetaDescription).HasMaxLength(300);
            e.Property(x => x.AuthorName).HasMaxLength(120).IsRequired();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Category).WithMany(c => c.Posts).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => new { x.Status, x.PublishedAt });
        });

        b.Entity<Faq>(e =>
        {
            Audit(e);
            e.Property(x => x.Question).HasMaxLength(300).IsRequired();
            e.Property(x => x.Answer).HasMaxLength(8000).IsRequired();
            e.Property(x => x.Topic).HasMaxLength(80);
            e.HasOne(x => x.Destination).WithMany(d => d.Faqs).HasForeignKey(x => x.DestinationId).OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<ContentPage>(e =>
        {
            Audit(e);
            e.Property(x => x.Slug).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Title).HasMaxLength(160).IsRequired();
            e.Property(x => x.Content).IsRequired();
            e.Property(x => x.MetaDescription).HasMaxLength(300);
        });

        b.Entity<SiteSetting>(e =>
        {
            Audit(e);
            e.Property(x => x.Key).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Key).IsUnique();
            e.Property(x => x.Value).HasMaxLength(2000);
            e.Property(x => x.Label).HasMaxLength(160).IsRequired();
            e.Property(x => x.Group).HasMaxLength(60).IsRequired();
        });

        b.Entity<ApplicationUser>(e => e.Property(x => x.DisplayName).HasMaxLength(120));
    }

    private static void Audit<T>(EntityTypeBuilder<T> e) where T : BaseEntity
    {
        e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
        e.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added) { entry.Entity.CreatedAt = now; entry.Entity.UpdatedAt = now; }
            else if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = now;
        }
        return base.SaveChangesAsync(ct);
    }
}
