using Microsoft.EntityFrameworkCore;
using Vintage.Application.Abstractions;
using Vintage.Application.Common;
using Vintage.Application.Dtos;
using Vintage.Domain.Common;
using Vintage.Domain.Entities;

namespace Vintage.Application.Services;

// ===================== Testimonials =====================
public interface ITestimonialService
{
    Task<IReadOnlyList<TestimonialDto>> GetPublishedAsync(CancellationToken ct);
    Task<IReadOnlyList<TestimonialDto>> AdminListAsync(CancellationToken ct);
    Task<TestimonialDto> GetAsync(int id, CancellationToken ct);
    Task<TestimonialDto> SaveAsync(int? id, TestimonialUpsertDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class TestimonialService(IAppDbContext db) : ITestimonialService
{
    public async Task<IReadOnlyList<TestimonialDto>> GetPublishedAsync(CancellationToken ct) =>
        await db.Testimonials.AsNoTracking().Where(t => t.IsPublished && t.IsVerified)
            .OrderBy(t => t.SortOrder).ThenByDescending(t => t.CreatedAt).Select(Mappers.Testimonial).ToListAsync(ct);

    public async Task<IReadOnlyList<TestimonialDto>> AdminListAsync(CancellationToken ct) =>
        await db.Testimonials.AsNoTracking().OrderBy(t => t.SortOrder).ThenByDescending(t => t.CreatedAt)
            .Select(Mappers.Testimonial).ToListAsync(ct);

    public async Task<TestimonialDto> GetAsync(int id, CancellationToken ct) =>
        await db.Testimonials.AsNoTracking().Where(t => t.Id == id).Select(Mappers.Testimonial).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Testimonial not found.");

    public async Task<TestimonialDto> SaveAsync(int? id, TestimonialUpsertDto dto, CancellationToken ct)
    {
        if (dto.IsPublished && !dto.IsVerified)
            throw new AppValidationException("isPublished", "Only reviews confirmed as genuine (verified) can be published.");
        var e = id is null ? new Testimonial()
            : await db.Testimonials.FirstOrDefaultAsync(t => t.Id == id, ct) ?? throw new NotFoundException("Testimonial not found.");
        e.GuestName = dto.GuestName.Trim();
        e.GuestCountry = Text.NullIfEmpty(dto.GuestCountry);
        e.TripName = Text.NullIfEmpty(dto.TripName);
        e.TravelDate = Text.NullIfEmpty(dto.TravelDate);
        e.Content = dto.Content.Trim();
        e.Rating = dto.Rating;
        e.IsVerified = dto.IsVerified;
        e.IsPublished = dto.IsPublished;
        e.SortOrder = dto.SortOrder;
        if (id is null) db.Testimonials.Add(e);
        await db.SaveChangesAsync(ct);
        return await GetAsync(e.Id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var e = await db.Testimonials.FirstOrDefaultAsync(t => t.Id == id, ct) ?? throw new NotFoundException("Testimonial not found.");
        db.Testimonials.Remove(e);
        await db.SaveChangesAsync(ct);
    }
}

// ===================== Blog =====================
public interface IBlogService
{
    Task<PagedResult<BlogPostCardDto>> GetPublishedAsync(BlogQuery query, CancellationToken ct);
    Task<BlogPostDetailDto> GetPublishedBySlugAsync(string slug, CancellationToken ct);
    Task<PagedResult<BlogPostAdminListItemDto>> AdminListAsync(PageQuery query, PublishStatus? status, CancellationToken ct);
    Task<BlogPostDetailDto> GetByIdAsync(int id, CancellationToken ct);
    Task<BlogPostDetailDto> SaveAsync(int? id, BlogPostUpsertDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class BlogService(IAppDbContext db) : IBlogService
{
    public async Task<PagedResult<BlogPostCardDto>> GetPublishedAsync(BlogQuery query, CancellationToken ct)
    {
        var q = db.BlogPosts.AsNoTracking().Where(p => p.Status == PublishStatus.Published);
        if (!string.IsNullOrWhiteSpace(query.Category)) q = q.Where(p => p.Category!.Slug == query.Category);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(p => p.Title.ToLower().Contains(s) || p.Excerpt.ToLower().Contains(s) || p.Content.ToLower().Contains(s));
        }
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(p => p.PublishedAt).Skip(query.Skip).Take(query.PageSize)
            .Select(Mappers.BlogCard).ToListAsync(ct);
        return new(items, query.Page, query.PageSize, total);
    }

    public async Task<BlogPostDetailDto> GetPublishedBySlugAsync(string slug, CancellationToken ct) =>
        Map(await db.BlogPosts.AsNoTracking().Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.Status == PublishStatus.Published, ct)
            ?? throw new NotFoundException("Article not found."));

    public async Task<PagedResult<BlogPostAdminListItemDto>> AdminListAsync(PageQuery query, PublishStatus? status, CancellationToken ct)
    {
        var q = db.BlogPosts.AsNoTracking();
        if (status is not null) q = q.Where(p => p.Status == status);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(p => p.Title.ToLower().Contains(s));
        }
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(p => p.UpdatedAt).Skip(query.Skip).Take(query.PageSize)
            .Select(p => new BlogPostAdminListItemDto(p.Id, p.Title, p.Slug, p.Category != null ? p.Category.Name : null,
                p.Status, p.PublishedAt, p.UpdatedAt))
            .ToListAsync(ct);
        return new(items, query.Page, query.PageSize, total);
    }

    public async Task<BlogPostDetailDto> GetByIdAsync(int id, CancellationToken ct) =>
        Map(await db.BlogPosts.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException("Article not found."));

    public async Task<BlogPostDetailDto> SaveAsync(int? id, BlogPostUpsertDto dto, CancellationToken ct)
    {
        var e = id is null ? new BlogPost()
            : await db.BlogPosts.FirstOrDefaultAsync(p => p.Id == id, ct) ?? throw new NotFoundException("Article not found.");
        var slug = Text.ResolveSlug(dto.Slug, dto.Title);
        if (await db.BlogPosts.AnyAsync(p => p.Slug == slug && p.Id != e.Id, ct))
            throw new ConflictException($"Another article already uses the URL slug '{slug}'.");
        if (dto.CategoryId is int c && !await db.BlogCategories.AnyAsync(x => x.Id == c, ct))
            throw new AppValidationException("categoryId", "Selected category does not exist.");

        e.Title = dto.Title.Trim();
        e.Slug = slug;
        e.Excerpt = dto.Excerpt.Trim();
        e.Content = dto.Content;
        e.CoverImageUrl = Text.NullIfEmpty(dto.CoverImageUrl);
        e.CoverImageAlt = Text.NullIfEmpty(dto.CoverImageAlt);
        e.MetaDescription = Text.NullIfEmpty(dto.MetaDescription);
        e.AuthorName = Text.NullIfEmpty(dto.AuthorName) ?? "Navneet Singh";
        e.CategoryId = dto.CategoryId;
        if (dto.Status == PublishStatus.Published && e.PublishedAt is null) e.PublishedAt = DateTime.UtcNow;
        e.Status = dto.Status;
        if (id is null) db.BlogPosts.Add(e);
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(e.Id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var e = await db.BlogPosts.FirstOrDefaultAsync(p => p.Id == id, ct) ?? throw new NotFoundException("Article not found.");
        db.BlogPosts.Remove(e);
        await db.SaveChangesAsync(ct);
    }

    private static BlogPostDetailDto Map(BlogPost p) => new()
    {
        Id = p.Id, Title = p.Title, Slug = p.Slug, Excerpt = p.Excerpt, Content = p.Content,
        CoverImageUrl = p.CoverImageUrl, CoverImageAlt = p.CoverImageAlt, MetaDescription = p.MetaDescription,
        AuthorName = p.AuthorName, CategoryId = p.CategoryId, CategoryName = p.Category?.Name,
        CategorySlug = p.Category?.Slug, Status = p.Status, PublishedAt = p.PublishedAt,
        CreatedAt = p.CreatedAt, UpdatedAt = p.UpdatedAt,
    };
}

// ===================== Categories (tour + blog) =====================
public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> TourCategoriesAsync(bool publicOnly, CancellationToken ct);
    Task<CategoryDto> SaveTourCategoryAsync(int? id, CategoryUpsertDto dto, CancellationToken ct);
    Task DeleteTourCategoryAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<CategoryDto>> BlogCategoriesAsync(bool publicOnly, CancellationToken ct);
    Task<CategoryDto> SaveBlogCategoryAsync(int? id, CategoryUpsertDto dto, CancellationToken ct);
    Task DeleteBlogCategoryAsync(int id, CancellationToken ct);
}

public class CategoryService(IAppDbContext db) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> TourCategoriesAsync(bool publicOnly, CancellationToken ct)
    {
        var list = await db.TourCategories.AsNoTracking().OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Slug, c.Description, c.SortOrder,
                c.Tours.Count(t => !publicOnly || t.Status == PublishStatus.Published)))
            .ToListAsync(ct);
        return publicOnly ? list.Where(c => c.ItemCount > 0).ToList() : list;
    }

    public async Task<CategoryDto> SaveTourCategoryAsync(int? id, CategoryUpsertDto dto, CancellationToken ct)
    {
        var e = id is null ? new TourCategory()
            : await db.TourCategories.FirstOrDefaultAsync(c => c.Id == id, ct) ?? throw new NotFoundException("Category not found.");
        var slug = Text.ResolveSlug(dto.Slug, dto.Name);
        if (await db.TourCategories.AnyAsync(c => c.Slug == slug && c.Id != e.Id, ct))
            throw new ConflictException($"Another category already uses the slug '{slug}'.");
        e.Name = dto.Name.Trim(); e.Slug = slug; e.Description = Text.NullIfEmpty(dto.Description); e.SortOrder = dto.SortOrder;
        if (id is null) db.TourCategories.Add(e);
        await db.SaveChangesAsync(ct);
        return new CategoryDto(e.Id, e.Name, e.Slug, e.Description, e.SortOrder, 0);
    }

    public async Task DeleteTourCategoryAsync(int id, CancellationToken ct)
    {
        var e = await db.TourCategories.FirstOrDefaultAsync(c => c.Id == id, ct) ?? throw new NotFoundException("Category not found.");
        db.TourCategories.Remove(e); // tours keep their rows with CategoryId = NULL
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<CategoryDto>> BlogCategoriesAsync(bool publicOnly, CancellationToken ct)
    {
        var list = await db.BlogCategories.AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Slug, c.Description, 0,
                c.Posts.Count(p => !publicOnly || p.Status == PublishStatus.Published)))
            .ToListAsync(ct);
        return publicOnly ? list.Where(c => c.ItemCount > 0).ToList() : list;
    }

    public async Task<CategoryDto> SaveBlogCategoryAsync(int? id, CategoryUpsertDto dto, CancellationToken ct)
    {
        var e = id is null ? new BlogCategory()
            : await db.BlogCategories.FirstOrDefaultAsync(c => c.Id == id, ct) ?? throw new NotFoundException("Category not found.");
        var slug = Text.ResolveSlug(dto.Slug, dto.Name);
        if (await db.BlogCategories.AnyAsync(c => c.Slug == slug && c.Id != e.Id, ct))
            throw new ConflictException($"Another category already uses the slug '{slug}'.");
        e.Name = dto.Name.Trim(); e.Slug = slug; e.Description = Text.NullIfEmpty(dto.Description);
        if (id is null) db.BlogCategories.Add(e);
        await db.SaveChangesAsync(ct);
        return new CategoryDto(e.Id, e.Name, e.Slug, e.Description, 0, 0);
    }

    public async Task DeleteBlogCategoryAsync(int id, CancellationToken ct)
    {
        var e = await db.BlogCategories.FirstOrDefaultAsync(c => c.Id == id, ct) ?? throw new NotFoundException("Category not found.");
        db.BlogCategories.Remove(e);
        await db.SaveChangesAsync(ct);
    }
}

