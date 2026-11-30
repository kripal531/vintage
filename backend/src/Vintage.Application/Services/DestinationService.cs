using Microsoft.EntityFrameworkCore;
using Vintage.Application.Abstractions;
using Vintage.Application.Common;
using Vintage.Application.Dtos;
using Vintage.Domain.Common;
using Vintage.Domain.Entities;

namespace Vintage.Application.Services;

public interface IDestinationService
{
    Task<IReadOnlyList<DestinationCardDto>> GetPublishedAsync(bool featuredOnly, CancellationToken ct);
    Task<DestinationDetailDto> GetPublishedBySlugAsync(string slug, CancellationToken ct);
    Task<PagedResult<DestinationAdminListItemDto>> AdminListAsync(PageQuery query, PublishStatus? status, CancellationToken ct);
    Task<DestinationDetailDto> GetByIdAsync(int id, CancellationToken ct);
    Task<DestinationDetailDto> CreateAsync(DestinationUpsertDto dto, CancellationToken ct);
    Task<DestinationDetailDto> UpdateAsync(int id, DestinationUpsertDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<LookupDto>> LookupAsync(CancellationToken ct);
}

public class DestinationService(IAppDbContext db) : IDestinationService
{
    public async Task<IReadOnlyList<DestinationCardDto>> GetPublishedAsync(bool featuredOnly, CancellationToken ct) =>
        await db.Destinations.AsNoTracking()
            .Where(d => d.Status == PublishStatus.Published && (!featuredOnly || d.IsFeatured))
            .OrderBy(d => d.SortOrder).ThenBy(d => d.Name)
            .Select(d => new DestinationCardDto(d.Id, d.Name, d.Slug, d.Country, d.Region, d.Tagline, d.Summary,
                d.SuggestedDuration, d.HeroImageUrl, d.HeroImageAlt, d.IsFeatured,
                d.Tours.Count(t => t.Status == PublishStatus.Published)))
            .ToListAsync(ct);

    public async Task<DestinationDetailDto> GetPublishedBySlugAsync(string slug, CancellationToken ct)
    {
        var d = await db.Destinations.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Slug == slug && x.Status == PublishStatus.Published, ct)
            ?? throw new NotFoundException("Destination not found.");
        return await BuildDetailAsync(d, publicOnly: true, ct);
    }

