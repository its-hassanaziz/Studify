using System.ComponentModel.DataAnnotations;

namespace Studify.Models;

public class Scholarship
{
    public int Id { get; set; }

    [Required]
    [MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string UniversityName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? City { get; set; }

    [Required]
    [MaxLength(50)]
    public string DegreeLevel { get; set; } = string.Empty; 

    [Required]
    [MaxLength(150)]
    public string FieldOfStudy { get; set; } = string.Empty; 

    [Required]
    [MaxLength(50)]
    public string ScholarshipType { get; set; } = string.Empty; 

    [Required]
    [MaxLength(100)]
    public string LanguageProficiencyRequirement { get; set; } = string.Empty; 

    [Required]
    [MaxLength(500)]
    public string EligibleDegreePrograms { get; set; } = string.Empty; 

    public string? CoverageDetails { get; set; } 

    public string? EligibilityCriteria { get; set; } 

    public string? RequiredDocuments { get; set; } 

    [Required]
    [Url]
    [MaxLength(500)]
    public string OfficialLink { get; set; } = string.Empty;

    [Required]
    public DateTime Deadline { get; set; }

    public DateTime? StartDate { get; set; }

    [MaxLength(50)]
    public string? ApplicationFee { get; set; } = "Free";

    public int? NumberOfAwards { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime? PublishedAt { get; set; }

    public int ViewsCount { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<ScholarshipBookmark> Bookmarks { get; set; } = new List<ScholarshipBookmark>();
    public ICollection<ScholarshipSubscription> Subscriptions { get; set; } = new List<ScholarshipSubscription>();
    public ICollection<ScholarshipUpdate> Updates { get; set; } = new List<ScholarshipUpdate>();
}
