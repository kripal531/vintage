using Microsoft.EntityFrameworkCore;
using Vintage.Application.Abstractions;
using Vintage.Application.Common;
using Vintage.Application.Dtos;
using Vintage.Domain.Common;
using Vintage.Domain.Entities;

namespace Vintage.Application.Services;

public interface ITourService
{
    Task<IReadOnlyList<TourCardDto>> GetPublishedAsync(TourQuery query, bool featuredOnly, CancellationToken ct);
    Task<TourDetailDto> GetPublishedBySlugAsync(string slug, CancellationToken ct);
    Task<PagedResult<TourAdminListItemDto>> AdminListAsync(PageQuery query, PublishStatus? status, CancellationToken ct);
    Task<TourDetailDto> GetByIdAsync(int id, CancellationToken ct);
    Task<TourDetailDto> CreateAsync(TourUpsertDto dto, CancellationToken ct);
    Task<TourDetailDto> UpdateAsync(int id, TourUpsertDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<LookupDto>> LookupAsync(CancellationToken ct);
}

public class TourService(IAppDbContext db) : ITourService
{
    public async Task<IReadOnlyList<TourCardDto>> GetPublishedAsync(TourQuery query, bool featuredOnly, CancellationToken ct)
    {
        var q = db.Tours.AsNoTracking().Where(t => t.Status == PublishStatus.Published);
        if (featuredOnly) q = q.Where(t => t.IsFeatured);
        if (!string.IsNullOrWhiteSpace(query.Destination)) q = q.Where(t => t.Destination!.Slug == query.Destination);
        if (!string.IsNullOrWhiteSpace(query.Category)) q = q.Where(t => t.Category!.Slug == query.Category);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(t => t.Title.ToLower().Contains(s) || t.Summary.ToLower().Contains(s));
        }
        return await q.OrderBy(t => t.SortOrder).ThenBy(t => t.Title).Select(Mappers.TourCard).ToListAsync(ct);
    }

    public async Task<TourDetailDto> GetPublishedBySlugAsync(string slug, CancellationToken ct)
    {
        var tour = await LoadAsync(db.Tours.Where(t => t.Slug == slug && t.Status == PublishStatus.Published), ct);
        return await BuildDetailAsync(tour, publicOnly: true, ct);
    }

