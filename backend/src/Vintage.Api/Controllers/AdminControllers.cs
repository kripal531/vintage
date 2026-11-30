using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vintage.Api.Infrastructure;
using Vintage.Application.Abstractions;
using Vintage.Application.Common;
using Vintage.Application.Dtos;
using Vintage.Application.Services;
using Vintage.Domain.Common;

namespace Vintage.Api.Controllers.Admin;

// Protected admin endpoints. Every controller requires an authenticated user with an admin/editor role.

[ApiController, Route("api/admin/dashboard"), Authorize(Policy = Policies.ManageContent)]
public class AdminDashboardController(IDashboardService service) : ControllerBase
{
    [HttpGet] public Task<DashboardDto> Get(CancellationToken ct) => service.GetAsync(ct);
}

[ApiController, Route("api/admin/destinations"), Authorize(Policy = Policies.ManageContent)]
public class AdminDestinationsController(IDestinationService service) : ControllerBase
{
    [HttpGet] public Task<PagedResult<DestinationAdminListItemDto>> List([FromQuery] PageQuery q, [FromQuery] PublishStatus? status, CancellationToken ct) => service.AdminListAsync(q, status, ct);
    [HttpGet("lookup")] public Task<IReadOnlyList<LookupDto>> Lookup(CancellationToken ct) => service.LookupAsync(ct);
    [HttpGet("{id:int}")] public Task<DestinationDetailDto> Get(int id, CancellationToken ct) => service.GetByIdAsync(id, ct);
    [HttpPost] public async Task<IActionResult> Create(DestinationUpsertDto dto, CancellationToken ct) { var r = await service.CreateAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = r.Id }, r); }
    [HttpPut("{id:int}")] public Task<DestinationDetailDto> Update(int id, DestinationUpsertDto dto, CancellationToken ct) => service.UpdateAsync(id, dto, ct);
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/admin/tours"), Authorize(Policy = Policies.ManageContent)]
public class AdminToursController(ITourService service) : ControllerBase
{
    [HttpGet] public Task<PagedResult<TourAdminListItemDto>> List([FromQuery] PageQuery q, [FromQuery] PublishStatus? status, CancellationToken ct) => service.AdminListAsync(q, status, ct);
    [HttpGet("lookup")] public Task<IReadOnlyList<LookupDto>> Lookup(CancellationToken ct) => service.LookupAsync(ct);
    [HttpGet("{id:int}")] public Task<TourDetailDto> Get(int id, CancellationToken ct) => service.GetByIdAsync(id, ct);
    [HttpPost] public async Task<IActionResult> Create(TourUpsertDto dto, CancellationToken ct) { var r = await service.CreateAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = r.Id }, r); }
    [HttpPut("{id:int}")] public Task<TourDetailDto> Update(int id, TourUpsertDto dto, CancellationToken ct) => service.UpdateAsync(id, dto, ct);
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/admin/categories"), Authorize(Policy = Policies.ManageContent)]
public class AdminCategoriesController(ICategoryService service) : ControllerBase
{
    [HttpGet("tours")] public Task<IReadOnlyList<CategoryDto>> Tours(CancellationToken ct) => service.TourCategoriesAsync(false, ct);
    [HttpPost("tours")] public Task<CategoryDto> CreateTour(CategoryUpsertDto dto, CancellationToken ct) => service.SaveTourCategoryAsync(null, dto, ct);
    [HttpPut("tours/{id:int}")] public Task<CategoryDto> UpdateTour(int id, CategoryUpsertDto dto, CancellationToken ct) => service.SaveTourCategoryAsync(id, dto, ct);
    [HttpDelete("tours/{id:int}")] public async Task<IActionResult> DeleteTour(int id, CancellationToken ct) { await service.DeleteTourCategoryAsync(id, ct); return NoContent(); }

