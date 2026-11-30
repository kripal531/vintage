using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vintage.Application.Abstractions;
using Vintage.Application.Common;
using Vintage.Application.Dtos;
using Vintage.Domain.Common;
using Vintage.Domain.Entities;

namespace Vintage.Application.Services;

public interface IEnquiryService
{
    Task<EnquiryConfirmationDto> SubmitAsync(EnquiryCreateDto dto, CancellationToken ct);
    Task<PagedResult<EnquiryListItemDto>> ListAsync(EnquiryQuery query, CancellationToken ct);
    Task<EnquiryDetailDto> GetAsync(int id, CancellationToken ct);
    Task<EnquiryDetailDto> UpdateAsync(int id, EnquiryUpdateDto dto, CancellationToken ct);
    Task<EnquiryNoteDto> AddNoteAsync(int id, string content, string authorEmail, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}

public class EnquiryService(IAppDbContext db, IEmailSender email, ILogger<EnquiryService> logger) : IEnquiryService
{
    public const string ConfirmationMessage =
        "Thank you - your enquiry has been received. Navneet will personally reply by email, usually within a few days. " +
        "Please note this is an enquiry only: it is not a confirmed booking and no payment has been taken.";

    public async Task<EnquiryConfirmationDto> SubmitAsync(EnquiryCreateDto dto, CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();
        if (!dto.ConsentGiven)
            errors["consentGiven"] = ["Please confirm you agree to us storing your details to reply to this enquiry."];
        if (dto.PreferredStartDate is { } s && dto.PreferredEndDate is { } e && e < s)
            errors["preferredEndDate"] = ["The end date must be on or after the start date."];
        if (dto.PreferredStartDate is { } start && start < DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)))
            errors["preferredStartDate"] = ["The preferred start date cannot be in the past."];

