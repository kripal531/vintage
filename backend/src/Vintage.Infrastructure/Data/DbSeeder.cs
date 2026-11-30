using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Vintage.Domain.Common;
using Vintage.Domain.Entities;

namespace Vintage.Infrastructure.Data;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Editor = "Editor";
}

/// <summary>
/// Seeds roles, the first admin account (from configuration) and DEMO content.
/// All demo content is clearly marked and must be replaced with Navneet's verified information before launch.
/// </summary>
public class DbSeeder(
    AppDbContext db,
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole> roles,
    IConfiguration config,
    ILogger<DbSeeder> logger)
{
    private const string DemoNote = "DEMO CONTENT - sample itinerary for layout and testing. Replace with Navneet's real itinerary before launch.";

    public async Task SeedAsync(CancellationToken ct = default)
    {
        foreach (var r in new[] { Roles.Admin, Roles.Editor })
            if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));

        await SeedAdminAsync();
        await SeedSettingsAsync(ct);
        await SeedPagesAsync(ct);
        if (config.GetValue("Seed:DemoContent", true) && !await db.Destinations.AnyAsync(ct))
            await SeedDemoContentAsync(ct);
    }

    private async Task SeedAdminAsync()
    {
        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            if (!(await users.GetUsersInRoleAsync(Roles.Admin)).Any())
                logger.LogWarning("No admin user exists. Set SeedAdmin:Email and SeedAdmin:Password (user-secrets) and restart to create one.");
            return;
        }
        if (await users.FindByEmailAsync(email) is not null) return;

        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, DisplayName = "Administrator" };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            logger.LogError("Could not create seed admin: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
            return;
        }
        await users.AddToRoleAsync(user, Roles.Admin);
        logger.LogInformation("Seed admin account created for {Email}", email);
    }

    private async Task SeedSettingsAsync(CancellationToken ct)
    {
        var defaults = new List<SiteSetting>
        {
            S("BusinessName", "Navneet Singh Journeys", "Business / brand name", "Brand", 1),
            S("Tagline", "Personally guided journeys across India, Nepal, Bhutan and Ladakh", "Tagline", "Brand", 2),
            S("HeroHeadline", "Journeys written in the margins of old maps", "Home hero headline", "Home", 1),
            S("HeroSubheadline", "Travel the Himalaya and the Indian subcontinent with Navneet Singh - a local guide who plans every route personally and travels it with you.", "Home hero sub-headline", "Home", 2),
            S("SiteNotice", "Preview site: destinations, itineraries and articles shown are sample content and will be confirmed by Navneet before launch.", "Site-wide notice banner (leave empty to hide)", "Home", 3),
            S("BusinessEmail", null, "Business email (owner to provide)", "Contact", 1),
            S("BusinessPhone", null, "Phone number incl. country code (owner to provide)", "Contact", 2),
            S("WhatsAppNumber", null, "WhatsApp number, digits only incl. country code (owner to provide)", "Contact", 3),
            S("BusinessAddress", null, "Public business address (optional - leave empty to hide)", "Contact", 4),
            S("ResponseTime", "Navneet aims to reply to every enquiry personally.", "Response-time note shown on forms", "Contact", 5),
            S("InstagramUrl", null, "Instagram URL", "Social", 1),
            S("FacebookUrl", null, "Facebook URL", "Social", 2),
            S("YouTubeUrl", null, "YouTube URL", "Social", 3),
            S("TripAdvisorUrl", null, "TripAdvisor URL", "Social", 4),
            S("LanguagesSpoken", null, "Languages Navneet speaks (owner to confirm, comma-separated)", "About", 1),
            S("GuidingExperience", null, "Verified guiding experience statement (owner to provide)", "About", 2),
            S("Licences", null, "Guide licences / registrations (owner to provide - shown only if filled)", "About", 3),
        };
        var existing = await db.SiteSettings.Select(s => s.Key).ToListAsync(ct);
        db.SiteSettings.AddRange(defaults.Where(d => !existing.Contains(d.Key)));
        await db.SaveChangesAsync(ct);

        static SiteSetting S(string key, string? value, string label, string group, int order) =>
            new() { Key = key, Value = value, Label = label, Group = group, SortOrder = order, IsPublic = true };
    }

    private async Task SeedPagesAsync(CancellationToken ct)
    {
        var pages = new List<ContentPage>
        {
            new()
            {
                Slug = "about", Title = "About Navneet",
                MetaDescription = "Meet Navneet Singh, a personal travel host guiding international travellers through India, Nepal, Bhutan and Ladakh.",
                Content = """
                ## A personal welcome
                Namaste, and welcome. I'm Navneet Singh. I plan and guide journeys for travellers from around the world who want to experience the Indian subcontinent and the Himalaya with someone who knows the roads, the seasons and the people.

                [Owner to complete: your personal story - where you grew up, how you started guiding, and what you love most about sharing these places.]

                ## How I travel with you
                - Every itinerary is planned personally, around your pace, interests and comfort.
                - Small groups and private journeys, so there is time for real conversations and unplanned moments.
                - Respect for local communities, sacred places and the environment.
                - Honest advice about seasons, distances, altitude and what to expect.

                ## Why travel with confidence
                You will be in contact with me directly from your first message to the end of your trip. I will help you understand practical matters such as visas, permits and travel conditions - though these are set by the authorities, can change, and must always be verified before each journey.

                [Owner to confirm: languages spoken, years of guiding experience, and any licences or registrations. These are shown only once confirmed.]
                """,
            },
            new()
            {
                Slug = "privacy", Title = "Privacy Policy",
                MetaDescription = "How enquiry information is collected, used and protected.",
                Content = """
                [DRAFT - to be reviewed by the business owner and, where appropriate, a legal adviser before launch.]

                ## What we collect
                When you send an enquiry we collect the details you provide: your name, email address, country, optional phone or WhatsApp number, travel preferences and your message.

                ## How we use it
                We use these details only to reply to your enquiry and to plan your trip if you choose to travel with us. We do not sell your information.

                ## How long we keep it
                [Owner to define the retention period.]

                ## Your choices
                You can ask us to see, correct or delete your information at any time by contacting us.

                ## Cookies and analytics
                This website does not use advertising cookies. If privacy-friendly analytics are added in future, this page will be updated first.
                """,
            },
            new()
            {
                Slug = "terms", Title = "Terms & Enquiry Conditions",
                MetaDescription = "Terms of use, enquiry and cancellation information.",
                Content = """
                [DRAFT - to be reviewed by the business owner before launch.]

                ## Enquiries are not bookings
                Sending an enquiry through this website does not create a booking, reservation or contract, and no payment is taken online. A trip is confirmed only when both parties agree a written itinerary and terms.

                ## Prices
                Any prices shown are indicative. Final prices depend on dates, group size, accommodation and availability, and are confirmed in writing.

                ## Travel conditions
                Border rules, visas, permits, transport and local conditions can change at short notice and must be verified before each trip. We cannot guarantee visa or permit approval, weather, wildlife sightings or specific outcomes.

                ## Cancellation
                [Owner to provide the cancellation and refund policy.]

                ## Travel insurance
                Comprehensive travel insurance is strongly recommended for all travellers, especially for trips at high altitude.
                """,
            },
        };
        var existing = await db.ContentPages.Select(p => p.Slug).ToListAsync(ct);
        db.ContentPages.AddRange(pages.Where(p => !existing.Contains(p.Slug)));
        await db.SaveChangesAsync(ct);
    }

    private async Task SeedDemoContentAsync(CancellationToken ct)
    {
        logger.LogInformation("Seeding demo content (marked as DEMO)");

        var cats = new[] { "Private", "Custom", "Cultural", "Nature", "Wildlife", "Heritage", "Spiritual", "Adventure" }
            .Select((n, i) => new TourCategory { Name = n, Slug = n.ToLowerInvariant(), SortOrder = i,
                Description = $"{n} journeys" }).ToList();
        db.TourCategories.AddRange(cats);

        const string verify = "Seasons, permits and entry rules are general guidance only - verify before publishing and before each trip.";
        var india = new Destination
        {
            Name = "India", Slug = "india", Country = "India", Region = "Rajasthan, the Golden Triangle and beyond",
            Tagline = "Forts, bazaars and living traditions",
            Summary = "From the Mughal monuments of Agra to the desert forts of Rajasthan, India rewards slow, curious travel with remarkable history, food and hospitality.",
            Overview = "India is vast and varied. A first journey often begins with the Golden Triangle - Delhi, Agra and Jaipur - and continues into Rajasthan's palace cities and desert towns.\n\nWe travel at an unhurried pace, balancing famous monuments with markets, home-cooked meals and quieter corners.",
            BestTimeToVisit = "For most of north India, October to March is generally the most comfortable period. April to June can be very hot, and the monsoon usually arrives between late June and September.",
            Highlights = ["Sunrise at the Taj Mahal", "Old Delhi's lanes and food", "The forts and palaces of Jaipur and Jodhpur", "Village life in rural Rajasthan"],
            Culture = "India's cultures, languages and faiths vary from region to region. Dress modestly at religious sites, remove shoes where requested, and ask before photographing people.",
            SuggestedDuration = "10 - 16 days", TravelNotes = "Most visitors need a visa arranged in advance. Requirements differ by nationality and change from time to time - please check official sources.",
            NeedsVerification = true, VerificationNotes = verify, IsFeatured = true, SortOrder = 1, Status = PublishStatus.Published,
        };
        var nepal = new Destination
        {
            Name = "Nepal", Slug = "nepal", Country = "Nepal", Region = "Kathmandu Valley, Pokhara and the Himalaya",
            Tagline = "Temples, trails and Himalayan views",
            Summary = "Medieval squares, prayer flags and some of the world's highest mountains - Nepal combines rich culture with gentle hikes and classic treks.",
            Overview = "The Kathmandu Valley holds an extraordinary concentration of temples and historic squares. Beyond it, Pokhara and the foothills offer lake views and walks among terraced villages.",
            BestTimeToVisit = "October to November and March to May are generally the most popular periods for clear views and trekking. Conditions vary by region and altitude.",
            Highlights = ["Durbar squares of the Kathmandu Valley", "Boudhanath and Swayambhunath stupas", "Sunrise over the Annapurna range", "Foothill village walks"],
            Culture = "Hindu and Buddhist traditions are interwoven. Walk clockwise around stupas and ask before entering temples.",
            SuggestedDuration = "8 - 14 days", TravelNotes = "Some trekking areas require permits. Rules change - verify current requirements before travel.",
            NeedsVerification = true, VerificationNotes = verify, IsFeatured = true, SortOrder = 2, Status = PublishStatus.Published,
        };
        var bhutan = new Destination
        {
            Name = "Bhutan", Slug = "bhutan", Country = "Bhutan", Region = "Paro, Thimphu and Punakha",
            Tagline = "The quiet Himalayan kingdom",
            Summary = "Fortress-monasteries, forested valleys and a deep respect for tradition make Bhutan one of the most distinctive places in the Himalaya.",
            Overview = "Bhutan welcomes visitors with a focus on sustainable, high-value tourism. Journeys typically include Paro, Thimphu and the Punakha valley.",
            BestTimeToVisit = "Spring (March to May) and autumn (September to November) are generally favoured for clearer skies and festivals.",
            Highlights = ["The hike to Paro Taktsang (Tiger's Nest)", "Punakha Dzong", "Traditional festivals (tshechu)", "Valley walks and farmhouse visits"],
            Culture = "Dress respectfully when visiting dzongs and temples - covered shoulders and long sleeves are expected.",
            SuggestedDuration = "6 - 10 days", TravelNotes = "Bhutan applies a daily Sustainable Development Fee for most visitors and has specific entry procedures. Check current rules before planning.",
            NeedsVerification = true, VerificationNotes = verify, IsFeatured = true, SortOrder = 3, Status = PublishStatus.Published,
        };
        var ladakh = new Destination
        {
            Name = "Ladakh", Slug = "ladakh", Country = "India", Region = "Leh, Nubra Valley and Pangong",
            Tagline = "High desert and ancient monasteries",
            Summary = "A high-altitude land of monasteries, mountain passes and wide skies, Ladakh is one of the most striking landscapes in the Himalaya.",
            Overview = "Leh is the gateway to Ladakh. Journeys usually begin with rest days to acclimatise before visiting monasteries, the Nubra Valley and high lakes.",
            BestTimeToVisit = "Generally June to September, when roads and passes are usually open. Winter travel is possible but specialised.",
            Highlights = ["Thiksey and Hemis monasteries", "Nubra Valley sand dunes", "Pangong Tso", "Village homestays"],
            Culture = "Ladakh is predominantly Buddhist with Muslim communities too. Turn prayer wheels clockwise and ask before photographing monks.",
            SuggestedDuration = "8 - 12 days", TravelNotes = "Leh is at roughly 3,500 m. Allow time to acclimatise and consult your doctor about altitude. Some areas require permits - verify current rules.",
            NeedsVerification = true, VerificationNotes = verify, IsFeatured = true, SortOrder = 4, Status = PublishStatus.Published,
        };
        db.Destinations.AddRange(india, nepal, bhutan, ladakh);
        await db.SaveChangesAsync(ct);

        Tour T(string title, string slug, Destination d, string cat, int days, string route, string summary,
            ActivityLevel level, string[] highlights, (string Title, string Desc, string? Night)[] itinerary) => new()
        {
            Title = title, Slug = slug, Destination = d, Category = cats.First(c => c.Name == cat),
            DurationDays = days, Route = route, Summary = summary, ActivityLevel = level,
            Description = DemoNote + "\n\n" + summary,
            Highlights = [.. highlights],
            Included = ["Personal guiding by Navneet", "Private ground transport", "Accommodation as agreed in your itinerary", "Daily breakfast"],
            Excluded = ["International flights", "Visas and permits fees", "Travel insurance", "Personal expenses and tips"],
            AccommodationNotes = "Characterful heritage hotels and comfortable guesthouses, chosen to suit your preferences - confirmed when planning.",
            Availability = AvailabilityStatus.OnRequest, PriceNote = "Price on request - depends on dates, group size and accommodation.",
            IsFeatured = true, Status = PublishStatus.Published,
            ItineraryDays = itinerary.Select((it, i) => new TourItineraryDay
                { DayNumber = i + 1, Title = it.Title, Description = it.Desc, Overnight = it.Night }).ToList(),
        };

        db.Tours.AddRange(
            T("Golden Triangle & Rajasthan Heritage", "golden-triangle-rajasthan-heritage", india, "Heritage", 12,
                "Delhi - Agra - Jaipur - Jodhpur - Udaipur",
                "A classic first journey through India's great monuments and Rajasthan's palace cities, at an unhurried pace.",
                ActivityLevel.Easy, ["Taj Mahal at sunrise", "Amber Fort", "Mehrangarh Fort", "Lake Pichola at dusk"],
                [("Arrive in Delhi", "Welcome meeting and an easy first evening.", "Delhi"),
                 ("Old & New Delhi", "Old Delhi lanes, Jama Masjid and Humayun's Tomb.", "Delhi"),
                 ("To Agra", "Drive to Agra; afternoon at Agra Fort.", "Agra"),
                 ("Taj Mahal & on to Jaipur", "Sunrise at the Taj Mahal, then drive to Jaipur via Fatehpur Sikri.", "Jaipur")]),
            T("Kathmandu Valley & Annapurna Foothills", "kathmandu-valley-annapurna-foothills", nepal, "Cultural", 9,
                "Kathmandu - Bhaktapur - Pokhara - Dhampus",
                "Temples and old royal cities, followed by gentle foothill walks with Himalayan views.",
                ActivityLevel.Moderate, ["Bhaktapur Durbar Square", "Boudhanath Stupa", "Phewa Lake", "Village walk to Dhampus"],
                [("Arrive in Kathmandu", "Welcome and a gentle walk around Thamel.", "Kathmandu"),
                 ("Kathmandu's sacred sites", "Swayambhunath, Pashupatinath and Boudhanath.", "Kathmandu"),
                 ("Bhaktapur", "A day in the best-preserved of the valley's royal cities.", "Bhaktapur")]),
            T("Bhutan: Dzongs & Valleys", "bhutan-dzongs-and-valleys", bhutan, "Spiritual", 7,
                "Paro - Thimphu - Punakha - Paro",
                "A reflective journey through Bhutan's fortress-monasteries, forested valleys and the hike to Tiger's Nest.",
                ActivityLevel.Moderate, ["Paro Taktsang hike", "Punakha Dzong", "Dochula Pass", "Thimphu's weekend market"],
                [("Arrive in Paro", "Scenic flight and transfer; visit Paro Rinpung Dzong.", "Paro"),
                 ("To Thimphu", "Explore the capital's monuments and crafts.", "Thimphu")]),
            T("Ladakh: Monasteries & High Passes", "ladakh-monasteries-high-passes", ladakh, "Adventure", 10,
                "Leh - Nubra Valley - Pangong Tso - Leh",
                "High-desert landscapes, centuries-old monasteries and mountain lakes, with time to acclimatise built in.",
                ActivityLevel.Challenging, ["Thiksey Monastery at dawn", "Nubra Valley", "Pangong Tso", "Village homestay"],
                [("Arrive in Leh", "Rest and acclimatise - a deliberately quiet day.", "Leh"),
                 ("Leh at an easy pace", "Short walks to Leh Palace and Shanti Stupa.", "Leh"),
                 ("Indus Valley monasteries", "Thiksey, Hemis and Shey.", "Leh")]));

        var blogCats = new[] { "Culture & Etiquette", "Packing", "Seasons", "Responsible Travel", "Permits & Transport" }
            .Select(n => new BlogCategory { Name = n, Slug = Application.Common.Text.Slugify(n) }).ToList();
        db.BlogCategories.AddRange(blogCats);

        var now = DateTime.UtcNow;
        db.BlogPosts.AddRange(
            new BlogPost
            {
                Title = "Temple etiquette: a short guide for first-time visitors", Slug = "temple-etiquette-guide",
                Category = blogCats[0], Status = PublishStatus.Published, PublishedAt = now.AddDays(-12),
                Excerpt = "Simple courtesies that will help you feel at ease in temples, monasteries and gurdwaras across the region.",
                Content = "[DEMO ARTICLE - review before launch]\n\n## Before you enter\nRemove your shoes where others have, and cover shoulders and knees. Some places ask visitors to cover their heads - scarves are often provided.\n\n## Inside\n- Walk clockwise around stupas and prayer wheels.\n- Ask before taking photographs, especially of people at prayer.\n- Do not point your feet towards shrines or touch religious objects without invitation.\n\n## Above all\nFollow the lead of local visitors, and when in doubt, simply ask. People are almost always glad to help.",
            },
            new BlogPost
            {
                Title = "Packing for the Himalaya: layers, not luggage", Slug = "packing-for-the-himalaya",
                Category = blogCats[1], Status = PublishStatus.Published, PublishedAt = now.AddDays(-6),
                Excerpt = "Mountain weather changes quickly. A small set of good layers will serve you better than a heavy suitcase.",
                Content = "[DEMO ARTICLE - review before launch]\n\n## The layering principle\nA base layer, a warm mid-layer and a windproof, waterproof shell will cover most conditions.\n\n## Essentials\n- Comfortable, broken-in walking shoes\n- Sun hat, sunglasses and high-SPF sunscreen\n- A reusable water bottle\n- A small first-aid kit and any personal medication\n\n## At altitude\nNights can be very cold even in summer. Pack a warm hat and gloves, and talk to your doctor about altitude before you travel.",
            },
            new BlogPost
            {
                Title = "Travelling responsibly in mountain communities", Slug = "travelling-responsibly-mountain-communities",
                Category = blogCats[3], Status = PublishStatus.Published, PublishedAt = now.AddDays(-2),
                Excerpt = "Small choices - where you stay, what you buy, how you use water - make a real difference to the places we visit.",
                Content = "[DEMO ARTICLE - review before launch]\n\n## Stay local\nFamily-run guesthouses and homestays keep more of your spending in the community.\n\n## Use less\nWater and fuel are precious in high, dry regions. Refill bottles rather than buying plastic, and take your rubbish back with you.\n\n## Be a good guest\nLearn a few words of greeting, dress respectfully and ask before photographing people.",
            });

        db.Faqs.AddRange(
            new Faq { Topic = "Planning", SortOrder = 1, IsPublished = true, Question = "Is sending an enquiry the same as booking?",
                Answer = "No. An enquiry simply starts a conversation. Nothing is booked and no payment is taken until we have agreed a written itinerary and terms together." },
            new Faq { Topic = "Planning", SortOrder = 2, IsPublished = true, Question = "Can you create a completely custom trip?",
                Answer = "Yes. Most journeys are tailored to each traveller's interests, pace and dates. The itineraries on this site are starting points." },
            new Faq { Topic = "Practical", SortOrder = 1, IsPublished = true, Question = "Will you arrange my visa or permits?",
                Answer = "We can advise on what is usually required and help with permits where they are arranged locally. Visas and permits are issued by the authorities, rules can change, and approval cannot be guaranteed - please always verify current requirements." },
            new Faq { Topic = "Practical", SortOrder = 2, IsPublished = true, Question = "Do I need travel insurance?",
                Answer = "Comprehensive travel insurance is strongly recommended, and is essential for trips at high altitude. Please check that your policy covers the activities and altitudes on your itinerary." },
            new Faq { Topic = "Practical", SortOrder = 3, IsPublished = true, Question = "What about altitude in Ladakh?",
                Answer = "Leh sits at roughly 3,500 m. Itineraries build in rest days to acclimatise. Please speak to your doctor before travelling to high altitude.", Destination = ladakh });

        // An unpublished example showing the review workflow. It is NOT a real review and cannot be published until verified.
        db.Testimonials.Add(new Testimonial
        {
            GuestName = "EXAMPLE - replace with a real guest", GuestCountry = "-", TripName = "Example only",
            Content = "This is a placeholder showing how a guest review appears in the admin area. Delete it and add genuine reviews only.",
            IsVerified = false, IsPublished = false,
        });

        await db.SaveChangesAsync(ct);
    }
}
