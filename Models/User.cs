using System.ComponentModel.DataAnnotations;

namespace Studify.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(128)]
    public string? FirebaseUid { get; set; }

    [Required]
    [MaxLength(32)]
    public string AuthProvider { get; set; } = "password";

    public bool WelcomeEmailSent { get; set; }

    [Required]
    [MaxLength(64)]
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = "Student"; 

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? CurrentDegreeLevel { get; set; }

    [MaxLength(150)]
    public string? FieldOfStudy { get; set; }

    public bool IsActive { get; set; } = true;

    public bool ReceiveNewScholarshipAlerts { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }


    // Navigation properties for Student activities
    public ICollection<ScholarshipBookmark> Bookmarks { get; set; } = new List<ScholarshipBookmark>();
    public ICollection<ScholarshipSubscription> Subscriptions { get; set; } = new List<ScholarshipSubscription>();
    public ICollection<ScholarshipAlertPreference> AlertPreferences { get; set; } = new List<ScholarshipAlertPreference>();
}