// ===================== FAQ =====================
public interface IFaqService
{
    Task<IReadOnlyList<FaqDto>> GetPublishedAsync(CancellationToken ct);
    Task<IReadOnlyList<FaqDto>> AdminListAsync(CancellationToken ct);
    Task<FaqDto> GetAsync(int id, CancellationToken ct);
    Task<FaqDto> SaveAsync(int? id, FaqUpsertDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class FaqService(IAppDbContext db) : IFaqService
{
    public async Task<IReadOnlyList<FaqDto>> GetPublishedAsync(CancellationToken ct) =>
        await db.Faqs.AsNoTracking().Where(f => f.IsPublished && f.DestinationId == null)
            .OrderBy(f => f.Topic).ThenBy(f => f.SortOrder).Select(Mappers.Faq).ToListAsync(ct);

    public async Task<IReadOnlyList<FaqDto>> AdminListAsync(CancellationToken ct) =>
        await db.Faqs.AsNoTracking().OrderBy(f => f.DestinationId).ThenBy(f => f.Topic).ThenBy(f => f.SortOrder)
            .Select(Mappers.Faq).ToListAsync(ct);

    public async Task<FaqDto> GetAsync(int id, CancellationToken ct) =>
        await db.Faqs.AsNoTracking().Where(f => f.Id == id).Select(Mappers.Faq).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("FAQ not found.");

    public async Task<FaqDto> SaveAsync(int? id, FaqUpsertDto dto, CancellationToken ct)
    {
        if (dto.DestinationId is int d && !await db.Destinations.AnyAsync(x => x.Id == d, ct))
            throw new AppValidationException("destinationId", "Selected destination does not exist.");
        var e = id is null ? new Faq()
            : await db.Faqs.FirstOrDefaultAsync(f => f.Id == id, ct) ?? throw new NotFoundException("FAQ not found.");
        e.Question = dto.Question.Trim(); e.Answer = dto.Answer.Trim(); e.Topic = Text.NullIfEmpty(dto.Topic);
        e.DestinationId = dto.DestinationId; e.IsPublished = dto.IsPublished; e.SortOrder = dto.SortOrder;
        if (id is null) db.Faqs.Add(e);
        await db.SaveChangesAsync(ct);
        return await GetAsync(e.Id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var e = await db.Faqs.FirstOrDefaultAsync(f => f.Id == id, ct) ?? throw new NotFoundException("FAQ not found.");
        db.Faqs.Remove(e);
        await db.SaveChangesAsync(ct);
    }
}

// ===================== Gallery / Travel journal =====================
public interface IGalleryService
{
    Task<IReadOnlyList<GalleryItemDto>> GetPublishedAsync(GalleryQuery query, CancellationToken ct);
    Task<IReadOnlyList<string>> ThemesAsync(CancellationToken ct);
    Task<IReadOnlyList<GalleryItemDto>> AdminListAsync(CancellationToken ct);
    Task<GalleryItemDto> GetAsync(int id, CancellationToken ct);
    Task<GalleryItemDto> SaveAsync(int? id, GalleryItemUpsertDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class GalleryService(IAppDbContext db) : IGalleryService
{
    public async Task<IReadOnlyList<GalleryItemDto>> GetPublishedAsync(GalleryQuery query, CancellationToken ct)
    {
        var q = db.GalleryItems.AsNoTracking().Where(g => g.IsPublished);
        if (!string.IsNullOrWhiteSpace(query.Destination)) q = q.Where(g => g.Destination!.Slug == query.Destination);
        if (!string.IsNullOrWhiteSpace(query.Tour)) q = q.Where(g => g.Tour!.Slug == query.Tour);
        if (!string.IsNullOrWhiteSpace(query.Theme)) q = q.Where(g => g.Theme == query.Theme);
        return await q.OrderBy(g => g.SortOrder).ThenByDescending(g => g.CreatedAt).Select(Mappers.Gallery).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<string>> ThemesAsync(CancellationToken ct) =>
        await db.GalleryItems.AsNoTracking().Where(g => g.IsPublished && g.Theme != null)
            .Select(g => g.Theme!).Distinct().OrderBy(t => t).ToListAsync(ct);

    public async Task<IReadOnlyList<GalleryItemDto>> AdminListAsync(CancellationToken ct) =>
        await db.GalleryItems.AsNoTracking().OrderBy(g => g.SortOrder).ThenByDescending(g => g.CreatedAt)
            .Select(Mappers.Gallery).ToListAsync(ct);

    public async Task<GalleryItemDto> GetAsync(int id, CancellationToken ct) =>
        await db.GalleryItems.AsNoTracking().Where(g => g.Id == id).Select(Mappers.Gallery).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Gallery item not found.");

    public async Task<GalleryItemDto> SaveAsync(int? id, GalleryItemUpsertDto dto, CancellationToken ct)
    {
        if (dto.DestinationId is int d && !await db.Destinations.AnyAsync(x => x.Id == d, ct))
            throw new AppValidationException("destinationId", "Selected destination does not exist.");
        if (dto.TourId is int t && !await db.Tours.AnyAsync(x => x.Id == t, ct))
            throw new AppValidationException("tourId", "Selected tour does not exist.");
        var e = id is null ? new GalleryItem()
            : await db.GalleryItems.FirstOrDefaultAsync(g => g.Id == id, ct) ?? throw new NotFoundException("Gallery item not found.");
        e.Title = Text.NullIfEmpty(dto.Title); e.ImageUrl = dto.ImageUrl.Trim(); e.AltText = dto.AltText.Trim();
        e.Caption = Text.NullIfEmpty(dto.Caption); e.Story = Text.NullIfEmpty(dto.Story); e.Theme = Text.NullIfEmpty(dto.Theme);
        e.DestinationId = dto.DestinationId; e.TourId = dto.TourId; e.IsPublished = dto.IsPublished; e.SortOrder = dto.SortOrder;
        if (id is null) db.GalleryItems.Add(e);
        await db.SaveChangesAsync(ct);
        return await GetAsync(e.Id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var e = await db.GalleryItems.FirstOrDefaultAsync(g => g.Id == id, ct) ?? throw new NotFoundException("Gallery item not found.");
        db.GalleryItems.Remove(e);
        await db.SaveChangesAsync(ct);
    }
}

// ===================== Pages & settings =====================
public interface ISiteContentService
{
    Task<ContentPageDto> GetPageAsync(string slug, CancellationToken ct);
    Task<IReadOnlyList<ContentPageDto>> ListPagesAsync(CancellationToken ct);
    Task<ContentPageDto> GetPageByIdAsync(int id, CancellationToken ct);
    Task<ContentPageDto> SavePageAsync(int? id, ContentPageUpsertDto dto, CancellationToken ct);
    Task<IReadOnlyDictionary<string, string>> PublicSettingsAsync(CancellationToken ct);
    Task<IReadOnlyList<SiteSettingDto>> AllSettingsAsync(CancellationToken ct);
    Task UpdateSettingsAsync(IEnumerable<SiteSettingUpdateDto> updates, CancellationToken ct);
}

public class SiteContentService(IAppDbContext db) : ISiteContentService
{
    public async Task<ContentPageDto> GetPageAsync(string slug, CancellationToken ct) =>
        await db.ContentPages.AsNoTracking().Where(p => p.Slug == slug).Select(Mappers.Page).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Page not found.");

    public async Task<IReadOnlyList<ContentPageDto>> ListPagesAsync(CancellationToken ct) =>
        await db.ContentPages.AsNoTracking().OrderBy(p => p.Title).Select(Mappers.Page).ToListAsync(ct);

    public async Task<ContentPageDto> GetPageByIdAsync(int id, CancellationToken ct) =>
        await db.ContentPages.AsNoTracking().Where(p => p.Id == id).Select(Mappers.Page).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Page not found.");

    public async Task<ContentPageDto> SavePageAsync(int? id, ContentPageUpsertDto dto, CancellationToken ct)
    {
        var e = id is null ? new ContentPage()
            : await db.ContentPages.FirstOrDefaultAsync(p => p.Id == id, ct) ?? throw new NotFoundException("Page not found.");
        var slug = Text.ResolveSlug(dto.Slug, dto.Title);
        if (await db.ContentPages.AnyAsync(p => p.Slug == slug && p.Id != e.Id, ct))
            throw new ConflictException($"Another page already uses the slug '{slug}'.");
        e.Slug = slug; e.Title = dto.Title.Trim(); e.Content = dto.Content;
        e.MetaDescription = Text.NullIfEmpty(dto.MetaDescription); e.NeedsOwnerReview = dto.NeedsOwnerReview;
        if (id is null) db.ContentPages.Add(e);
        await db.SaveChangesAsync(ct);
        return await GetPageByIdAsync(e.Id, ct);
    }

    public async Task<IReadOnlyDictionary<string, string>> PublicSettingsAsync(CancellationToken ct) =>
        await db.SiteSettings.AsNoTracking().Where(s => s.IsPublic && s.Value != null && s.Value != "")
            .ToDictionaryAsync(s => s.Key, s => s.Value!, ct);

    public async Task<IReadOnlyList<SiteSettingDto>> AllSettingsAsync(CancellationToken ct) =>
        await db.SiteSettings.AsNoTracking().OrderBy(s => s.Group).ThenBy(s => s.SortOrder)
            .Select(s => new SiteSettingDto(s.Key, s.Value, s.Label, s.Group, s.IsPublic, s.SortOrder)).ToListAsync(ct);

    public async Task UpdateSettingsAsync(IEnumerable<SiteSettingUpdateDto> updates, CancellationToken ct)
    {
        var byKey = updates.GroupBy(u => u.Key).ToDictionary(g => g.Key, g => g.Last().Value);
        var settings = await db.SiteSettings.Where(s => byKey.Keys.Contains(s.Key)).ToListAsync(ct);
        var unknown = byKey.Keys.Except(settings.Select(s => s.Key)).ToList();
        if (unknown.Count > 0) throw new AppValidationException("key", $"Unknown setting(s): {string.Join(", ", unknown)}");
        foreach (var s in settings) s.Value = Text.NullIfEmpty(byKey[s.Key]);
        await db.SaveChangesAsync(ct);
    }
}

// ===================== Dashboard & sitemap =====================
public interface IDashboardService
{
    Task<DashboardDto> GetAsync(CancellationToken ct);
    Task<IReadOnlyList<SitemapEntry>> SitemapAsync(CancellationToken ct);
}

public class DashboardService(IAppDbContext db) : IDashboardService
{
    public async Task<DashboardDto> GetAsync(CancellationToken ct)
    {
        var byStatus = await db.Enquiries.AsNoTracking().GroupBy(e => e.Status)
            .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct);
        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var recent = await db.Enquiries.AsNoTracking().OrderByDescending(e => e.CreatedAt).Take(6)
            .Select(Mappers.EnquiryListItem).ToListAsync(ct);

        return new DashboardDto(
            Enum.GetValues<EnquiryStatus>().ToDictionary(s => s.ToString(), s => byStatus.FirstOrDefault(x => x.Key == s)?.Count ?? 0),
            await db.Enquiries.CountAsync(e => e.CreatedAt >= weekAgo, ct),
            await db.Enquiries.CountAsync(e => e.FollowUpDate != null && e.FollowUpDate <= today
                && e.Status != EnquiryStatus.Won && e.Status != EnquiryStatus.Closed, ct),
            await db.Destinations.CountAsync(d => d.Status == PublishStatus.Published, ct),
            await db.Destinations.CountAsync(d => d.Status == PublishStatus.Draft, ct),
            await db.Tours.CountAsync(t => t.Status == PublishStatus.Published, ct),
            await db.Tours.CountAsync(t => t.Status == PublishStatus.Draft, ct),
            await db.BlogPosts.CountAsync(p => p.Status == PublishStatus.Published, ct),
            await db.Testimonials.CountAsync(t => !t.IsVerified || !t.IsPublished, ct),
            await db.ContentPages.CountAsync(p => p.NeedsOwnerReview, ct),
            await db.Destinations.CountAsync(d => d.NeedsVerification, ct),
            recent);
    }

    public async Task<IReadOnlyList<SitemapEntry>> SitemapAsync(CancellationToken ct)
    {
        var entries = new List<SitemapEntry>
        {
            new("/", null), new("/about", null), new("/destinations", null), new("/tours", null),
            new("/plan-your-trip", null), new("/journal", null), new("/reviews", null), new("/travel-info", null),
            new("/contact", null), new("/faq", null), new("/privacy", null), new("/terms", null),
        };
        entries.AddRange(await db.Destinations.AsNoTracking().Where(d => d.Status == PublishStatus.Published)
            .Select(d => new SitemapEntry("/destinations/" + d.Slug, d.UpdatedAt)).ToListAsync(ct));
        entries.AddRange(await db.Tours.AsNoTracking().Where(t => t.Status == PublishStatus.Published)
            .Select(t => new SitemapEntry("/tours/" + t.Slug, t.UpdatedAt)).ToListAsync(ct));
        entries.AddRange(await db.BlogPosts.AsNoTracking().Where(p => p.Status == PublishStatus.Published)
            .Select(p => new SitemapEntry("/travel-info/" + p.Slug, p.UpdatedAt)).ToListAsync(ct));
        return entries;
    }
}
