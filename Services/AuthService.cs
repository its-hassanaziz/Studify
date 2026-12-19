using Microsoft.EntityFrameworkCore;
using Studify.Common;
using Studify.Common.Exceptions;
using Studify.Common.Mappings;
using Studify.Data;
using Studify.DTOs;
using Studify.Models;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IFirebaseAdminGateway _firebase;
    private readonly ITokenService _tokens;
    private readonly INotificationService _notifications;
    private readonly IEmailTemplateService _templates;

    public AuthService(
        AppDbContext db,
        IFirebaseAdminGateway firebase,
        ITokenService tokens,
        INotificationService notifications,
        IEmailTemplateService templates)
    {
        _db = db;
        _firebase = firebase;
        _tokens = tokens;
        _notifications = notifications;
        _templates = templates;
    }

    public async Task<(User User, bool ShouldScanAlerts)> AuthenticateWithFirebaseAsync(
        FirebaseSignInRequest request,
        CancellationToken ct = default)
    {
        var verified = await _firebase.VerifyIdTokenAsync(request.IdToken, ct);

        if (!verified.EmailVerified)
        {
            throw new ForbiddenException(
                "Please verify your email address using the verification link sent to your inbox before signing in.");
        }

        var now = DateTime.UtcNow;
        var email = verified.Email.Trim().ToLowerInvariant();
        var isSuperAdmin = AppConstants.Roles.IsSuperAdminEmail(email);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.FirebaseUid == verified.Uid, ct)
                   ?? await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is not null)
        {
            if (!user.IsActive && !isSuperAdmin)
            {
                throw new ForbiddenException("Your account has been deactivated. Please contact support.");
            }

            user.FirebaseUid = verified.Uid;
            user.AuthProvider = verified.SignInProvider;
            user.Email = email;

            if (isSuperAdmin)
            {
                user.Role = AppConstants.Roles.Admin;
                user.IsActive = true;
            }

            if (string.IsNullOrWhiteSpace(user.FullName))
            {
                user.FullName = ResolveFullName(request.FullName, verified.Name, email);
            }

            user.UpdatedAt = now;
            await _db.SaveChangesAsync(ct);
        }
        else
        {
            user = new User
            {
                FullName = ResolveFullName(request.FullName, verified.Name, email),
                Email = email,
                FirebaseUid = verified.Uid,
                AuthProvider = verified.SignInProvider,
                Role = isSuperAdmin ? AppConstants.Roles.Admin : AppConstants.Roles.Student,
                SecurityStamp = Guid.NewGuid().ToString("N"),
                Country = NormalizeOptional(request.Country, 100),
                CurrentDegreeLevel = NormalizeOptional(request.CurrentDegreeLevel, 100),
                FieldOfStudy = NormalizeOptional(request.FieldOfStudy, 150),
                ReceiveNewScholarshipAlerts = request.ReceiveNewScholarshipAlerts ?? true,
                IsActive = true,
                WelcomeEmailSent = false,
                CreatedAt = now
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
        }

        var shouldScanAlerts = false;
        if (!user.WelcomeEmailSent)
        {
            user.WelcomeEmailSent = true;
            user.UpdatedAt = now;
            await _db.SaveChangesAsync(ct);

            await _notifications.EnqueueAsync(
                user,
                $"Welcome to {AppConstants.AppName}!",
                _templates.Welcome(user),
                AppConstants.NotificationTypes.Welcome,
                dedupKey: $"Welcome-{user.Id}",
                ct: ct);

            shouldScanAlerts = true;
        }

        return (user, shouldScanAlerts);
    }

    public async Task RegisterFirebaseProfileAsync(
        FirebaseRegisterProfileRequest request,
        CancellationToken ct = default)
    {
        var verified = await _firebase.VerifyIdTokenAsync(request.IdToken, ct);
        var now = DateTime.UtcNow;
        var email = verified.Email.Trim().ToLowerInvariant();

        var existing = await _db.Users.FirstOrDefaultAsync(u => u.FirebaseUid == verified.Uid, ct)
                       ?? await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        if (existing is not null)
        {
            if (!existing.IsActive)
            {
                throw new ForbiddenException("Your account has been deactivated. Please contact support.");
            }

            if (string.IsNullOrWhiteSpace(existing.FirebaseUid) || existing.FirebaseUid == verified.Uid)
            {
                existing.FirebaseUid = verified.Uid;
                existing.AuthProvider = verified.SignInProvider;
                existing.FullName = ResolveFullName(request.FullName, verified.Name ?? existing.FullName, email);
                existing.Country = NormalizeOptional(request.Country, 100) ?? existing.Country;
                existing.CurrentDegreeLevel = NormalizeOptional(request.CurrentDegreeLevel, 100) ?? existing.CurrentDegreeLevel;
                existing.FieldOfStudy = NormalizeOptional(request.FieldOfStudy, 150) ?? existing.FieldOfStudy;
                existing.ReceiveNewScholarshipAlerts = request.ReceiveNewScholarshipAlerts;
                existing.UpdatedAt = now;
                await _db.SaveChangesAsync(ct);
            }

            return;
        }

        var user = new User
        {
            FullName = ResolveFullName(request.FullName, verified.Name, email),
            Email = email,
            FirebaseUid = verified.Uid,
            AuthProvider = verified.SignInProvider,
            Role = AppConstants.Roles.Student,
            SecurityStamp = Guid.NewGuid().ToString("N"),
            Country = NormalizeOptional(request.Country, 100),
            CurrentDegreeLevel = NormalizeOptional(request.CurrentDegreeLevel, 100),
            FieldOfStudy = NormalizeOptional(request.FieldOfStudy, 150),
            ReceiveNewScholarshipAlerts = request.ReceiveNewScholarshipAlerts,
            IsActive = true,
            WelcomeEmailSent = false,
            CreatedAt = now
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
    }

    public Task<AuthResponse> CreateAuthResponseAsync(User user)
    {
        var (token, expiresAt) = _tokens.CreateToken(user);
        return Task.FromResult(new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = user.ToDto()
        });
    }

    private static string ResolveFullName(string? preferredName, string? tokenName, string email)
    {
        var candidate = !string.IsNullOrWhiteSpace(preferredName)
            ? preferredName.Trim()
            : !string.IsNullOrWhiteSpace(tokenName)
                ? tokenName.Trim()
                : email.Split('@')[0];

        return candidate.Length <= 100 ? candidate : candidate[..100];
    }

    private static string? NormalizeOptional(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
    }
}
