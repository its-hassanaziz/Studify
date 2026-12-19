namespace Studify.DTOs;

public class StudentDashboardDto
{
    public UserDto Profile { get; set; } = new();
    public int BookmarkCount { get; set; }
    public int ActiveSubscriptionCount { get; set; }
    public int AlertPreferenceCount { get; set; }
    public List<SubscriptionDto> UpcomingDeadlines { get; set; } = [];
    public List<BookmarkDto> RecentBookmarks { get; set; } = [];
    public List<ScholarshipUpdateDto> RecentUpdates { get; set; } = [];
    public List<ScholarshipSummaryDto> RecommendedScholarships { get; set; } = [];
    public List<NotificationDto> RecentNotifications { get; set; } = [];
}

public class AdminDashboardDto
{
    public int TotalScholarships { get; set; }
    public int ActiveScholarships { get; set; }
    public int ExpiredScholarships { get; set; }
    public int ClosingThisMonth { get; set; }
    public int TotalStudents { get; set; }
    public int TotalAdmins { get; set; }
    public int NewStudentsThisMonth { get; set; }
    public int TotalBookmarks { get; set; }
    public int TotalSubscriptions { get; set; }
    public int EmailsSentLast30Days { get; set; }
    public int FailedEmailsLast30Days { get; set; }
    public List<CountItemDto> ScholarshipsByCountry { get; set; } = [];
    public List<CountItemDto> ScholarshipsByDegreeLevel { get; set; } = [];
    public List<CountItemDto> ScholarshipsByType { get; set; } = [];
    public List<AwardRankingDto> MostSubscribedScholarships { get; set; } = [];
    public List<AwardRankingDto> MostBookmarkedScholarships { get; set; } = [];
    public List<UserDto> RecentStudents { get; set; } = [];
}

public class AwardRankingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string UniversityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string DegreeLevel { get; set; } = string.Empty;
    public string ScholarshipType { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class CountItemDto
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class HomeShowcaseDto
{
    public List<CountryShowcaseItemDto> TopCountries { get; set; } = [];
    public List<UniversityShowcaseItemDto> TopUniversities { get; set; } = [];
    public int ActiveCountryCount { get; set; }
    public int ActiveScholarshipCount { get; set; }
}

public class CountryShowcaseItemDto
{
    public string Country { get; set; } = string.Empty;
    public int ScholarshipCount { get; set; }
    public string FlagshipSummary { get; set; } = string.Empty;
}

public class UniversityShowcaseItemDto
{
    public string UniversityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string DegreeLevelsSummary { get; set; } = string.Empty;
    public string HighlightBadge { get; set; } = string.Empty;
    public int ScholarshipCount { get; set; }
}
