using System.ComponentModel.DataAnnotations;

namespace Studify.Models;

// Log of every email alert sent by Studify.
// Also used to make sure the same alert is never sent twice to the same student.
public class EmailNotification
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int? ScholarshipId { get; set; }
    public Scholarship? Scholarship { get; set; }

    [Required]
    [MaxLength(150)]
    public string ToEmail { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    // "Deadline", "Update", "NewScholarship", "Welcome", "Subscription"
    [Required]
    [MaxLength(50)]
    public string NotificationType { get; set; } = string.Empty;

    // Unique key used to avoid duplicate alerts, e.g. "Deadline-7-12-5" (days-scholarshipId-userId)
    [MaxLength(150)]
    public string? DedupKey { get; set; }

    public bool IsSent { get; set; }

    // Number of send attempts (the worker gives up after 3 failures)
    public int AttemptCount { get; set; }

    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SentAt { get; set; }
}
