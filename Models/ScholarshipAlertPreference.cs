using System.ComponentModel.DataAnnotations;

namespace Studify.Models;

public class ScholarshipAlertPreference
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [MaxLength(100)]
    public string? Country { get; set; } 

    [MaxLength(50)]
    public string? DegreeLevel { get; set; } 

    [MaxLength(150)]
    public string? FieldOfStudy { get; set; } 

    [MaxLength(50)]
    public string? ScholarshipType { get; set; } 

    public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
