namespace Studify.Models;

public class ScholarshipSubscription
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ScholarshipId { get; set; }
    public Scholarship Scholarship { get; set; } = null!;

    public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;

    public bool NotifyDeadlineAlerts { get; set; } = true;

    public bool NotifyUpdateAlerts { get; set; } = true;

    public bool IsActive { get; set; } = true;
}
