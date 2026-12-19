using System.ComponentModel.DataAnnotations;

namespace Studify.Models;

public class ScholarshipUpdate
{
    public int Id { get; set; }

    public int ScholarshipId { get; set; }
    public Scholarship Scholarship { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    [MaxLength(50)]
    public string UpdateType { get; set; } = "General"; 

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool NotificationSent { get; set; } = false;
}
