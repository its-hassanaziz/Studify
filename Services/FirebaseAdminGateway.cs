using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Studify.Common;
using Studify.Common.Exceptions;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class FirebaseAdminGateway : IFirebaseAdminGateway
{
    private readonly ILogger<FirebaseAdminGateway> _logger;

    public FirebaseAdminGateway(ILogger<FirebaseAdminGateway> logger)
    {
        _logger = logger;
    }

    public async Task<VerifiedFirebaseToken> VerifyIdTokenAsync(string idToken, CancellationToken ct = default)
    {
        EnsureFirebaseInitialized();

        FirebaseToken decoded;
        try
        {
            decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(idToken.Trim(), checkRevoked: true, ct);
        }
        catch (FirebaseAuthException ex)
        {
            _logger.LogWarning(ex, "Firebase ID token verification failed ({ErrorCode}).", ex.AuthErrorCode);
            throw new UnauthorizedException("Your Firebase authentication session has expired or is invalid. Please sign in again.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Unexpected error verifying Firebase ID token.");
            throw new UnauthorizedException("Unable to verify Firebase authentication token.");
        }

        var email = ExtractStringClaim(decoded.Claims, "email");
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new BadRequestException("Your Firebase account did not provide an email address.");
        }

        var emailVerified = ExtractBoolClaim(decoded.Claims, "email_verified");
        var name = ExtractStringClaim(decoded.Claims, "name");
        var provider = ExtractSignInProvider(decoded.Claims);

        return new VerifiedFirebaseToken(decoded.Uid, email, emailVerified, name, provider);
    }

    public async Task SetUserDisabledAsync(string firebaseUid, bool disabled, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(firebaseUid) || FirebaseApp.DefaultInstance is null)
            return;

        try
        {
            await FirebaseAuth.DefaultInstance.UpdateUserAsync(new UserRecordArgs
            {
                Uid = firebaseUid,
                Disabled = disabled
            }, ct);

            if (disabled)
            {
                await FirebaseAuth.DefaultInstance.RevokeRefreshTokensAsync(firebaseUid, ct);
            }
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.UserNotFound)
        {
            _logger.LogWarning("Firebase user {Uid} was not found while updating disabled status.", firebaseUid);
        }
    }

    public async Task DeleteUserAsync(string firebaseUid, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(firebaseUid) || FirebaseApp.DefaultInstance is null)
            return;

        try
        {
            await FirebaseAuth.DefaultInstance.DeleteUserAsync(firebaseUid, ct);
        }
        catch (FirebaseAuthException ex) when (ex.AuthErrorCode == AuthErrorCode.UserNotFound)
        {
            _logger.LogInformation("Firebase user {Uid} already removed.", firebaseUid);
        }
    }

    private static void EnsureFirebaseInitialized()
    {
        if (FirebaseApp.DefaultInstance is null)
        {
            throw new InvalidOperationException("Firebase Admin SDK is not initialized. Check Firebase settings and ServiceAccountKeyPath.");
        }
    }

    private static string? ExtractStringClaim(IReadOnlyDictionary<string, object> claims, string key)
    {
        if (!claims.TryGetValue(key, out var raw) || raw is null) return null;
        return raw.ToString()?.Trim();
    }

    private static bool ExtractBoolClaim(IReadOnlyDictionary<string, object> claims, string key)
    {
        if (!claims.TryGetValue(key, out var raw) || raw is null) return false;
        if (raw is bool b) return b;
        return bool.TryParse(raw.ToString(), out var parsed) && parsed;
    }

    private static string ExtractSignInProvider(IReadOnlyDictionary<string, object> claims)
    {
        if (claims.TryGetValue("firebase", out var firebaseClaim) && firebaseClaim is not null)
        {
            if (firebaseClaim is IDictionary<string, object> dict &&
                dict.TryGetValue("sign_in_provider", out var providerObj) &&
                providerObj is not null)
            {
                var p = providerObj.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(p)) return TruncateProvider(p);
            }

            if (firebaseClaim is Newtonsoft.Json.Linq.JObject jObj)
            {
                var p = jObj["sign_in_provider"]?.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(p)) return TruncateProvider(p);
            }
        }

        return AppConstants.AuthProviders.Firebase;
    }

    private static string TruncateProvider(string provider) =>
        provider.Length <= 32 ? provider : provider[..32];
}