    public async Task<PagedResult<DestinationAdminListItemDto>> AdminListAsync(PageQuery query, PublishStatus? status, CancellationToken ct)
    {
        var q = db.Destinations.AsNoTracking();
        if (status is not null) q = q.Where(d => d.Status == status);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(d => d.Name.ToLower().Contains(s) || d.Country.ToLower().Contains(s));
        }
        var total = await q.CountAsync(ct);
        var items = await q.OrderBy(d => d.SortOrder).ThenBy(d => d.Name).Skip(query.Skip).Take(query.PageSize)
            .Select(d => new DestinationAdminListItemDto(d.Id, d.Name, d.Slug, d.Country, d.Status, d.IsFeatured,
                d.NeedsVerification, d.SortOrder, d.UpdatedAt))
            .ToListAsync(ct);
        return new(items, query.Page, query.PageSize, total);
    }

    public async Task<DestinationDetailDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var d = await db.Destinations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException("Destination not found.");
        return await BuildDetailAsync(d, publicOnly: false, ct);
    }

    public async Task<DestinationDetailDto> CreateAsync(DestinationUpsertDto dto, CancellationToken ct)
    {
        var entity = new Destination();
        await ApplyAsync(entity, dto, ct);
        db.Destinations.Add(entity);
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(entity.Id, ct);
    }

    public async Task<DestinationDetailDto> UpdateAsync(int id, DestinationUpsertDto dto, CancellationToken ct)
    {
        var entity = await db.Destinations.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException("Destination not found.");
        await ApplyAsync(entity, dto, ct);
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await db.Destinations.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException("Destination not found.");
        db.Destinations.Remove(entity); // tours, gallery items, FAQs and enquiries keep their rows (FK set to NULL)
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<LookupDto>> LookupAsync(CancellationToken ct) =>
        await db.Destinations.AsNoTracking().OrderBy(d => d.SortOrder).ThenBy(d => d.Name)
            .Select(d => new LookupDto(d.Id, d.Name)).ToListAsync(ct);

    private async Task ApplyAsync(Destination e, DestinationUpsertDto dto, CancellationToken ct)
    {
        var slug = Text.ResolveSlug(dto.Slug, dto.Name);
        if (await db.Destinations.AnyAsync(x => x.Slug == slug && x.Id != e.Id, ct))
            throw new ConflictException($"Another destination already uses the URL slug '{slug}'.");

        e.Name = dto.Name.Trim();
        e.Slug = slug;
        e.Country = dto.Country.Trim();
        e.Region = Text.NullIfEmpty(dto.Region);
        e.Tagline = Text.NullIfEmpty(dto.Tagline);
        e.Summary = dto.Summary.Trim();
        e.Overview = Text.NullIfEmpty(dto.Overview);
        e.BestTimeToVisit = Text.NullIfEmpty(dto.BestTimeToVisit);
        e.Highlights = Text.CleanList(dto.Highlights);
        e.Culture = Text.NullIfEmpty(dto.Culture);
        e.SuggestedDuration = Text.NullIfEmpty(dto.SuggestedDuration);
        e.TravelNotes = Text.NullIfEmpty(dto.TravelNotes);
        e.NeedsVerification = dto.NeedsVerification;
        e.VerificationNotes = Text.NullIfEmpty(dto.VerificationNotes);
        e.HeroImageUrl = Text.NullIfEmpty(dto.HeroImageUrl);
        e.HeroImageAlt = Text.NullIfEmpty(dto.HeroImageAlt);
        e.IsFeatured = dto.IsFeatured;
        e.SortOrder = dto.SortOrder;
        e.Status = dto.Status;
    }

    private async Task<DestinationDetailDto> BuildDetailAsync(Destination d, bool publicOnly, CancellationToken ct)
    {
        var gallery = await db.GalleryItems.AsNoTracking()
            .Where(g => g.DestinationId == d.Id && (!publicOnly || g.IsPublished))
            .OrderBy(g => g.SortOrder).Select(Mappers.Gallery).ToListAsync(ct);
        var faqs = await db.Faqs.AsNoTracking()
            .Where(f => f.DestinationId == d.Id && (!publicOnly || f.IsPublished))
            .OrderBy(f => f.SortOrder).Select(Mappers.Faq).ToListAsync(ct);
        var tours = await db.Tours.AsNoTracking()
            .Where(t => t.DestinationId == d.Id && (!publicOnly || t.Status == PublishStatus.Published))
            .OrderBy(t => t.SortOrder).Select(Mappers.TourCard).ToListAsync(ct);

        return new DestinationDetailDto
        {
            Id = d.Id, Name = d.Name, Slug = d.Slug, Country = d.Country, Region = d.Region, Tagline = d.Tagline,
            Summary = d.Summary, Overview = d.Overview, BestTimeToVisit = d.BestTimeToVisit, Highlights = d.Highlights,
            Culture = d.Culture, SuggestedDuration = d.SuggestedDuration, TravelNotes = d.TravelNotes,
            NeedsVerification = d.NeedsVerification, VerificationNotes = publicOnly ? null : d.VerificationNotes,
            HeroImageUrl = d.HeroImageUrl, HeroImageAlt = d.HeroImageAlt, IsFeatured = d.IsFeatured,
            SortOrder = d.SortOrder, Status = d.Status, CreatedAt = d.CreatedAt, UpdatedAt = d.UpdatedAt,
            Gallery = gallery, Faqs = faqs, Tours = tours,
        };
    }
}