        Destination? destination = null;
        Tour? tour = null;
        if (dto.DestinationId is int destId)
        {
            destination = await db.Destinations.AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == destId && d.Status == PublishStatus.Published, ct);
            if (destination is null) errors["destinationId"] = ["Selected destination is not available."];
        }
        if (dto.TourId is int tourId)
        {
            tour = await db.Tours.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == tourId && t.Status == PublishStatus.Published, ct);
            if (tour is null) errors["tourId"] = ["Selected tour is not available."];
        }
        if (errors.Count > 0) throw new AppValidationException(errors);

        var now = DateTime.UtcNow;
        var enquiry = new Enquiry
        {
            Reference = await GenerateReferenceAsync(now, ct),
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Country = dto.Country.Trim(),
            Phone = Text.NullIfEmpty(dto.Phone),
            PhoneIsWhatsApp = dto.PhoneIsWhatsApp && !string.IsNullOrWhiteSpace(dto.Phone),
            DestinationId = destination?.Id ?? tour?.DestinationId,
            TourId = tour?.Id,
            PreferredDestinations = Text.NullIfEmpty(dto.PreferredDestinations),
            PreferredStartDate = dto.PreferredStartDate,
            PreferredEndDate = dto.PreferredEndDate,
            FlexibleDates = dto.FlexibleDates,
            Travellers = dto.Travellers,
            DurationDays = dto.DurationDays,
            Interests = Text.CleanList(dto.Interests).Select(i => i.Length > 60 ? i[..60] : i).ToList(),
            BudgetRange = Text.NullIfEmpty(dto.BudgetRange),
            AccommodationPreference = Text.NullIfEmpty(dto.AccommodationPreference),
            Message = Text.NullIfEmpty(dto.Message),
            ConsentGiven = true,
            ConsentAt = now,
            Source = dto.Source,
            Status = EnquiryStatus.New,
        };
        db.Enquiries.Add(enquiry);
        await db.SaveChangesAsync(ct);
        logger.LogInformation("Enquiry {Reference} received via {Source}", enquiry.Reference, enquiry.Source);

        // Email is best-effort: the enquiry is already saved, so delivery failures never fail the request.
        await email.SendAsync(enquiry.Email, $"We have received your enquiry ({enquiry.Reference})",
            BuildAcknowledgement(enquiry, destination?.Name, tour?.Title), ct);
        await email.SendToAdminAsync($"New enquiry {enquiry.Reference} from {enquiry.Name} ({enquiry.Country})",
            BuildAdminNotification(enquiry, destination?.Name, tour?.Title), ct);

        return new EnquiryConfirmationDto(enquiry.Reference, enquiry.CreatedAt, ConfirmationMessage);
    }

    public async Task<PagedResult<EnquiryListItemDto>> ListAsync(EnquiryQuery query, CancellationToken ct)
    {
        var q = db.Enquiries.AsNoTracking();
        if (query.Status is not null) q = q.Where(e => e.Status == query.Status);
        if (query.From is { } from)
        {
            var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(e => e.CreatedAt >= fromUtc);
        }
        if (query.To is { } to)
        {
            var toUtc = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            q = q.Where(e => e.CreatedAt < toUtc);
        }
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim().ToLower();
            q = q.Where(e => e.Reference.ToLower().Contains(s) || e.Name.ToLower().Contains(s) ||
                             e.Email.Contains(s) || e.Country.ToLower().Contains(s));
        }
        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(e => e.CreatedAt).Skip(query.Skip).Take(query.PageSize)
            .Select(Mappers.EnquiryListItem).ToListAsync(ct);
        return new(items, query.Page, query.PageSize, total);
    }

    public async Task<EnquiryDetailDto> GetAsync(int id, CancellationToken ct)
    {
        var e = await db.Enquiries.AsNoTracking()
            .Include(x => x.Destination).Include(x => x.Tour).Include(x => x.Notes)
            .FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException("Enquiry not found.");
        return new EnquiryDetailDto
        {
            Id = e.Id, Reference = e.Reference, Name = e.Name, Email = e.Email, Country = e.Country, Phone = e.Phone,
            PhoneIsWhatsApp = e.PhoneIsWhatsApp, DestinationId = e.DestinationId, DestinationName = e.Destination?.Name,
            TourId = e.TourId, TourTitle = e.Tour?.Title, PreferredDestinations = e.PreferredDestinations,
            PreferredStartDate = e.PreferredStartDate, PreferredEndDate = e.PreferredEndDate,
            FlexibleDates = e.FlexibleDates, Travellers = e.Travellers, DurationDays = e.DurationDays,
            Interests = e.Interests, BudgetRange = e.BudgetRange, AccommodationPreference = e.AccommodationPreference,
            Message = e.Message, ConsentGiven = e.ConsentGiven, ConsentAt = e.ConsentAt, Source = e.Source,
            Status = e.Status, FollowUpDate = e.FollowUpDate, CreatedAt = e.CreatedAt, UpdatedAt = e.UpdatedAt,
            Notes = e.Notes.OrderByDescending(n => n.CreatedAt)
                .Select(n => new EnquiryNoteDto(n.Id, n.Content, n.AuthorEmail, n.CreatedAt)).ToList(),
        };
    }

    public async Task<EnquiryDetailDto> UpdateAsync(int id, EnquiryUpdateDto dto, CancellationToken ct)
    {
        var e = await db.Enquiries.FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException("Enquiry not found.");
        e.Status = dto.Status;
        e.FollowUpDate = dto.FollowUpDate;
        await db.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<EnquiryNoteDto> AddNoteAsync(int id, string content, string authorEmail, CancellationToken ct)
    {
        if (!await db.Enquiries.AnyAsync(x => x.Id == id, ct)) throw new NotFoundException("Enquiry not found.");
        var note = new EnquiryNote { EnquiryId = id, Content = content.Trim(), AuthorEmail = authorEmail };
        db.EnquiryNotes.Add(note);
        await db.SaveChangesAsync(ct);
        return new EnquiryNoteDto(note.Id, note.Content, note.AuthorEmail, note.CreatedAt);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var e = await db.Enquiries.FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException("Enquiry not found.");
        db.Enquiries.Remove(e); // notes cascade - used for privacy / data-deletion requests
        await db.SaveChangesAsync(ct);
    }

    private async Task<string> GenerateReferenceAsync(DateTime now, CancellationToken ct)
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var reference = $"NS-{now:yyMM}-{Text.RandomCode(5)}";
            if (!await db.Enquiries.AnyAsync(e => e.Reference == reference, ct)) return reference;
        }
        throw new InvalidOperationException("Could not generate a unique enquiry reference.");
    }

    private static string BuildAcknowledgement(Enquiry e, string? destination, string? tour)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Dear {e.Name},").AppendLine()
          .AppendLine("Thank you for getting in touch. Your travel enquiry has been received and Navneet will reply personally.")
          .AppendLine().AppendLine($"Your enquiry reference: {e.Reference}");
        if (tour is not null) sb.AppendLine($"Journey: {tour}");
        if (destination is not null) sb.AppendLine($"Destination: {destination}");
        sb.AppendLine().AppendLine("Please note: this is an enquiry only. It is not a confirmed booking or reservation, and no payment has been taken.")
          .AppendLine("Border rules, permits, transport and local conditions can change and will be confirmed while planning your trip.")
          .AppendLine().AppendLine("Warm regards,").AppendLine("Navneet Singh");
        return sb.ToString();
    }

    private static string BuildAdminNotification(Enquiry e, string? destination, string? tour)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Reference: {e.Reference}")
          .AppendLine($"Name: {e.Name}").AppendLine($"Email: {e.Email}").AppendLine($"Country: {e.Country}")
          .AppendLine($"Phone: {e.Phone ?? "-"}{(e.PhoneIsWhatsApp ? " (WhatsApp)" : "")}")
          .AppendLine($"Source: {e.Source}")
          .AppendLine($"Tour: {tour ?? "-"}").AppendLine($"Destination: {destination ?? e.PreferredDestinations ?? "-"}")
          .AppendLine($"Dates: {e.PreferredStartDate?.ToString("yyyy-MM-dd") ?? "?"} to {e.PreferredEndDate?.ToString("yyyy-MM-dd") ?? "?"}{(e.FlexibleDates ? " (flexible)" : "")}")
          .AppendLine($"Travellers: {e.Travellers}").AppendLine($"Duration: {e.DurationDays?.ToString() ?? "-"} days")
          .AppendLine($"Interests: {(e.Interests.Count > 0 ? string.Join(", ", e.Interests) : "-")}")
          .AppendLine($"Budget: {e.BudgetRange ?? "-"}").AppendLine($"Accommodation: {e.AccommodationPreference ?? "-"}")
          .AppendLine().AppendLine("Message:").AppendLine(e.Message ?? "-");
        return sb.ToString();
    }
}
