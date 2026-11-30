using System.Linq.Expressions;
using Vintage.Application.Dtos;
using Vintage.Domain.Entities;

namespace Vintage.Application.Services;

/// <summary>Entity -> DTO projections. Expressions are translated to SQL by EF Core.</summary>
internal static class Mappers
{
    public static readonly Expression<Func<Tour, TourCardDto>> TourCard = t => new TourCardDto(
        t.Id, t.Title, t.Slug, t.Summary, t.DurationDays, t.Route, t.ActivityLevel, t.PriceFrom, t.PriceCurrency,
        t.Availability, t.HeroImageUrl, t.HeroImageAlt, t.IsFeatured,
        t.Destination != null ? t.Destination.Name : null, t.Destination != null ? t.Destination.Slug : null,
        t.Category != null ? t.Category.Name : null, t.Category != null ? t.Category.Slug : null);

    public static readonly Expression<Func<GalleryItem, GalleryItemDto>> Gallery = g => new GalleryItemDto(
        g.Id, g.Title, g.ImageUrl, g.AltText, g.Caption, g.Story, g.Theme,
        g.DestinationId, g.Destination != null ? g.Destination.Name : null, g.Destination != null ? g.Destination.Slug : null,
        g.TourId, g.Tour != null ? g.Tour.Title : null, g.Tour != null ? g.Tour.Slug : null,
        g.IsPublished, g.SortOrder);

    public static readonly Expression<Func<Faq, FaqDto>> Faq = f => new FaqDto(
        f.Id, f.Question, f.Answer, f.Topic, f.DestinationId, f.Destination != null ? f.Destination.Name : null,
        f.IsPublished, f.SortOrder);

    public static readonly Expression<Func<Enquiry, EnquiryListItemDto>> EnquiryListItem = e => new EnquiryListItemDto(
        e.Id, e.Reference, e.Name, e.Email, e.Country,
        e.Destination != null ? e.Destination.Name : null, e.Tour != null ? e.Tour.Title : null,
        e.PreferredDestinations, e.PreferredStartDate, e.Travellers, e.Source, e.Status, e.FollowUpDate, e.CreatedAt);

    public static readonly Expression<Func<Testimonial, TestimonialDto>> Testimonial = t => new TestimonialDto(
        t.Id, t.GuestName, t.GuestCountry, t.TripName, t.TravelDate, t.Content, t.Rating, t.IsVerified,
        t.IsPublished, t.SortOrder, t.UpdatedAt);

    public static readonly Expression<Func<BlogPost, BlogPostCardDto>> BlogCard = p => new BlogPostCardDto(
        p.Id, p.Title, p.Slug, p.Excerpt, p.CoverImageUrl, p.CoverImageAlt, p.AuthorName,
        p.Category != null ? p.Category.Name : null, p.Category != null ? p.Category.Slug : null, p.PublishedAt);

    public static readonly Expression<Func<ContentPage, ContentPageDto>> Page = p => new ContentPageDto(
        p.Id, p.Slug, p.Title, p.Content, p.MetaDescription, p.NeedsOwnerReview, p.UpdatedAt);
}
