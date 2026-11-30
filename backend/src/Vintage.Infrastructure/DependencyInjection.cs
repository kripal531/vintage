using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vintage.Application.Abstractions;
using Vintage.Infrastructure.Data;
using Vintage.Infrastructure.Services;

namespace Vintage.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var cs = config.GetConnectionString("Vintage");
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException(
                "Connection string 'Vintage' is missing. Set it with: dotnet user-secrets set \"ConnectionStrings:Vintage\" \"Host=localhost;Port=5432;Database=Vintage;Username=postgres;Password=...\"");

        services.AddDbContext<AppDbContext>(o => o.UseNpgsql(cs, npg => npg.EnableRetryOnFailure(3)).UseSnakeCaseNamingConvention());
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddIdentityCore<ApplicationUser>(o =>
            {
                o.Password.RequiredLength = 10;
                o.Password.RequireNonAlphanumeric = true;
                o.Password.RequireUppercase = true;
                o.Password.RequireDigit = true;
                o.User.RequireUniqueEmail = true;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                o.Lockout.AllowedForNewUsers = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<EmailOptions>(config.GetSection("Email"));
        services.Configure<UploadOptions>(config.GetSection("Uploads"));
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<DbSeeder>();
        return services;
    }
}
