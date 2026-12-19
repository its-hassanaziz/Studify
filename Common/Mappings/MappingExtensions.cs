using System.Linq.Expressions;
using Studify.DTOs;
using Studify.Models;

namespace Studify.Common.Mappings;

// Entity -> DTO mappings. The Expression versions are translated by EF Core into SQL (only needed columns are selected).
public static class MappingExtensions
{
    public static int DaysUntil(DateTime deadlineUtc, DateTime nowUtc)
    {
        var days = (deadlineUtc - nowUtc).TotalDays;
        return days <= 0 ? 0 : (int)Math.Ceiling(days);
    }

    // ---------- User ----------
    public static UserDto ToDto(this User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role,
        AuthProvider = user.AuthProvider,
        PhoneNumber = user.PhoneNumber,
        Country = user.Country,
        CurrentDegreeLevel = user.CurrentDegreeLevel,
        FieldOfStudy = user.FieldOfStudy,
        IsActive = user.IsActive,
        ReceiveNewScholarshipAlerts = user.ReceiveNewScholarshipAlerts,
        CreatedAt = user.CreatedAt
    };

    public static readonly Expression<Func<User, UserDto>> UserProjection = user => new UserDto
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role,
        AuthProvider = user.AuthProvider,
        PhoneNumber = user.PhoneNumber,
        Country = user.Country,
        CurrentDegreeLevel = user.CurrentDegreeLevel,
        FieldOfStudy = user.FieldOfStudy,
        IsActive = user.IsActive,
        ReceiveNewScholarshipAlerts = user.ReceiveNewScholarshipAlerts,
        CreatedAt = user.CreatedAt
    };

    // ---------- Scholarship ----------
    public static readonly Expression<Func<Scholarship, ScholarshipSummaryDto>> ScholarshipSummaryProjection = s => new ScholarshipSummaryDto
    {
        Id = s.Id,
        Title = s.Title,
        UniversityName = s.UniversityName,
        Country = s.Country,
        City = s.City,
        DegreeLevel = s.DegreeLevel,
        FieldOfStudy = s.FieldOfStudy,
        ScholarshipType = s.ScholarshipType,
        LanguageProficiencyRequirement = s.LanguageProficiencyRequirement,
        ShortDescription = s.Description.Length > 220 ? s.Description.Substring(0, 220) + "..." : s.Description,
        Deadline = s.Deadline,
        IsActive = s.IsActive,
        ViewsCount = s.ViewsCount
    };

    // Fills in the values that cannot be calculated in SQL.
    public static ScholarshipSummaryDto WithComputedFields(this ScholarshipSummaryDto dto, DateTime nowUtc)
    {
        dto.DaysUntilDeadline = DaysUntil(dto.Deadline, nowUtc);
        dto.IsExpired = dto.Deadline < nowUtc;
        return dto;
    }

    public static ScholarshipDetailDto ToDetailDto(this Scholarship s, DateTime nowUtc) => new()
    {
        Id = s.Id,
        Title = s.Title,
        Description = s.Description,
        UniversityName = s.UniversityName,
        Country = s.Country,
        City = s.City,
        DegreeLevel = s.DegreeLevel,
        FieldOfStudy = s.FieldOfStudy,
        ScholarshipType = s.ScholarshipType,
        LanguageProficiencyRequirement = s.LanguageProficiencyRequirement,
        EligibleDegreePrograms = s.EligibleDegreePrograms,
        EligibleDegreeProgramList = s.EligibleDegreePrograms
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList(),
        CoverageDetails = s.CoverageDetails,
        EligibilityCriteria = s.EligibilityCriteria,
        RequiredDocuments = s.RequiredDocuments,
        OfficialLink = s.OfficialLink,
        Deadline = s.Deadline,
        DaysUntilDeadline = DaysUntil(s.Deadline, nowUtc),
        IsExpired = s.Deadline < nowUtc,
        StartDate = s.StartDate,
        ApplicationFee = s.ApplicationFee,
        NumberOfAwards = s.NumberOfAwards,
        IsActive = s.IsActive,
        ViewsCount = s.ViewsCount,
        CreatedAt = s.CreatedAt,
        UpdatedAt = s.UpdatedAt
    };

    public static void ApplyTo(this ScholarshipUpsertRequest request, Scholarship s)
    {
        s.Title = request.Title.Trim();
        s.Description = request.Description.Trim();
        s.UniversityName = request.UniversityName.Trim();
        s.Country = request.Country.Trim();
        s.City = request.City?.Trim();
        s.DegreeLevel = request.DegreeLevel.Trim();
        s.FieldOfStudy = request.FieldOfStudy.Trim();
        s.ScholarshipType = request.ScholarshipType.Trim();
        s.LanguageProficiencyRequirement = request.LanguageProficiencyRequirement.Trim();
        s.EligibleDegreePrograms = request.EligibleDegreePrograms.Trim();
        s.CoverageDetails = request.CoverageDetails?.Trim();
        s.EligibilityCriteria = request.EligibilityCriteria?.Trim();
        s.RequiredDocuments = request.RequiredDocuments?.Trim();
        s.OfficialLink = request.OfficialLink.Trim();
        s.Deadline = DateTime.SpecifyKind(request.Deadline, DateTimeKind.Utc);
        s.StartDate = request.StartDate.HasValue ? DateTime.SpecifyKind(request.StartDate.Value, DateTimeKind.Utc) : null;
        s.ApplicationFee = string.IsNullOrWhiteSpace(request.ApplicationFee) ? "Free" : request.ApplicationFee.Trim();
        s.NumberOfAwards = request.NumberOfAwards;
        s.IsActive = request.IsActive;
    }

    // ---------- Scholarship updates ----------
    public static readonly Expression<Func<ScholarshipUpdate, ScholarshipUpdateDto>> UpdateProjection = u => new ScholarshipUpdateDto
    {
        Id = u.Id,
        ScholarshipId = u.ScholarshipId,
        ScholarshipTitle = u.Scholarship.Title,
        Title = u.Title,
        Message = u.Message,
        UpdateType = u.UpdateType,
        CreatedAt = u.CreatedAt,
        NotificationSent = u.NotificationSent
    };

    // ---------- Bookmarks ----------
    public static readonly Expression<Func<ScholarshipBookmark, BookmarkDto>> BookmarkProjection = b => new BookmarkDto
    {
        Id = b.Id,
        ScholarshipId = b.ScholarshipId,
        ScholarshipTitle = b.Scholarship.Title,
        UniversityName = b.Scholarship.UniversityName,
        Country = b.Scholarship.Country,
        DegreeLevel = b.Scholarship.DegreeLevel,
        ScholarshipType = b.Scholarship.ScholarshipType,
        Deadline = b.Scholarship.Deadline,
        Notes = b.Notes,
        BookmarkedAt = b.BookmarkedAt
    };

    public static BookmarkDto WithComputedFields(this BookmarkDto dto, DateTime nowUtc)
    {
        dto.DaysUntilDeadline = DaysUntil(dto.Deadline, nowUtc);
        dto.IsExpired = dto.Deadline < nowUtc;
        return dto;
    }

    // ---------- Subscriptions ----------
    public static readonly Expression<Func<ScholarshipSubscription, SubscriptionDto>> SubscriptionProjection = s => new SubscriptionDto
    {
        Id = s.Id,
        ScholarshipId = s.ScholarshipId,
        ScholarshipTitle = s.Scholarship.Title,
        UniversityName = s.Scholarship.UniversityName,
        Country = s.Scholarship.Country,
        Deadline = s.Scholarship.Deadline,
        NotifyDeadlineAlerts = s.NotifyDeadlineAlerts,
        NotifyUpdateAlerts = s.NotifyUpdateAlerts,
        IsActive = s.IsActive,
        SubscribedAt = s.SubscribedAt
    };

    public static SubscriptionDto WithComputedFields(this SubscriptionDto dto, DateTime nowUtc)
    {
        dto.DaysUntilDeadline = DaysUntil(dto.Deadline, nowUtc);
        dto.IsExpired = dto.Deadline < nowUtc;
        return dto;
    }

    // ---------- Alert preferences ----------
    public static readonly Expression<Func<ScholarshipAlertPreference, AlertPreferenceDto>> AlertPreferenceProjection = p => new AlertPreferenceDto
    {
        Id = p.Id,
        Country = p.Country,
        DegreeLevel = p.DegreeLevel,
        FieldOfStudy = p.FieldOfStudy,
        ScholarshipType = p.ScholarshipType,
        IsActive = p.IsActive,
        SubscribedAt = p.SubscribedAt
    };

    public static AlertPreferenceDto ToDto(this ScholarshipAlertPreference p) => new()
    {
        Id = p.Id,
        Country = p.Country,
        DegreeLevel = p.DegreeLevel,
        FieldOfStudy = p.FieldOfStudy,
        ScholarshipType = p.ScholarshipType,
        IsActive = p.IsActive,
        SubscribedAt = p.SubscribedAt
    };

    // ---------- Notifications ----------
    public static readonly Expression<Func<EmailNotification, NotificationDto>> NotificationProjection = n => new NotificationDto
    {
        Id = n.Id,
        ScholarshipId = n.ScholarshipId,
        ScholarshipTitle = n.Scholarship != null ? n.Scholarship.Title : null,
        ToEmail = n.ToEmail,
        Subject = n.Subject,
        NotificationType = n.NotificationType,
        IsSent = n.IsSent,
        AttemptCount = n.AttemptCount,
        ErrorMessage = n.ErrorMessage,
        CreatedAt = n.CreatedAt,
        SentAt = n.SentAt
    };
}
