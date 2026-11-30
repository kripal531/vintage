using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Vintage.Api.Infrastructure;
using Vintage.Application;
using Vintage.Infrastructure;
using Vintage.Infrastructure.Data;
using Vintage.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// Hosting platforms (e.g. Render's fromService "host") supply bare host names - add https:// where missing.
static string? WithScheme(string? v) =>
    string.IsNullOrWhiteSpace(v) || v.Contains("://") ? v : "https://" + v.Trim().TrimEnd('/');
if (WithScheme(config["Site:PublicUrl"]) is { } publicUrl) config["Site:PublicUrl"] = publicUrl;
foreach (var origin in config.GetSection("Cors:AllowedOrigins").GetChildren())
    origin.Value = WithScheme(origin.Value);

// ---------- Layers ----------
builder.Services.AddApplication();
builder.Services.AddInfrastructure(config);
builder.Services.PostConfigure<UploadOptions>(o =>
{
    if (string.IsNullOrWhiteSpace(o.RootPath))
        o.RootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "uploads");
});

// ---------- API ----------
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

// ---------- Auth ----------
builder.Services.Configure<JwtOptions>(config.GetSection("Jwt"));
var jwt = config.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwt.SigningKey) || jwt.SigningKey.Length < 32)
    throw new InvalidOperationException("Jwt:SigningKey must be set (at least 32 characters) via user-secrets or environment variables.");

builder.Services.AddScoped<TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, ValidIssuer = jwt.Issuer,
            ValidateAudience = true, ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidateLifetime = true, ClockSkew = TimeSpan.FromMinutes(1),
            RoleClaimType = "role", NameClaimType = "email",
        };
        // Reject tokens issued before logout / password change (security stamp rotation).
        o.Events = new JwtBearerEvents { OnTokenValidated = TokenService.ValidateSecurityStampAsync };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.ManageContent, p => p.RequireRole(Roles.Admin, Roles.Editor))
    .AddPolicy(Policies.ManageEnquiries, p => p.RequireRole(Roles.Admin))
    .AddPolicy(Policies.ManageSettings, p => p.RequireRole(Roles.Admin));

// ---------- CORS ----------
var origins = config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("frontend", p => p.WithOrigins(origins).AllowAnyHeader()
    .WithMethods("GET", "POST", "PUT", "DELETE")));

// ---------- Rate limiting ----------
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("enquiries", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = config.GetValue("RateLimits:EnquiriesPer10Min", 5), Window = TimeSpan.FromMinutes(10) }));
    o.AddPolicy("auth", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
});

builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Behind a hosting platform's load balancer (Render, Azure, Nginx) the proxy address is not known in advance.
    // Only enable this when the app is not directly reachable from the internet.
    if (config.GetValue("Hosting:TrustAllProxies", false))
    {
        o.KnownIPNetworks.Clear();
        o.KnownProxies.Clear();
    }
});

// The web root must exist before Build() so the static-file provider can serve /uploads.
Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "uploads"));
builder.WebHost.UseWebRoot("wwwroot");

var app = builder.Build();

// ---------- Database migrate + seed ----------
if (config.GetValue("Database:MigrateOnStartup", false) || config.GetValue("Database:SeedOnStartup", false))
{
    using var scope = app.Services.CreateScope();
    if (config.GetValue("Database:MigrateOnStartup", false))
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    if (config.GetValue("Database:SeedOnStartup", false))
        await scope.ServiceProvider.GetRequiredService<DbSeeder>().SeedAsync();
}

// ---------- Pipeline ----------
app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    // Behind a platform proxy (Render, Azure) HTTPS is terminated and enforced at the edge.
    if (!config.GetValue("Hosting:TrustAllProxies", false)) app.UseHttpsRedirection();
}
app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h.XContentTypeOptions = "nosniff";
    h.XFrameOptions = "DENY";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = c => c.Context.Response.Headers.CacheControl = "public,max-age=604800",
});

app.UseCors("frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // API docs at /scalar/v1
}

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).ExcludeFromDescription();

app.Run();

public partial class Program;
