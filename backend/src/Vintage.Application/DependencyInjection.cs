using Microsoft.Extensions.DependencyInjection;
using Vintage.Application.Services;

namespace Vintage.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDestinationService, DestinationService>();
        services.AddScoped<ITourService, TourService>();
        services.AddScoped<IEnquiryService, EnquiryService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
        services.AddScoped<IBlogService, BlogService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IFaqService, FaqService>();
        services.AddScoped<IGalleryService, GalleryService>();
        services.AddScoped<ISiteContentService, SiteContentService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
