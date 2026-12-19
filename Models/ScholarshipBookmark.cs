using System.ComponentModel.DataAnnotations;

namespace Studify.Models;

public class ScholarshipBookmark
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ScholarshipId { get; set; }
    public Scholarship Scholarship { get; set; } = null!;

    public DateTime BookmarkedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Notes { get; set; }
}
