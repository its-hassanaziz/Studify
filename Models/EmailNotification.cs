using System.ComponentModel.DataAnnotations;

namespace Studify.Models;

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

    [Required]
    [MaxLength(50)]
    public string NotificationType { get; set; } = string.Empty;

    
    [MaxLength(150)]
    public string? DedupKey { get; set; }

    public bool IsSent { get; set; }


    public int AttemptCount { get; set; }

    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SentAt { get; set; }
}
