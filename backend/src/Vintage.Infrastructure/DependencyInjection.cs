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
        var cs = NormalizeConnectionString(config.GetConnectionString("Vintage"));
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

    /// <summary>
    /// Accepts either an Npgsql key/value string or a URL (postgres://user:pass@host:port/db?sslmode=require),
    /// which is the format hosting providers such as Render, Neon and Heroku hand out.
    /// </summary>
    public static string? NormalizeConnectionString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !(value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
              value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)))
            return value;

        var uri = new Uri(value);
        var userInfo = uri.UserInfo.Split(':', 2);
        var b = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
        };
        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
        if (query["sslmode"] is { } ssl && Enum.TryParse<Npgsql.SslMode>(ssl, ignoreCase: true, out var mode))
            b.SslMode = mode;
        return b.ConnectionString;
    }
}