    [HttpGet("blog")] public Task<IReadOnlyList<CategoryDto>> Blog(CancellationToken ct) => service.BlogCategoriesAsync(false, ct);
    [HttpPost("blog")] public Task<CategoryDto> CreateBlog(CategoryUpsertDto dto, CancellationToken ct) => service.SaveBlogCategoryAsync(null, dto, ct);
    [HttpPut("blog/{id:int}")] public Task<CategoryDto> UpdateBlog(int id, CategoryUpsertDto dto, CancellationToken ct) => service.SaveBlogCategoryAsync(id, dto, ct);
    [HttpDelete("blog/{id:int}")] public async Task<IActionResult> DeleteBlog(int id, CancellationToken ct) { await service.DeleteBlogCategoryAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/admin/enquiries"), Authorize(Policy = Policies.ManageEnquiries)]
public class AdminEnquiriesController(IEnquiryService service) : ControllerBase
{
    [HttpGet] public Task<PagedResult<EnquiryListItemDto>> List([FromQuery] EnquiryQuery q, CancellationToken ct) => service.ListAsync(q, ct);
    [HttpGet("{id:int}")] public Task<EnquiryDetailDto> Get(int id, CancellationToken ct) => service.GetAsync(id, ct);
    [HttpPut("{id:int}")] public Task<EnquiryDetailDto> Update(int id, EnquiryUpdateDto dto, CancellationToken ct) => service.UpdateAsync(id, dto, ct);
    [HttpPost("{id:int}/notes")]
    public Task<EnquiryNoteDto> AddNote(int id, EnquiryNoteCreateDto dto, CancellationToken ct) =>
        service.AddNoteAsync(id, dto.Content, User.FindFirst(JwtRegisteredClaimNames.Email)?.Value ?? "unknown", ct);
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/admin/testimonials"), Authorize(Policy = Policies.ManageContent)]
public class AdminTestimonialsController(ITestimonialService service) : ControllerBase
{
    [HttpGet] public Task<IReadOnlyList<TestimonialDto>> List(CancellationToken ct) => service.AdminListAsync(ct);
    [HttpGet("{id:int}")] public Task<TestimonialDto> Get(int id, CancellationToken ct) => service.GetAsync(id, ct);
    [HttpPost] public Task<TestimonialDto> Create(TestimonialUpsertDto dto, CancellationToken ct) => service.SaveAsync(null, dto, ct);
    [HttpPut("{id:int}")] public Task<TestimonialDto> Update(int id, TestimonialUpsertDto dto, CancellationToken ct) => service.SaveAsync(id, dto, ct);
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/admin/blog"), Authorize(Policy = Policies.ManageContent)]
public class AdminBlogController(IBlogService service) : ControllerBase
{
    [HttpGet] public Task<PagedResult<BlogPostAdminListItemDto>> List([FromQuery] PageQuery q, [FromQuery] PublishStatus? status, CancellationToken ct) => service.AdminListAsync(q, status, ct);
    [HttpGet("{id:int}")] public Task<BlogPostDetailDto> Get(int id, CancellationToken ct) => service.GetByIdAsync(id, ct);
    [HttpPost] public Task<BlogPostDetailDto> Create(BlogPostUpsertDto dto, CancellationToken ct) => service.SaveAsync(null, dto, ct);
    [HttpPut("{id:int}")] public Task<BlogPostDetailDto> Update(int id, BlogPostUpsertDto dto, CancellationToken ct) => service.SaveAsync(id, dto, ct);
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/admin/faqs"), Authorize(Policy = Policies.ManageContent)]
public class AdminFaqsController(IFaqService service) : ControllerBase
{
    [HttpGet] public Task<IReadOnlyList<FaqDto>> List(CancellationToken ct) => service.AdminListAsync(ct);
    [HttpGet("{id:int}")] public Task<FaqDto> Get(int id, CancellationToken ct) => service.GetAsync(id, ct);
    [HttpPost] public Task<FaqDto> Create(FaqUpsertDto dto, CancellationToken ct) => service.SaveAsync(null, dto, ct);
    [HttpPut("{id:int}")] public Task<FaqDto> Update(int id, FaqUpsertDto dto, CancellationToken ct) => service.SaveAsync(id, dto, ct);
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/admin/gallery"), Authorize(Policy = Policies.ManageContent)]
public class AdminGalleryController(IGalleryService service) : ControllerBase
{
    [HttpGet] public Task<IReadOnlyList<GalleryItemDto>> List(CancellationToken ct) => service.AdminListAsync(ct);
    [HttpGet("{id:int}")] public Task<GalleryItemDto> Get(int id, CancellationToken ct) => service.GetAsync(id, ct);
    [HttpPost] public Task<GalleryItemDto> Create(GalleryItemUpsertDto dto, CancellationToken ct) => service.SaveAsync(null, dto, ct);
    [HttpPut("{id:int}")] public Task<GalleryItemDto> Update(int id, GalleryItemUpsertDto dto, CancellationToken ct) => service.SaveAsync(id, dto, ct);
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
}

[ApiController, Route("api/admin/pages"), Authorize(Policy = Policies.ManageContent)]
public class AdminPagesController(ISiteContentService service) : ControllerBase
{
    [HttpGet] public Task<IReadOnlyList<ContentPageDto>> List(CancellationToken ct) => service.ListPagesAsync(ct);
    [HttpGet("{id:int}")] public Task<ContentPageDto> Get(int id, CancellationToken ct) => service.GetPageByIdAsync(id, ct);
    [HttpPost] public Task<ContentPageDto> Create(ContentPageUpsertDto dto, CancellationToken ct) => service.SavePageAsync(null, dto, ct);
    [HttpPut("{id:int}")] public Task<ContentPageDto> Update(int id, ContentPageUpsertDto dto, CancellationToken ct) => service.SavePageAsync(id, dto, ct);
}

[ApiController, Route("api/admin/settings"), Authorize(Policy = Policies.ManageSettings)]
public class AdminSettingsController(ISiteContentService service) : ControllerBase
{
    [HttpGet] public Task<IReadOnlyList<SiteSettingDto>> List(CancellationToken ct) => service.AllSettingsAsync(ct);
    [HttpPut] public async Task<IActionResult> Update(List<SiteSettingUpdateDto> updates, CancellationToken ct) { await service.UpdateSettingsAsync(updates, ct); return NoContent(); }
}

[ApiController, Route("api/admin/uploads"), Authorize(Policy = Policies.ManageContent)]
public class AdminUploadsController(IFileStorage storage) : ControllerBase
{
    /// <summary>Upload a JPG/PNG/WebP image (max 5 MB). Returns the public URL to store on content.</summary>
    [HttpPost, RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<StoredFile> Upload(IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        return await storage.SaveImageAsync(stream, file.FileName, file.Length, ct);
    }
}
