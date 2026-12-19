namespace Studify.DTOs;

public class ScholarshipFilterCriteria
{
    public string? Search { get; set; }
    public List<string> Countries { get; set; } = [];
    public List<string> DegreeLevels { get; set; } = [];
    public List<string> FieldsOfStudy { get; set; } = [];
    public List<string> ScholarshipTypes { get; set; } = [];
    public string? LanguageProficiency { get; set; }
    public string? University { get; set; }
    public DateTime? DeadlineBefore { get; set; }
    public bool IncludeExpired { get; set; }
    public string SortBy { get; set; } = "deadline";
    public string SortOrder { get; set; } = "asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;

    public int ActiveFilterCount =>
        (string.IsNullOrWhiteSpace(Search) ? 0 : 1) +
        Countries.Count +
        DegreeLevels.Count +
        FieldsOfStudy.Count +
        ScholarshipTypes.Count +
        (string.IsNullOrWhiteSpace(LanguageProficiency) ? 0 : 1) +
        (string.IsNullOrWhiteSpace(University) ? 0 : 1) +
        (DeadlineBefore.HasValue ? 1 : 0) +
        (IncludeExpired ? 1 : 0);

    public ScholarshipFilterCriteria Clone() => new()
    {
        Search = Search,
        Countries = [.. Countries],
        DegreeLevels = [.. DegreeLevels],
        FieldsOfStudy = [.. FieldsOfStudy],
        ScholarshipTypes = [.. ScholarshipTypes],
        LanguageProficiency = LanguageProficiency,
        University = University,
        DeadlineBefore = DeadlineBefore,
        IncludeExpired = IncludeExpired,
        SortBy = SortBy,
        SortOrder = SortOrder,
        Page = Page,
        PageSize = PageSize
    };
}
