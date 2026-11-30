using Vintage.Domain.Common;

namespace Vintage.Domain.Entities;

public class Enquiry : BaseEntity
{
    /// <summary>Human-friendly unique reference, e.g. NS-2611-7K3QX.</summary>
    public string Reference { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Country { get; set; } = "";
    public string? Phone { get; set; }
    public bool PhoneIsWhatsApp { get; set; }
    public int? DestinationId { get; set; }
    public Destination? Destination { get; set; }
    public int? TourId { get; set; }
    public Tour? Tour { get; set; }
    public string? PreferredDestinations { get; set; }
    public DateOnly? PreferredStartDate { get; set; }
    public DateOnly? PreferredEndDate { get; set; }
    public bool FlexibleDates { get; set; }
    public int Travellers { get; set; } = 1;
    public int? DurationDays { get; set; }
    public List<string> Interests { get; set; } = [];
    public string? BudgetRange { get; set; }
    public string? AccommodationPreference { get; set; }
    public string? Message { get; set; }
    public bool ConsentGiven { get; set; }
    public DateTime ConsentAt { get; set; }
    public EnquirySource Source { get; set; } = EnquirySource.Contact;
    public EnquiryStatus Status { get; set; } = EnquiryStatus.New;
    public DateOnly? FollowUpDate { get; set; }

    public ICollection<EnquiryNote> Notes { get; set; } = [];
}

public class EnquiryNote : BaseEntity
{
    public int EnquiryId { get; set; }
    public Enquiry? Enquiry { get; set; }
    public string Content { get; set; } = "";
    public string AuthorEmail { get; set; } = "";
}
