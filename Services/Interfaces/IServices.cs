using System.Security.Claims;
using Studify.DTOs;
using Studify.Models;

namespace Studify.Services.Interfaces;

public interface ITokenService
{
    // JWT token for REST API clients
    (string Token, DateTime ExpiresAt) CreateToken(User user);

    // Claims principal used for cookie sign-in (Blazor pages)
    ClaimsPrincipal CreatePrincipal(User user, string authenticationScheme);
}

public record VerifiedFirebaseToken(
    string Uid,
    string Email,
    bool EmailVerified,
    string? Name,
    string SignInProvider);

public interface IFirebaseAdminGateway
{
    Task<VerifiedFirebaseToken> VerifyIdTokenAsync(string idToken, CancellationToken ct = default);
    Task SetUserDisabledAsync(string firebaseUid, bool disabled, CancellationToken ct = default);
    Task DeleteUserAsync(string firebaseUid, CancellationToken ct = default);
}

public interface IAuthService
{
    Task<(User User, bool ShouldScanAlerts)> AuthenticateWithFirebaseAsync(FirebaseSignInRequest request, CancellationToken ct = default);
    Task RegisterFirebaseProfileAsync(FirebaseRegisterProfileRequest request, CancellationToken ct = default);
    Task<AuthResponse> CreateAuthResponseAsync(User user);
}

public interface IUserService
{
    Task<UserDto> GetByIdAsync(int userId, CancellationToken ct = default);
    Task<UserDto> UpdateProfileAsync(int userId, UpdateProfileRequest request, CancellationToken ct = default);
    Task SetNewScholarshipAlertsAsync(int userId, bool enabled, CancellationToken ct = default);

    // Admin
    Task<PagedResult<UserDto>> GetUsersAsync(UserQueryParameters query, CancellationToken ct = default);
    Task<UserDto> ChangeRoleAsync(int adminId, int userId, string role, CancellationToken ct = default);
    Task<UserDto> SetStatusAsync(int adminId, int userId, bool isActive, CancellationToken ct = default);
    Task DeleteUserAsync(int adminId, int userId, CancellationToken ct = default);
}

public interface IScholarshipService
{
    Task<PagedResult<ScholarshipSummaryDto>> SearchAsync(ScholarshipQueryParameters query, int? currentUserId, bool isAdmin, CancellationToken ct = default);
    Task<ScholarshipDetailDto> GetByIdAsync(int id, int? currentUserId, bool isAdmin, bool countView = true, CancellationToken ct = default);
    Task<ScholarshipFilterOptionsDto> GetFilterOptionsAsync(CancellationToken ct = default);
    Task<List<ScholarshipSummaryDto>> GetFeaturedAsync(int count, CancellationToken ct = default);
    Task<List<ScholarshipSummaryDto>> GetClosingSoonAsync(int days, int count, CancellationToken ct = default);
    Task<List<ScholarshipSummaryDto>> GetSimilarAsync(int id, int count, CancellationToken ct = default);
    Task<HomeShowcaseDto> GetHomeShowcaseAsync(CancellationToken ct = default);

    // Admin
    Task<ScholarshipDetailDto> CreateAsync(ScholarshipUpsertRequest request, CancellationToken ct = default);
    Task<ScholarshipDetailDto> UpdateAsync(int id, ScholarshipUpsertRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<ScholarshipDetailDto> SetActiveAsync(int id, bool isActive, CancellationToken ct = default);

    // Scholarship updates / announcements
    Task<List<ScholarshipUpdateDto>> GetUpdatesAsync(int scholarshipId, CancellationToken ct = default);
    Task<ScholarshipUpdateDto> AddUpdateAsync(int scholarshipId, CreateScholarshipUpdateRequest request, CancellationToken ct = default);
    Task DeleteUpdateAsync(int scholarshipId, int updateId, CancellationToken ct = default);
}

public interface IBookmarkService
{
    Task<List<BookmarkDto>> GetBookmarksAsync(int userId, CancellationToken ct = default);
    Task<BookmarkDto> AddAsync(int userId, AddBookmarkRequest request, CancellationToken ct = default);
    Task<BookmarkDto> UpdateNotesAsync(int userId, int scholarshipId, string? notes, CancellationToken ct = default);
    Task RemoveAsync(int userId, int scholarshipId, CancellationToken ct = default);
    Task<bool> IsBookmarkedAsync(int userId, int scholarshipId, CancellationToken ct = default);

    // Returns true when the scholarship is bookmarked after the call
    Task<bool> ToggleAsync(int userId, int scholarshipId, CancellationToken ct = default);
}

public interface ISubscriptionService
{
    Task<List<SubscriptionDto>> GetSubscriptionsAsync(int userId, CancellationToken ct = default);
    Task<SubscriptionDto> SubscribeAsync(int userId, SubscribeRequest request, CancellationToken ct = default);
    Task<SubscriptionDto> UpdateAsync(int userId, int scholarshipId, UpdateSubscriptionRequest request, CancellationToken ct = default);
    Task UnsubscribeAsync(int userId, int scholarshipId, CancellationToken ct = default);
    Task<bool> IsSubscribedAsync(int userId, int scholarshipId, CancellationToken ct = default);
}

public interface IAlertPreferenceService
{
    Task<List<AlertPreferenceDto>> GetAsync(int userId, CancellationToken ct = default);
    Task<AlertPreferenceDto> CreateAsync(int userId, AlertPreferenceRequest request, CancellationToken ct = default);
    Task<AlertPreferenceDto> UpdateAsync(int userId, int id, AlertPreferenceRequest request, CancellationToken ct = default);
    Task DeleteAsync(int userId, int id, CancellationToken ct = default);
}

public interface IDashboardService
{
    Task<StudentDashboardDto> GetStudentDashboardAsync(int userId, CancellationToken ct = default);
    Task<AdminDashboardDto> GetAdminDashboardAsync(CancellationToken ct = default);
}

public interface IEmailSender
{
    bool IsSmtpConfigured { get; }
    Task SendAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken ct = default);
    Task SendLiveAsync(string toEmail, string toName, string subject, string htmlBody, CancellationToken ct = default);
}

public interface IEmailTemplateService
{
    string Welcome(User user);
    string SubscriptionConfirmed(User user, Scholarship scholarship);
    string DeadlineReminder(User user, Scholarship scholarship, int daysLeft);
    string ScholarshipUpdate(User user, Scholarship scholarship, ScholarshipUpdate update);
    string NewScholarship(User user, Scholarship scholarship);
}

public interface INotificationService
{
    // Adds an email to the outbox (sent by the background worker). Returns false if it was a duplicate.
    Task<bool> EnqueueAsync(User user, string subject, string body, string notificationType,
        int? scholarshipId = null, string? dedupKey = null, CancellationToken ct = default);

    Task<int> QueueDeadlineRemindersAsync(CancellationToken ct = default);
    Task<int> QueueScholarshipUpdateAlertsAsync(CancellationToken ct = default);
    Task<int> QueueNewScholarshipAlertsAsync(CancellationToken ct = default);

    // Sends pending emails from the outbox.
    Task<int> DispatchPendingAsync(int batchSize = 50, CancellationToken ct = default);
    Task<int> RetryFailedAndDispatchAsync(CancellationToken ct = default);

    Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(int userId, int page, int pageSize, CancellationToken ct = default);
    Task<PagedResult<NotificationDto>> GetAllNotificationsAsync(int page, int pageSize, CancellationToken ct = default);
}

public interface INotificationSignal
{
    void RequestAlertScan();
    Task WaitAsync(TimeSpan timeout, CancellationToken ct = default);
}