    public async Task<PagedResult<TourAdminListItemDto>> AdminListAsync(PageQuery query, PublishStatus? status, CancellationToken ct)
    {
        var q = db.Tours.AsNoTracking();
        if (status is not null) q = q.Where(t => t.Status == status);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(t => t.Title.ToLower().Contains(s) || (t.Route != null && t.Route.ToLower().Contains(s)));
        }
        var total = await q.CountAsync(ct);
        var items = await q.OrderBy(t => t.SortOrder).ThenBy(t => t.Title).Skip(query.Skip).Take(query.PageSize)
            .Select(t => new TourAdminListItemDto(t.Id, t.Title, t.Slug, t.DurationDays,
                t.Destination != null ? t.Destination.Name : null, t.Category != null ? t.Category.Name : null,
                t.Status, t.Availability, t.IsFeatured, t.UpdatedAt))
            .ToListAsync(ct);
        return new(items, query.Page, query.PageSize, total);
    }

    public async Task<TourDetailDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var tour = await LoadAsync(db.Tours.Where(t => t.Id == id), ct);
        return await BuildDetailAsync(tour, publicOnly: false, ct);
    }

    public async Task<TourDetailDto> CreateAsync(TourUpsertDto dto, CancellationToken ct)
    {
        var entity = new Tour();
        await ApplyAsync(entity, dto, ct);
        db.Tours.Add(entity);
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(entity.Id, ct);
    }

    public async Task<TourDetailDto> UpdateAsync(int id, TourUpsertDto dto, CancellationToken ct)
    {
        var entity = await db.Tours.Include(t => t.ItineraryDays).FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tour not found.");
        await ApplyAsync(entity, dto, ct);
        await db.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await db.Tours.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tour not found.");
        db.Tours.Remove(entity); // itinerary days cascade; gallery items and enquiries are kept (FK set to NULL)
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<LookupDto>> LookupAsync(CancellationToken ct) =>
        await db.Tours.AsNoTracking().OrderBy(t => t.Title).Select(t => new LookupDto(t.Id, t.Title)).ToListAsync(ct);

    private async Task<Tour> LoadAsync(IQueryable<Tour> q, CancellationToken ct) =>
        await q.AsNoTracking().Include(t => t.Destination).Include(t => t.Category).Include(t => t.ItineraryDays)
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Tour not found.");

    private async Task ApplyAsync(Tour e, TourUpsertDto dto, CancellationToken ct)
    {
        var slug = Text.ResolveSlug(dto.Slug, dto.Title);
        if (await db.Tours.AnyAsync(x => x.Slug == slug && x.Id != e.Id, ct))
            throw new ConflictException($"Another tour already uses the URL slug '{slug}'.");
        if (dto.DestinationId is int destId && !await db.Destinations.AnyAsync(d => d.Id == destId, ct))
            throw new AppValidationException("destinationId", "Selected destination does not exist.");
        if (dto.CategoryId is int catId && !await db.TourCategories.AnyAsync(c => c.Id == catId, ct))
            throw new AppValidationException("categoryId", "Selected category does not exist.");

        var days = (dto.Itinerary ?? []).OrderBy(d => d.DayNumber).ToList();
        if (days.Select(d => d.DayNumber).Distinct().Count() != days.Count)
            throw new AppValidationException("itinerary", "Each itinerary day number must be unique.");

        e.Title = dto.Title.Trim();
        e.Slug = slug;
        e.Summary = dto.Summary.Trim();
        e.Description = Text.NullIfEmpty(dto.Description);
        e.DurationDays = dto.DurationDays;
        e.Route = Text.NullIfEmpty(dto.Route);
        e.Highlights = Text.CleanList(dto.Highlights);
        e.Included = Text.CleanList(dto.Included);
        e.Excluded = Text.CleanList(dto.Excluded);
        e.AccommodationNotes = Text.NullIfEmpty(dto.AccommodationNotes);
        e.ActivityLevel = dto.ActivityLevel;
        e.PriceFrom = dto.PriceFrom;
        e.PriceCurrency = dto.PriceFrom is null ? null : Text.NullIfEmpty(dto.PriceCurrency)?.ToUpperInvariant();
        e.PriceNote = Text.NullIfEmpty(dto.PriceNote);
        e.Availability = dto.Availability;
        e.HeroImageUrl = Text.NullIfEmpty(dto.HeroImageUrl);
        e.HeroImageAlt = Text.NullIfEmpty(dto.HeroImageAlt);
        e.IsFeatured = dto.IsFeatured;
        e.SortOrder = dto.SortOrder;
        e.Status = dto.Status;
        e.DestinationId = dto.DestinationId;
        e.CategoryId = dto.CategoryId;

        // Replace the itinerary wholesale - simple and keeps day numbers consistent.
        foreach (var old in e.ItineraryDays.ToList()) db.TourItineraryDays.Remove(old);
        e.ItineraryDays.Clear();
        foreach (var d in days)
            e.ItineraryDays.Add(new TourItineraryDay
            {
                DayNumber = d.DayNumber, Title = d.Title.Trim(), Description = Text.NullIfEmpty(d.Description),
                Overnight = Text.NullIfEmpty(d.Overnight), Meals = Text.NullIfEmpty(d.Meals),
            });
    }

    private async Task<TourDetailDto> BuildDetailAsync(Tour t, bool publicOnly, CancellationToken ct)
    {
        var gallery = await db.GalleryItems.AsNoTracking()
            .Where(g => g.TourId == t.Id && (!publicOnly || g.IsPublished))
            .OrderBy(g => g.SortOrder).Select(Mappers.Gallery).ToListAsync(ct);

        var destinationVisible = t.Destination is not null && (!publicOnly || t.Destination.Status == PublishStatus.Published);
        return new TourDetailDto
        {
            Id = t.Id, Title = t.Title, Slug = t.Slug, Summary = t.Summary, Description = t.Description,
            DurationDays = t.DurationDays, Route = t.Route, Highlights = t.Highlights, Included = t.Included,
            Excluded = t.Excluded, AccommodationNotes = t.AccommodationNotes, ActivityLevel = t.ActivityLevel,
            PriceFrom = t.PriceFrom, PriceCurrency = t.PriceCurrency, PriceNote = t.PriceNote,
            Availability = t.Availability, HeroImageUrl = t.HeroImageUrl, HeroImageAlt = t.HeroImageAlt,
            IsFeatured = t.IsFeatured, SortOrder = t.SortOrder, Status = t.Status,
            DestinationId = t.DestinationId,
            DestinationName = t.Destination?.Name,
            DestinationSlug = destinationVisible ? t.Destination!.Slug : null,
            CategoryId = t.CategoryId, CategoryName = t.Category?.Name, CategorySlug = t.Category?.Slug,
            CreatedAt = t.CreatedAt, UpdatedAt = t.UpdatedAt,
            Itinerary = t.ItineraryDays.OrderBy(d => d.DayNumber).Select(d => new ItineraryDayDto
            {
                DayNumber = d.DayNumber, Title = d.Title, Description = d.Description, Overnight = d.Overnight, Meals = d.Meals,
            }).ToList(),
            Gallery = gallery,
        };
    }
}
