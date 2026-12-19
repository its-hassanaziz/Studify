using System.ComponentModel.DataAnnotations;

namespace Studify.DTOs;

// Bound from the query string: /api/scholarships?country=Germany&degreeLevel=Master's&fieldOfStudy=...&page=1
public class ScholarshipQueryParameters
{
    // Free text search on title, university, description and eligible programs
    public string? Search { get; set; }

    public string? Country { get; set; }
    public string? DegreeLevel { get; set; }
    public string? FieldOfStudy { get; set; }
    public string? ScholarshipType { get; set; }

    // e.g. "IELTS", "TOEFL", "None" - matched with a contains search
    public string? LanguageProficiency { get; set; }

    public string? University { get; set; }

    // Only scholarships whose deadline is on/before this date
    public DateTime? DeadlineBefore { get; set; }

    // Include scholarships whose deadline has already passed
    public bool IncludeExpired { get; set; }

    // Admins can see inactive scholarships too
    public bool IncludeInactive { get; set; }

    // "deadline" (default), "newest", "popular", "title"
    public string? SortBy { get; set; }

    // "asc" or "desc"
    public string? SortOrder { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}

// Lightweight card used in the scholarships list page.
public class ScholarshipSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string UniversityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? City { get; set; }
    public string DegreeLevel { get; set; } = string.Empty;
    public string FieldOfStudy { get; set; } = string.Empty;
    public string ScholarshipType { get; set; } = string.Empty;
    public string LanguageProficiencyRequirement { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public int DaysUntilDeadline { get; set; }
    public bool IsExpired { get; set; }
    public bool IsActive { get; set; }
    public int ViewsCount { get; set; }

    // Filled in when a student is signed in
    public bool IsBookmarked { get; set; }
    public bool IsSubscribed { get; set; }
}

// Full scholarship details page.
public class ScholarshipDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UniversityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? City { get; set; }
    public string DegreeLevel { get; set; } = string.Empty;
    public string FieldOfStudy { get; set; } = string.Empty;
    public string ScholarshipType { get; set; } = string.Empty;
    public string LanguageProficiencyRequirement { get; set; } = string.Empty;
    public string EligibleDegreePrograms { get; set; } = string.Empty;
    public List<string> EligibleDegreeProgramList { get; set; } = [];
    public string? CoverageDetails { get; set; }
    public string? EligibilityCriteria { get; set; }
    public string? RequiredDocuments { get; set; }
    public string OfficialLink { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public int DaysUntilDeadline { get; set; }
    public bool IsExpired { get; set; }
    public DateTime? StartDate { get; set; }
    public string? ApplicationFee { get; set; }
    public int? NumberOfAwards { get; set; }
    public bool IsActive { get; set; }
    public int ViewsCount { get; set; }
    public int BookmarkCount { get; set; }
    public int SubscriberCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public bool IsBookmarked { get; set; }
    public bool IsSubscribed { get; set; }

    public List<ScholarshipUpdateDto> RecentUpdates { get; set; } = [];
}

// Used by admins for both create (POST) and update (PUT).
public class ScholarshipUpsertRequest
{
    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string UniversityName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? City { get; set; }

    [Required, MaxLength(50)]
    public string DegreeLevel { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string FieldOfStudy { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string ScholarshipType { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LanguageProficiencyRequirement { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string EligibleDegreePrograms { get; set; } = string.Empty;

    public string? CoverageDetails { get; set; }
    public string? EligibilityCriteria { get; set; }
    public string? RequiredDocuments { get; set; }

    [Required, Url, MaxLength(500)]
    public string OfficialLink { get; set; } = string.Empty;

    [Required]
    public DateTime Deadline { get; set; }

    public DateTime? StartDate { get; set; }

    [MaxLength(50)]
    public string? ApplicationFee { get; set; }

    [Range(1, int.MaxValue)]
    public int? NumberOfAwards { get; set; }

    public bool IsActive { get; set; } = true;

    // On update: post an update entry and email subscribers about the changes
    public bool NotifySubscribers { get; set; } = true;
}

// Values to populate the filter sidebar and hero dropdowns.
public class ScholarshipFilterOptionsDto
{
    public List<string> Countries { get; set; } = [];
    public List<string> DegreeLevels { get; set; } = [];
    public List<string> FieldsOfStudy { get; set; } = [];
    public List<string> ScholarshipTypes { get; set; } = [];
    public List<string> LanguageProficiencies { get; set; } = [];
}

public class ScholarshipUpdateDto
{
    public int Id { get; set; }
    public int ScholarshipId { get; set; }
    public string ScholarshipTitle { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string UpdateType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool NotificationSent { get; set; }
}

public class CreateScholarshipUpdateRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    // "General", "Deadline Extension", "Eligibility Change", "Announcement"
    [MaxLength(50)]
    public string UpdateType { get; set; } = "General";
}
