using System.ComponentModel.DataAnnotations;

namespace Studify.DTOs;

public class BookmarkDto
{
    public int Id { get; set; }
    public int ScholarshipId { get; set; }
    public string ScholarshipTitle { get; set; } = string.Empty;
    public string UniversityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string DegreeLevel { get; set; } = string.Empty;
    public string ScholarshipType { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public int DaysUntilDeadline { get; set; }
    public bool IsExpired { get; set; }
    public string? Notes { get; set; }
    public DateTime BookmarkedAt { get; set; }
}

public class AddBookmarkRequest
{
    [Required]
    public int ScholarshipId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class UpdateBookmarkNotesRequest
{
    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class SubscriptionDto
{
    public int Id { get; set; }
    public int ScholarshipId { get; set; }
    public string ScholarshipTitle { get; set; } = string.Empty;
    public string UniversityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public int DaysUntilDeadline { get; set; }
    public bool IsExpired { get; set; }
    public bool NotifyDeadlineAlerts { get; set; }
    public bool NotifyUpdateAlerts { get; set; }
    public bool IsActive { get; set; }
    public DateTime SubscribedAt { get; set; }
}

// "Get scholarship updates" button
public class SubscribeRequest
{
    [Required]
    public int ScholarshipId { get; set; }

    public bool NotifyDeadlineAlerts { get; set; } = true;
    public bool NotifyUpdateAlerts { get; set; } = true;
}

public class UpdateSubscriptionRequest
{
    public bool NotifyDeadlineAlerts { get; set; } = true;
    public bool NotifyUpdateAlerts { get; set; } = true;
}

// "Alert me about new scholarships" preferences. Null fields mean "any".
public class AlertPreferenceDto
{
    public int Id { get; set; }
    public string? Country { get; set; }
    public string? DegreeLevel { get; set; }
    public string? FieldOfStudy { get; set; }
    public string? ScholarshipType { get; set; }
    public bool IsActive { get; set; }
    public DateTime SubscribedAt { get; set; }
}

public class AlertPreferenceRequest
{
    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(50)]
    public string? DegreeLevel { get; set; }

    [MaxLength(150)]
    public string? FieldOfStudy { get; set; }

    [MaxLength(50)]
    public string? ScholarshipType { get; set; }

    public bool IsActive { get; set; } = true;
}

public class NotificationDto
{
    public int Id { get; set; }
    public int? ScholarshipId { get; set; }
    public string? ScholarshipTitle { get; set; }
    public string ToEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string NotificationType { get; set; } = string.Empty;
    public bool IsSent { get; set; }
    public int AttemptCount { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }
}
