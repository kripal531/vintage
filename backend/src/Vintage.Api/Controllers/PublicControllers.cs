using System.Text;
using System.Xml;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Vintage.Application.Dtos;
using Vintage.Application.Services;

namespace Vintage.Api.Controllers;

// Public, read-only endpoints (plus enquiry submission). Only published content is ever returned here.

[ApiController, Route("api/destinations")]
public class DestinationsController(IDestinationService service) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<DestinationCardDto>> List([FromQuery] bool featured, CancellationToken ct) =>
        service.GetPublishedAsync(featured, ct);

    [HttpGet("{slug}")]
    public Task<DestinationDetailDto> Get(string slug, CancellationToken ct) => service.GetPublishedBySlugAsync(slug, ct);
}

[ApiController, Route("api/tours")]
public class ToursController(ITourService service, ICategoryService categories) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<TourCardDto>> List([FromQuery] TourQuery query, [FromQuery] bool featured, CancellationToken ct) =>
        service.GetPublishedAsync(query, featured, ct);

    [HttpGet("categories")]
    public Task<IReadOnlyList<CategoryDto>> Categories(CancellationToken ct) => categories.TourCategoriesAsync(true, ct);

    [HttpGet("{slug}")]
    public Task<TourDetailDto> Get(string slug, CancellationToken ct) => service.GetPublishedBySlugAsync(slug, ct);
}

[ApiController, Route("api/enquiries")]
public class EnquiriesController(IEnquiryService service) : ControllerBase
{
    /// <summary>Submit a trip enquiry. This is not a booking.</summary>
    [HttpPost, EnableRateLimiting("enquiries")]
    [ProducesResponseType<EnquiryConfirmationDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Submit(EnquiryCreateDto dto, CancellationToken ct)
    {
        // Honeypot field filled => almost certainly a bot. Respond as if accepted, store nothing.
        if (!string.IsNullOrEmpty(dto.Website))
            return StatusCode(201, new EnquiryConfirmationDto("NS-RECEIVED", DateTime.UtcNow, EnquiryService.ConfirmationMessage));
        var result = await service.SubmitAsync(dto, ct);
        return StatusCode(201, result);
    }
}

[ApiController, Route("api/blog")]
public class BlogController(IBlogService service, ICategoryService categories) : ControllerBase
{
    [HttpGet]
    public Task<Application.Common.PagedResult<BlogPostCardDto>> List([FromQuery] BlogQuery query, CancellationToken ct) =>
        service.GetPublishedAsync(query, ct);

    [HttpGet("categories")]
    public Task<IReadOnlyList<CategoryDto>> Categories(CancellationToken ct) => categories.BlogCategoriesAsync(true, ct);

    [HttpGet("{slug}")]
    public Task<BlogPostDetailDto> Get(string slug, CancellationToken ct) => service.GetPublishedBySlugAsync(slug, ct);
}

[ApiController, Route("api")]
public class SiteController(
    IFaqService faqs, ITestimonialService testimonials, IGalleryService gallery,
    ISiteContentService content, IDashboardService dashboard, IConfiguration config) : ControllerBase
{
    [HttpGet("faqs")]
    public Task<IReadOnlyList<FaqDto>> Faqs(CancellationToken ct) => faqs.GetPublishedAsync(ct);

    [HttpGet("testimonials")]
    public Task<IReadOnlyList<TestimonialDto>> Testimonials(CancellationToken ct) => testimonials.GetPublishedAsync(ct);

    [HttpGet("gallery")]
    public Task<IReadOnlyList<GalleryItemDto>> Gallery([FromQuery] GalleryQuery query, CancellationToken ct) =>
        gallery.GetPublishedAsync(query, ct);

    [HttpGet("gallery/themes")]
    public Task<IReadOnlyList<string>> Themes(CancellationToken ct) => gallery.ThemesAsync(ct);

    [HttpGet("pages/{slug}")]
    public Task<ContentPageDto> Page(string slug, CancellationToken ct) => content.GetPageAsync(slug, ct);

    [HttpGet("settings")]
    public Task<IReadOnlyDictionary<string, string>> Settings(CancellationToken ct) => content.PublicSettingsAsync(ct);

    /// <summary>XML sitemap of public pages, built from published content.</summary>
    [HttpGet("/sitemap.xml"), Produces("application/xml")]
    public async Task<IActionResult> Sitemap(CancellationToken ct)
    {
        var baseUrl = (config["Site:PublicUrl"] ?? "http://localhost:5173").TrimEnd('/');
        var entries = await dashboard.SitemapAsync(ct);
        var sb = new StringBuilder();
        using (var w = XmlWriter.Create(sb, new XmlWriterSettings { Indent = true, Encoding = Encoding.UTF8, Async = true }))
        {
            await w.WriteStartDocumentAsync();
            w.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");
            foreach (var e in entries)
            {
                w.WriteStartElement("url");
                w.WriteElementString("loc", baseUrl + e.Path);
                if (e.LastModified is { } lm) w.WriteElementString("lastmod", lm.ToString("yyyy-MM-dd"));
                w.WriteEndElement();
            }
            w.WriteEndElement();
        }
        return Content(sb.ToString().Replace("utf-16", "utf-8"), "application/xml", Encoding.UTF8);
    }
}
