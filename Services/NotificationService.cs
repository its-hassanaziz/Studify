using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Studify.Common;
using Studify.Common.Mappings;
using Studify.Common.Settings;
using Studify.Data;
using Studify.DTOs;
using Studify.Models;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _db;
    private readonly IEmailSender _emailSender;
    private readonly IEmailTemplateService _templates;
    private readonly NotificationSettings _settings;
    private readonly IOptionsMonitor<EmailSettings> _emailSettingsMonitor;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(AppDbContext db, IEmailSender emailSender,
        IEmailTemplateService templates, IOptions<NotificationSettings> settings,
        IOptionsMonitor<EmailSettings> emailSettingsMonitor,
        ILogger<NotificationService> logger)
    {
        _db = db;
        _emailSender = emailSender;
        _templates = templates;
        _settings = settings.Value;
        _emailSettingsMonitor = emailSettingsMonitor;
        _logger = logger;
    }

    public async Task<bool> EnqueueAsync(User user, string subject, string body, string notificationType,
        int? scholarshipId = null, string? dedupKey = null, CancellationToken ct = default)
    {
        if (!user.IsActive) return false;

        if (!string.IsNullOrWhiteSpace(dedupKey))
        {
            var exists = await _db.EmailNotifications.AnyAsync(n => n.DedupKey == dedupKey, ct);
            if (exists) return false;
        }

        _db.EmailNotifications.Add(new EmailNotification
        {
            UserId = user.Id,
            ScholarshipId = scholarshipId,
            ToEmail = user.Email,
            Subject = subject,
            Body = body,
            NotificationType = notificationType,
            DedupKey = dedupKey,
            IsSent = false,
            AttemptCount = 0,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(ct);
        return true;
    }

    // 1. Deadline reminders for subscribed students (e.g., 7, 3, and 1 days left)
    public async Task<int> QueueDeadlineRemindersAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var reminderDays = (_settings.DeadlineReminderDays is { Length: > 0 }
                ? _settings.DeadlineReminderDays
                : [7, 3, 1])
            .Distinct()
            .OrderByDescending(d => d)
            .ToArray();

        var maxDays = reminderDays.Max();
        var windowEnd = now.AddDays(maxDays + 1);

        var subscriptions = await _db.ScholarshipSubscriptions
            .Include(s => s.User)
            .Include(s => s.Scholarship)
            .AsNoTracking()
            .Where(s => s.IsActive &&
                        s.NotifyDeadlineAlerts &&
                        s.User.IsActive &&
                        s.Scholarship.IsActive &&
                        s.Scholarship.Deadline > now &&
                        s.Scholarship.Deadline <= windowEnd)
            .ToListAsync(ct);

        int queued = 0;

        foreach (var sub in subscriptions)
        {
            var daysLeft = MappingExtensions.DaysUntil(sub.Scholarship.Deadline, now);
            if (!reminderDays.Contains(daysLeft)) continue;

            var dedupKey = $"Deadline-{daysLeft}-{sub.ScholarshipId}-{sub.UserId}-{sub.Scholarship.Deadline:yyyyMMdd}";
            var subject = $"Deadline Reminder ({daysLeft} day{(daysLeft == 1 ? "" : "s")} left): {sub.Scholarship.Title}";
            var body = _templates.DeadlineReminder(sub.User, sub.Scholarship, daysLeft);

            if (await EnqueueAsync(sub.User, subject, body, AppConstants.NotificationTypes.Deadline,
                    sub.ScholarshipId, dedupKey, ct))
            {
                queued++;
            }
        }

        return queued;
    }

    // 2. Updates posted on scholarships for subscribed students
    public async Task<int> QueueScholarshipUpdateAlertsAsync(CancellationToken ct = default)
    {
        var pendingUpdates = await _db.ScholarshipUpdates
            .Include(u => u.Scholarship)
            .Where(u => !u.NotificationSent && u.Scholarship.IsActive)
            .OrderBy(u => u.CreatedAt)
            .ToListAsync(ct);

        if (pendingUpdates.Count == 0) return 0;

        int queued = 0;

        foreach (var update in pendingUpdates)
        {
            var subscribers = await _db.ScholarshipSubscriptions
                .Include(s => s.User)
                .AsNoTracking()
                .Where(s => s.ScholarshipId == update.ScholarshipId &&
                            s.IsActive &&
                            s.NotifyUpdateAlerts &&
                            s.User.IsActive)
                .Select(s => s.User)
                .ToListAsync(ct);

            foreach (var user in subscribers)
            {
                var dedupKey = $"Update-{update.Id}-{user.Id}";
                var subject = $"Scholarship Update: {update.Scholarship.Title}";
                var body = _templates.ScholarshipUpdate(user, update.Scholarship, update);

                if (await EnqueueAsync(user, subject, body, AppConstants.NotificationTypes.Update,
                        update.ScholarshipId, dedupKey, ct))
                {
                    queued++;
                }
            }

            update.NotificationSent = true;
            await _db.SaveChangesAsync(ct);
        }

        return queued;
    }

    // 3. Relevant new scholarships matching signed-in users' alert preferences (or user profile if no custom rules)
    public async Task<int> QueueNewScholarshipAlertsAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var recentCutoff = now.AddDays(-7);

        var recentScholarships = await _db.Scholarships.AsNoTracking()
            .Where(s => s.IsActive && s.Deadline > now && (s.PublishedAt ?? s.CreatedAt) >= recentCutoff)
            .ToListAsync(ct);

        if (recentScholarships.Count == 0) return 0;

        var usersWithAlerts = await _db.Users
            .Include(u => u.AlertPreferences)
            .AsNoTracking()
            .Where(u => u.IsActive &&
                        u.Role == AppConstants.Roles.Student &&
                        u.ReceiveNewScholarshipAlerts)
            .ToListAsync(ct);

        int queued = 0;

        foreach (var scholarship in recentScholarships)
        {
            var effectivePublishedAt = scholarship.PublishedAt ?? scholarship.CreatedAt;

            foreach (var user in usersWithAlerts)
            {
                // Only notify for scholarships published after the user signed up (or matching active preference)
                var activePrefs = user.AlertPreferences.Where(p => p.IsActive).ToList();

                bool matches = false;

                if (activePrefs.Count > 0)
                {
                    matches = activePrefs.Any(p =>
                        effectivePublishedAt >= p.SubscribedAt.AddMinutes(-5) &&
                        (string.IsNullOrEmpty(p.Country) || string.Equals(p.Country, scholarship.Country, StringComparison.OrdinalIgnoreCase)) &&
                        (string.IsNullOrEmpty(p.DegreeLevel) || string.Equals(p.DegreeLevel, scholarship.DegreeLevel, StringComparison.OrdinalIgnoreCase)) &&
                        (string.IsNullOrEmpty(p.FieldOfStudy) || string.Equals(p.FieldOfStudy, scholarship.FieldOfStudy, StringComparison.OrdinalIgnoreCase)) &&
                        (string.IsNullOrEmpty(p.ScholarshipType) || string.Equals(p.ScholarshipType, scholarship.ScholarshipType, StringComparison.OrdinalIgnoreCase)));
                }
                else if (effectivePublishedAt >= user.CreatedAt &&
                         (!string.IsNullOrEmpty(user.FieldOfStudy) || !string.IsNullOrEmpty(user.CurrentDegreeLevel)))
                {
                    // Fallback to student's profile interests if they opted in to alerts without custom rules
                    var degreeMatch = string.IsNullOrEmpty(user.CurrentDegreeLevel) ||
                                      string.Equals(user.CurrentDegreeLevel, scholarship.DegreeLevel, StringComparison.OrdinalIgnoreCase);
                    var fieldMatch = string.IsNullOrEmpty(user.FieldOfStudy) ||
                                     string.Equals(user.FieldOfStudy, scholarship.FieldOfStudy, StringComparison.OrdinalIgnoreCase);
                    matches = degreeMatch && fieldMatch;
                }

                if (!matches) continue;

                var dedupKey = $"NewScholarship-{scholarship.Id}-{user.Id}";
                var subject = $"New Scholarship Match: {scholarship.Title}";
                var body = _templates.NewScholarship(user, scholarship);

                if (await EnqueueAsync(user, subject, body, AppConstants.NotificationTypes.NewScholarship,
                        scholarship.Id, dedupKey, ct))
                {
                    queued++;
                }
            }
        }

        return queued;
    }

    // Dispatches unsent emails from the database outbox (up to 3 attempts)
    public async Task<int> DispatchPendingAsync(int batchSize = 50, CancellationToken ct = default)
    {
        var pending = await _db.EmailNotifications
            .Include(n => n.User)
            .Where(n => !n.IsSent && n.AttemptCount < 3)
            .OrderBy(n => n.CreatedAt)
            .Take(Math.Clamp(batchSize, 1, 200))
            .ToListAsync(ct);

        if (pending.Count == 0) return 0;

        int sent = 0;

        foreach (var item in pending)
        {
            item.AttemptCount++;
            try
            {
                await _emailSender.SendAsync(item.ToEmail, item.User.FullName, item.Subject, item.Body, ct);
                item.IsSent = true;
                item.SentAt = DateTime.UtcNow;
                item.ErrorMessage = null;
                sent++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Failed to send email notification {NotificationId} to {Email}: {Reason}",
                    item.Id, item.ToEmail, ex.Message);
                item.ErrorMessage = ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message;
            }
        }

        await _db.SaveChangesAsync(ct);
        return sent;
    }

    public async Task<int> RetryFailedAndDispatchAsync(CancellationToken ct = default)
    {
        await _db.EmailNotifications
            .Where(n => !n.IsSent && n.AttemptCount >= 3)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.AttemptCount, 0)
                .SetProperty(x => x.ErrorMessage, (string?)null), ct);

        return await DispatchPendingAsync(100, ct);
    }

    public async Task<PagedResult<NotificationDto>> GetUserNotificationsAsync(int userId, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.EmailNotifications.AsNoTracking().Where(n => n.UserId == userId);
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MappingExtensions.NotificationProjection)
            .ToListAsync(ct);

        return new PagedResult<NotificationDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<PagedResult<NotificationDto>> GetAllNotificationsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.EmailNotifications.AsNoTracking();
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MappingExtensions.NotificationProjection)
            .ToListAsync(ct);

        return new PagedResult<NotificationDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }
}
