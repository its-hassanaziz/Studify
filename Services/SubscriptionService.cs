using Microsoft.EntityFrameworkCore;
using Studify.Common;
using Studify.Common.Exceptions;
using Studify.Common.Mappings;
using Studify.Data;
using Studify.DTOs;
using Studify.Models;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notifications;
    private readonly IEmailTemplateService _templates;
    private readonly INotificationSignal _signal;

    public SubscriptionService(AppDbContext db, INotificationService notifications,
        IEmailTemplateService templates, INotificationSignal signal)
    {
        _db = db;
        _notifications = notifications;
        _templates = templates;
        _signal = signal;
    }

    public async Task<List<SubscriptionDto>> GetSubscriptionsAsync(int userId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var items = await _db.ScholarshipSubscriptions.AsNoTracking()
            .Where(s => s.UserId == userId && s.IsActive)
            .OrderBy(s => s.Scholarship.Deadline)
            .Select(MappingExtensions.SubscriptionProjection)
            .ToListAsync(ct);

        return items.Select(i => i.WithComputedFields(now)).ToList();
    }

    public async Task<SubscriptionDto> SubscribeAsync(int userId, SubscribeRequest request, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct)
                   ?? throw new NotFoundException("User not found.");

        var scholarship = await _db.Scholarships.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.ScholarshipId && s.IsActive, ct)
            ?? throw new NotFoundException($"Scholarship with id {request.ScholarshipId} was not found.");

        var existing = await _db.ScholarshipSubscriptions
            .FirstOrDefaultAsync(s => s.UserId == userId && s.ScholarshipId == request.ScholarshipId, ct);

        bool sendConfirmation = false;

        if (existing is not null)
        {
            if (!existing.IsActive) sendConfirmation = true;
            existing.IsActive = true;
            existing.NotifyDeadlineAlerts = request.NotifyDeadlineAlerts;
            existing.NotifyUpdateAlerts = request.NotifyUpdateAlerts;
            existing.SubscribedAt = now;
            await _db.SaveChangesAsync(ct);
        }
        else
        {
            existing = new ScholarshipSubscription
            {
                UserId = userId,
                ScholarshipId = request.ScholarshipId,
                NotifyDeadlineAlerts = request.NotifyDeadlineAlerts,
                NotifyUpdateAlerts = request.NotifyUpdateAlerts,
                IsActive = true,
                SubscribedAt = now
            };
            _db.ScholarshipSubscriptions.Add(existing);
            await _db.SaveChangesAsync(ct);
            sendConfirmation = true;
        }

        if (sendConfirmation)
        {
            var enqueued = await _notifications.EnqueueAsync(
                user,
                $"Subscribed to {scholarship.Title}",
                _templates.SubscriptionConfirmed(user, scholarship),
                AppConstants.NotificationTypes.Subscription,
                scholarshipId: scholarship.Id,
                dedupKey: $"Subscription-{scholarship.Id}-{user.Id}-{now:yyyyMMddHHmm}",
                ct: ct);

            if (enqueued) _signal.RequestAlertScan();
        }

        return await LoadDtoAsync(existing.Id, now, ct);
    }

    public async Task<SubscriptionDto> UpdateAsync(int userId, int scholarshipId, UpdateSubscriptionRequest request, CancellationToken ct = default)
    {
        var existing = await _db.ScholarshipSubscriptions
            .FirstOrDefaultAsync(s => s.UserId == userId && s.ScholarshipId == scholarshipId && s.IsActive, ct)
            ?? throw new NotFoundException("Subscription not found.");

        existing.NotifyDeadlineAlerts = request.NotifyDeadlineAlerts;
        existing.NotifyUpdateAlerts = request.NotifyUpdateAlerts;
        await _db.SaveChangesAsync(ct);

        return await LoadDtoAsync(existing.Id, DateTime.UtcNow, ct);
    }

    public async Task UnsubscribeAsync(int userId, int scholarshipId, CancellationToken ct = default)
    {
        var updated = await _db.ScholarshipSubscriptions
            .Where(s => s.UserId == userId && s.ScholarshipId == scholarshipId && s.IsActive)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false), ct);

        if (updated == 0)
            throw new NotFoundException("Active subscription not found.");
    }

    public Task<bool> IsSubscribedAsync(int userId, int scholarshipId, CancellationToken ct = default) =>
        _db.ScholarshipSubscriptions.AnyAsync(s => s.UserId == userId && s.ScholarshipId == scholarshipId && s.IsActive, ct);

    private async Task<SubscriptionDto> LoadDtoAsync(int subscriptionId, DateTime nowUtc, CancellationToken ct)
    {
        var dto = await _db.ScholarshipSubscriptions.AsNoTracking()
            .Where(s => s.Id == subscriptionId)
            .Select(MappingExtensions.SubscriptionProjection)
            .FirstAsync(ct);

        return dto.WithComputedFields(nowUtc);
    }
}
