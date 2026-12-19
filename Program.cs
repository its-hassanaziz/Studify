using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Studify.Common;
using Studify.Common.Extensions;
using Studify.Common.Middleware;
using Studify.Common.Settings;
using Studify.Components;
using Studify.Data;
using Studify.Services;
using Studify.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ---------------- Database (EF Core + SQL Server) ----------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------------- Strongly-Typed Settings ----------------
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection(EmailSettings.SectionName));
builder.Services.Configure<NotificationSettings>(builder.Configuration.GetSection(NotificationSettings.SectionName));
builder.Services.Configure<FirebaseSettings>(builder.Configuration.GetSection(FirebaseSettings.SectionName));

var firebaseSettings = builder.Configuration.GetSection(FirebaseSettings.SectionName).Get<FirebaseSettings>() ?? new FirebaseSettings();
if (!EF.IsDesignTime && !string.IsNullOrWhiteSpace(firebaseSettings.ServiceAccountKeyPath))
{
    var firebaseKeyPath = Path.IsPathRooted(firebaseSettings.ServiceAccountKeyPath)
        ? firebaseSettings.ServiceAccountKeyPath
        : Path.Combine(builder.Environment.ContentRootPath, firebaseSettings.ServiceAccountKeyPath);

    if (!File.Exists(firebaseKeyPath))
    {
        throw new FileNotFoundException($"Firebase service account key file not found at '{firebaseKeyPath}'.");
    }

    if (FirebaseApp.DefaultInstance is null)
    {
        FirebaseApp.Create(new AppOptions
        {
            Credential = CredentialFactory.FromFile<ServiceAccountCredential>(firebaseKeyPath).ToGoogleCredential(),
            ProjectId = string.IsNullOrWhiteSpace(firebaseSettings.ProjectId) ? null : firebaseSettings.ProjectId
        });
    }
}

var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
if (!EF.IsDesignTime && Encoding.UTF8.GetByteCount(jwtSettings.Key) < 32)
{
    throw new InvalidOperationException("Jwt:Key must be at least 32 bytes long. Set Jwt:Key via User Secrets in Development or Jwt__Key in production environment variables.");
}

// ---------------- Authentication (Cookie + JWT Bearer) ----------------
// Supports both Blazor Interactive Server cookie sessions AND Bearer JWT tokens for REST API clients.
const string SmartAuthScheme = "StudifySmartAuth";

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = SmartAuthScheme;
        options.DefaultChallengeScheme = SmartAuthScheme;
    })
    .AddPolicyScheme(SmartAuthScheme, "Cookie or JWT", options =>
    {
        options.ForwardDefaultSelector = context =>
        {
            var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) &&
                authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return JwtBearerDefaults.AuthenticationScheme;
            }

            return CookieAuthenticationDefaults.AuthenticationScheme;
        };
    })
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.Cookie.Name = "Studify.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // Validate live account status & role against SQL Server, and return JSON 401/403 for /api/* endpoints
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async ctx =>
            {
                var userId = ctx.Principal?.GetUserIdOrNull();
                if (!userId.HasValue)
                {
                    ctx.RejectPrincipal();
                    await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    return;
                }

                var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var current = await db.Users.AsNoTracking()
                    .Where(u => u.Id == userId.Value)
                    .Select(u => new { u.IsActive, u.Role, u.SecurityStamp })
                    .FirstOrDefaultAsync(ctx.HttpContext.RequestAborted);

                var currentRoleClaim = ctx.Principal?.FindFirstValue(ClaimTypes.Role);
                var currentStampClaim = ctx.Principal?.FindFirstValue("studify_stamp");

                if (current is null || !current.IsActive ||
                    !string.Equals(currentRoleClaim, current.Role, StringComparison.Ordinal) ||
                    !string.Equals(currentStampClaim, current.SecurityStamp, StringComparison.Ordinal))
                {
                    ctx.RejectPrincipal();
                    await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            },
            OnRedirectToLogin = ctx =>
            {
                if (ctx.Request.Path.StartsWithSegments("/api"))
                {
                    ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }
                ctx.Response.Redirect(ctx.RedirectUri);
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = ctx =>
            {
                if (ctx.Request.Path.StartsWithSegments("/api"))
                {
                    ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                }
                ctx.Response.Redirect(ctx.RedirectUri);
                return Task.CompletedTask;
            }
        };
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async ctx =>
            {
                var userId = ctx.Principal?.GetUserIdOrNull();
                if (!userId.HasValue)
                {
                    ctx.Fail("Invalid token subject.");
                    return;
                }

                var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var current = await db.Users.AsNoTracking()
                    .Where(u => u.Id == userId.Value)
                    .Select(u => new { u.IsActive, u.Role, u.SecurityStamp })
                    .FirstOrDefaultAsync(ctx.HttpContext.RequestAborted);

                var tokenRole = ctx.Principal?.FindFirstValue(ClaimTypes.Role);
                var tokenStamp = ctx.Principal?.FindFirstValue("studify_stamp");

                if (current is null || !current.IsActive ||
                    !string.Equals(tokenRole, current.Role, StringComparison.Ordinal) ||
                    !string.Equals(tokenStamp, current.SecurityStamp, StringComparison.Ordinal))
                {
                    ctx.Fail("Session has been revoked or changed. Please sign in again.");
                }
            }
        };
    });

// ---------------- Rate Limiting (Auth Brute-Force Protection) ----------------
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "application/problem+json";
        await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "Too Many Requests",
            Detail = "Too many authentication attempts. Please wait a minute before trying again.",
            Instance = context.HttpContext.Request.Path
        }, cancellationToken: token);
    };

    options.AddPolicy("AuthPolicy", httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });
});

// ---------------- Role-Based Access Control (RBAC) ----------------
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(AppConstants.Policies.AdminOnly, policy => policy.RequireRole(AppConstants.Roles.Admin))
    .AddPolicy(AppConstants.Policies.StudentOnly, policy => policy.RequireRole(AppConstants.Roles.Student));

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

// ---------------- Application Services ----------------
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<IFirebaseAdminGateway, FirebaseAdminGateway>();
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddSingleton<IEmailTemplateService, EmailTemplateService>();
builder.Services.AddSingleton<INotificationSignal, NotificationSignal>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IScholarshipService, ScholarshipService>();
builder.Services.AddScoped<IBookmarkService, BookmarkService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IAlertPreferenceService, AlertPreferenceService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<StudifySelectCoordinator>();

builder.Services.AddHostedService<NotificationBackgroundWorker>();

// ---------------- Controllers & Blazor ----------------
builder.Services.AddControllers();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Apply EF Core migrations & initialize demo account password hashes (skips during design-time dotnet-ef tooling)
if (!EF.IsDesignTime)
{
    await DbInitializer.InitializeAsync(app.Services);
}

// ---------------- HTTP Middleware Pipeline ----------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// Structured JSON ProblemDetails error handling for /api/* endpoints
app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api"), branch =>
{
    branch.UseMiddleware<ApiExceptionMiddleware>();
});

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    context.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
    context.Response.Headers.TryAdd("X-Frame-Options", "SAMEORIGIN");
    context.Response.Headers.TryAdd("Referrer-Policy", "strict-origin-when-cross-origin");
    await next();
});

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
