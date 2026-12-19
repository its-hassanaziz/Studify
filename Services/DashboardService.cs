using Microsoft.EntityFrameworkCore;
using Studify.Common;
using Studify.Common.Exceptions;
using Studify.Common.Mappings;
using Studify.Data;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<StudentDashboardDto> GetStudentDashboardAsync(int userId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new NotFoundException("User not found.");

        var bookmarkCount = await _db.ScholarshipBookmarks.CountAsync(b => b.UserId == userId, ct);
        var activeSubCount = await _db.ScholarshipSubscriptions.CountAsync(s => s.UserId == userId && s.IsActive, ct);
        var prefCount = await _db.ScholarshipAlertPreferences.CountAsync(p => p.UserId == userId && p.IsActive, ct);

        var upcomingDeadlines = await _db.ScholarshipSubscriptions.AsNoTracking()
            .Where(s => s.UserId == userId && s.IsActive && s.Scholarship.IsActive && s.Scholarship.Deadline >= now)
            .OrderBy(s => s.Scholarship.Deadline)
            .Take(6)
            .Select(MappingExtensions.SubscriptionProjection)
            .ToListAsync(ct);

        foreach (var s in upcomingDeadlines) s.WithComputedFields(now);

        var recentBookmarks = await _db.ScholarshipBookmarks.AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookmarkedAt)
            .Take(6)
            .Select(MappingExtensions.BookmarkProjection)
            .ToListAsync(ct);

        foreach (var b in recentBookmarks) b.WithComputedFields(now);

        var subscribedIds = await _db.ScholarshipSubscriptions.AsNoTracking()
            .Where(s => s.UserId == userId && s.IsActive)
            .Select(s => s.ScholarshipId)
            .ToListAsync(ct);

        var recentUpdates = subscribedIds.Count == 0
            ? []
            : await _db.ScholarshipUpdates.AsNoTracking()
                .Where(u => subscribedIds.Contains(u.ScholarshipId))
                .OrderByDescending(u => u.CreatedAt)
                .Take(8)
                .Select(MappingExtensions.UpdateProjection)
                .ToListAsync(ct);

        var bookmarkedIds = await _db.ScholarshipBookmarks.AsNoTracking()
            .Where(b => b.UserId == userId)
            .Select(b => b.ScholarshipId)
            .ToListAsync(ct);

        var excludedIds = subscribedIds.Union(bookmarkedIds).ToHashSet();

        // Recommend active scholarships matching student's profile or top popular scholarships
        var recommendedQuery = _db.Scholarships.AsNoTracking()
            .Where(s => s.IsActive && s.Deadline >= now && !excludedIds.Contains(s.Id));

        var recommended = await recommendedQuery
            .OrderByDescending(s =>
                (!string.IsNullOrEmpty(user.FieldOfStudy) && s.FieldOfStudy == user.FieldOfStudy ? 3 : 0) +
                (!string.IsNullOrEmpty(user.CurrentDegreeLevel) && s.DegreeLevel == user.CurrentDegreeLevel ? 2 : 0) +
                (!string.IsNullOrEmpty(user.Country) && s.Country == user.Country ? 1 : 0))
            .ThenByDescending(s => s.ViewsCount)
            .ThenBy(s => s.Deadline)
            .Take(6)
            .Select(MappingExtensions.ScholarshipSummaryProjection)
            .ToListAsync(ct);

        foreach (var r in recommended) r.WithComputedFields(now);

        var recentNotifications = await _db.EmailNotifications.AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(10)
            .Select(MappingExtensions.NotificationProjection)
            .ToListAsync(ct);

        return new StudentDashboardDto
        {
            Profile = user.ToDto(),
            BookmarkCount = bookmarkCount,
            ActiveSubscriptionCount = activeSubCount,
            AlertPreferenceCount = prefCount,
            UpcomingDeadlines = upcomingDeadlines,
            RecentBookmarks = recentBookmarks,
            RecentUpdates = recentUpdates,
            RecommendedScholarships = recommended,
            RecentNotifications = recentNotifications
        };
    }

    public async Task<AdminDashboardDto> GetAdminDashboardAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEnd = monthStart.AddMonths(1);
        var thirtyDaysAgo = now.AddDays(-30);

        var totalScholarships = await _db.Scholarships.CountAsync(ct);
        var activeScholarships = await _db.Scholarships.CountAsync(s => s.IsActive && s.Deadline >= now, ct);
        var expiredScholarships = await _db.Scholarships.CountAsync(s => s.Deadline < now, ct);
        var closingThisMonth = await _db.Scholarships.CountAsync(s => s.IsActive && s.Deadline >= now && s.Deadline < monthEnd, ct);

        var totalStudents = await _db.Users.CountAsync(u => u.Role == AppConstants.Roles.Student, ct);
        var totalAdmins = await _db.Users.CountAsync(u => u.Role == AppConstants.Roles.Admin, ct);
        var newStudentsThisMonth = await _db.Users.CountAsync(u => u.Role == AppConstants.Roles.Student && u.CreatedAt >= monthStart, ct);

        var totalBookmarks = await _db.ScholarshipBookmarks.CountAsync(ct);
        var totalSubscriptions = await _db.ScholarshipSubscriptions.CountAsync(s => s.IsActive, ct);

        var emailsSent30d = await _db.EmailNotifications.CountAsync(n => n.IsSent && n.CreatedAt >= thirtyDaysAgo, ct);
        var emailsFailed30d = await _db.EmailNotifications.CountAsync(n => !n.IsSent && n.AttemptCount > 0 && n.CreatedAt >= thirtyDaysAgo, ct);

        var byCountry = await _db.Scholarships.AsNoTracking()
            .GroupBy(s => s.Country)
            .Select(g => new CountItemDto { Label = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync(ct);

        var byDegree = await _db.Scholarships.AsNoTracking()
            .GroupBy(s => s.DegreeLevel)
            .Select(g => new CountItemDto { Label = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToListAsync(ct);

        var byType = await _db.Scholarships.AsNoTracking()
            .GroupBy(s => s.ScholarshipType)
            .Select(g => new CountItemDto { Label = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToListAsync(ct);

        var mostSubscribed = await _db.Scholarships.AsNoTracking()
            .Where(s => s.Subscriptions.Any(sub => sub.IsActive))
            .Select(s => new AwardRankingDto
            {
                Id = s.Id,
                Title = s.Title,
                UniversityName = s.UniversityName,
                Country = s.Country,
                DegreeLevel = s.DegreeLevel,
                ScholarshipType = s.ScholarshipType,
                Count = s.Subscriptions.Count(sub => sub.IsActive)
            })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Title)
            .Take(5)
            .ToListAsync(ct);

        var mostBookmarked = await _db.Scholarships.AsNoTracking()
            .Where(s => s.Bookmarks.Any())
            .Select(s => new AwardRankingDto
            {
                Id = s.Id,
                Title = s.Title,
                UniversityName = s.UniversityName,
                Country = s.Country,
                DegreeLevel = s.DegreeLevel,
                ScholarshipType = s.ScholarshipType,
                Count = s.Bookmarks.Count
            })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Title)
            .Take(5)
            .ToListAsync(ct);

        var recentStudents = await _db.Users.AsNoTracking()
            .Where(u => u.Role == AppConstants.Roles.Student)
            .OrderByDescending(u => u.CreatedAt)
            .Take(6)
            .Select(MappingExtensions.UserProjection)
            .ToListAsync(ct);

        return new AdminDashboardDto
        {
            TotalScholarships = totalScholarships,
            ActiveScholarships = activeScholarships,
            ExpiredScholarships = expiredScholarships,
            ClosingThisMonth = closingThisMonth,
            TotalStudents = totalStudents,
            TotalAdmins = totalAdmins,
            NewStudentsThisMonth = newStudentsThisMonth,
            TotalBookmarks = totalBookmarks,
            TotalSubscriptions = totalSubscriptions,
            EmailsSentLast30Days = emailsSent30d,
            FailedEmailsLast30Days = emailsFailed30d,
            ScholarshipsByCountry = byCountry,
            ScholarshipsByDegreeLevel = byDegree,
            ScholarshipsByType = byType,
            MostSubscribedScholarships = mostSubscribed,
            MostBookmarkedScholarships = mostBookmarked,
            RecentStudents = recentStudents
        };
    }
}
