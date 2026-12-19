using Microsoft.EntityFrameworkCore;
using Studify.Common;
using Studify.Common.Exceptions;
using Studify.Common.Mappings;
using Studify.Data;
using Studify.DTOs;
using Studify.Models;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class ScholarshipService : IScholarshipService
{
    private readonly AppDbContext _db;
    private readonly INotificationSignal _signal;

    public ScholarshipService(AppDbContext db, INotificationSignal signal)
    {
        _db = db;
        _signal = signal;
    }

    // ------------------------------------------------------------------
    // Search & listing (scholarships page with left filter bar)
    // ------------------------------------------------------------------
    public async Task<PagedResult<ScholarshipSummaryDto>> SearchAsync(ScholarshipQueryParameters query, int? currentUserId,
        bool isAdmin, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        IQueryable<Scholarship> scholarships = _db.Scholarships.AsNoTracking();

        // Only admins may see inactive scholarships
        if (!(isAdmin && query.IncludeInactive))
            scholarships = scholarships.Where(s => s.IsActive);

        if (!query.IncludeExpired)
            scholarships = scholarships.Where(s => s.Deadline >= now);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            scholarships = scholarships.Where(s =>
                s.Title.Contains(term) ||
                s.UniversityName.Contains(term) ||
                s.Country.Contains(term) ||
                s.FieldOfStudy.Contains(term) ||
                s.EligibleDegreePrograms.Contains(term) ||
                s.Description.Contains(term));
        }

        // Filters accept a single value or a comma separated list (sidebar checkboxes), e.g. ?country=Germany,Canada
        var countries = SplitValues(query.Country);
        if (countries.Count > 0)
            scholarships = scholarships.Where(s => countries.Contains(s.Country));

        var degreeLevels = SplitValues(query.DegreeLevel);
        if (degreeLevels.Count > 0)
            scholarships = scholarships.Where(s => degreeLevels.Contains(s.DegreeLevel));

        var fields = SplitValues(query.FieldOfStudy);
        if (fields.Count > 0)
            scholarships = scholarships.Where(s => fields.Contains(s.FieldOfStudy));

        var types = SplitValues(query.ScholarshipType);
        if (types.Count > 0)
            scholarships = scholarships.Where(s => types.Contains(s.ScholarshipType));

        if (!string.IsNullOrWhiteSpace(query.LanguageProficiency))
        {
            var language = query.LanguageProficiency.Trim();
            var spaceToken = " " + language;
            var slashToken = "/" + language;
            var parenToken = "(" + language;

            scholarships = language.Equals("None Required", StringComparison.OrdinalIgnoreCase)
                ? scholarships.Where(s => s.LanguageProficiencyRequirement.Contains("None") ||
                                          s.LanguageProficiencyRequirement.Contains("no mandatory"))
                : scholarships.Where(s =>
                    s.LanguageProficiencyRequirement.StartsWith(language) ||
                    s.LanguageProficiencyRequirement.Contains(spaceToken) ||
                    s.LanguageProficiencyRequirement.Contains(slashToken) ||
                    s.LanguageProficiencyRequirement.Contains(parenToken));
        }

        if (!string.IsNullOrWhiteSpace(query.University))
        {
            var university = query.University.Trim();
            scholarships = scholarships.Where(s => s.UniversityName.Contains(university));
        }

        if (query.DeadlineBefore.HasValue)
        {
            var before = query.DeadlineBefore.Value;
            scholarships = scholarships.Where(s => s.Deadline <= before);
        }

        scholarships = ApplySorting(scholarships, query.SortBy, query.SortOrder);

        var total = await scholarships.CountAsync(ct);
        var items = await scholarships
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MappingExtensions.ScholarshipSummaryProjection)
            .ToListAsync(ct);

        foreach (var item in items) item.WithComputedFields(now);
        await FillUserFlagsAsync(items, currentUserId, ct);

        return new PagedResult<ScholarshipSummaryDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ScholarshipDetailDto> GetByIdAsync(int id, int? currentUserId, bool isAdmin, bool countView = true,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var scholarship = await _db.Scholarships.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && (isAdmin || s.IsActive), ct)
            ?? throw new NotFoundException($"Scholarship with id {id} was not found.");

        if (countView)
        {
            // Increment directly in SQL (no need to load & track the entity)
            await _db.Scholarships
                .Where(s => s.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ViewsCount, x => x.ViewsCount + 1), ct);
            scholarship.ViewsCount++;
        }

        var dto = scholarship.ToDetailDto(now);

        dto.BookmarkCount = await _db.ScholarshipBookmarks.CountAsync(b => b.ScholarshipId == id, ct);
        dto.SubscriberCount = await _db.ScholarshipSubscriptions.CountAsync(s => s.ScholarshipId == id && s.IsActive, ct);

        dto.RecentUpdates = await _db.ScholarshipUpdates.AsNoTracking()
            .Where(u => u.ScholarshipId == id)
            .OrderByDescending(u => u.CreatedAt)
            .Take(10)
            .Select(MappingExtensions.UpdateProjection)
            .ToListAsync(ct);

        if (currentUserId.HasValue)
        {
            dto.IsBookmarked = await _db.ScholarshipBookmarks
                .AnyAsync(b => b.ScholarshipId == id && b.UserId == currentUserId.Value, ct);
            dto.IsSubscribed = await _db.ScholarshipSubscriptions
                .AnyAsync(s => s.ScholarshipId == id && s.UserId == currentUserId.Value && s.IsActive, ct);
        }

        return dto;
    }

    public async Task<ScholarshipFilterOptionsDto> GetFilterOptionsAsync(CancellationToken ct = default)
    {
        var active = _db.Scholarships.AsNoTracking().Where(s => s.IsActive);

        var countries = await active.Select(s => s.Country).Distinct().OrderBy(c => c).ToListAsync(ct);
        var degreeLevels = await active.Select(s => s.DegreeLevel).Distinct().ToListAsync(ct);
        var fields = await active.Select(s => s.FieldOfStudy).Distinct().ToListAsync(ct);
        var types = await active.Select(s => s.ScholarshipType).Distinct().ToListAsync(ct);

        return new ScholarshipFilterOptionsDto
        {
            Countries = countries,
            // Keep the standard order, then append any custom values found in the database
            DegreeLevels = AppConstants.DegreeLevels.All.Union(degreeLevels, StringComparer.OrdinalIgnoreCase).ToList(),
            FieldsOfStudy = AppConstants.FieldsOfStudy.All.Union(fields, StringComparer.OrdinalIgnoreCase).OrderBy(f => f).ToList(),
            ScholarshipTypes = AppConstants.ScholarshipTypes.All.Union(types, StringComparer.OrdinalIgnoreCase).ToList(),
            LanguageProficiencies = AppConstants.LanguageTests.All.ToList()
        };
    }

    public async Task<List<ScholarshipSummaryDto>> GetFeaturedAsync(int count, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var items = await _db.Scholarships.AsNoTracking()
            .Where(s => s.IsActive && s.Deadline >= now)
            .OrderByDescending(s => s.ViewsCount)
            .ThenBy(s => s.Deadline)
            .Take(Math.Clamp(count, 1, 50))
            .Select(MappingExtensions.ScholarshipSummaryProjection)
            .ToListAsync(ct);

        return items.Select(i => i.WithComputedFields(now)).ToList();
    }

    public async Task<List<ScholarshipSummaryDto>> GetClosingSoonAsync(int days, int count, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var until = now.AddDays(Math.Clamp(days, 1, 365));

        var items = await _db.Scholarships.AsNoTracking()
            .Where(s => s.IsActive && s.Deadline >= now && s.Deadline <= until)
            .OrderBy(s => s.Deadline)
            .Take(Math.Clamp(count, 1, 50))
            .Select(MappingExtensions.ScholarshipSummaryProjection)
            .ToListAsync(ct);

        return items.Select(i => i.WithComputedFields(now)).ToList();
    }

    public async Task<List<ScholarshipSummaryDto>> GetSimilarAsync(int id, int count, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var source = await _db.Scholarships.AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new { s.Country, s.DegreeLevel, s.FieldOfStudy })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Scholarship with id {id} was not found.");

        var items = await _db.Scholarships.AsNoTracking()
            .Where(s => s.Id != id && s.IsActive && s.Deadline >= now &&
                        (s.FieldOfStudy == source.FieldOfStudy || s.Country == source.Country || s.DegreeLevel == source.DegreeLevel))
            // Rank by how many attributes match
            .OrderByDescending(s => (s.FieldOfStudy == source.FieldOfStudy ? 2 : 0) +
                                    (s.DegreeLevel == source.DegreeLevel ? 1 : 0) +
                                    (s.Country == source.Country ? 1 : 0))
            .ThenBy(s => s.Deadline)
            .Take(Math.Clamp(count, 1, 20))
            .Select(MappingExtensions.ScholarshipSummaryProjection)
            .ToListAsync(ct);

        return items.Select(i => i.WithComputedFields(now)).ToList();
    }

    public async Task<HomeShowcaseDto> GetHomeShowcaseAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var active = await _db.Scholarships.AsNoTracking()
            .Where(s => s.IsActive && s.Deadline >= now)
            .Select(s => new
            {
                s.Country,
                s.UniversityName,
                s.Title,
                s.DegreeLevel,
                s.ScholarshipType,
                s.ViewsCount
            })
            .ToListAsync(ct);

        if (active.Count == 0)
        {
            return new HomeShowcaseDto();
        }

        var topCountries = active
            .GroupBy(s => s.Country, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .ThenByDescending(g => g.Sum(x => x.ViewsCount))
            .Take(8)
            .Select(g =>
            {
                var topTitle = g.OrderByDescending(x => x.ViewsCount).First().Title;
                var count = g.Count();
                return new CountryShowcaseItemDto
                {
                    Country = g.First().Country,
                    ScholarshipCount = count,
                    FlagshipSummary = count == 1 ? topTitle : $"{count} Active Awards • {topTitle}"
                };
            })
            .ToList();

        var topUniversities = active
            .GroupBy(s => new { Name = s.UniversityName.Trim(), Country = s.Country.Trim() })
            .OrderByDescending(g => g.Sum(x => x.ViewsCount))
            .ThenByDescending(g => g.Count())
            .Take(5)
            .Select(g =>
            {
                var levels = g.Select(x => x.DegreeLevel).Distinct(StringComparer.OrdinalIgnoreCase).Take(2);
                var hasFullyFunded = g.Any(x => x.ScholarshipType.Contains("Fully", StringComparison.OrdinalIgnoreCase));
                var awardCount = g.Count();

                return new UniversityShowcaseItemDto
                {
                    UniversityName = g.Key.Name,
                    Country = g.Key.Country,
                    DegreeLevelsSummary = string.Join(" & ", levels),
                    HighlightBadge = hasFullyFunded ? AppConstants.ScholarshipTypes.FullyFunded : g.First().ScholarshipType,
                    ScholarshipCount = awardCount
                };
            })
            .ToList();

        return new HomeShowcaseDto
        {
            TopCountries = topCountries,
            TopUniversities = topUniversities,
            ActiveCountryCount = active.Select(s => s.Country).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            ActiveScholarshipCount = active.Count
        };
    }

    // ------------------------------------------------------------------
    // Admin CRUD
    // ------------------------------------------------------------------
    public async Task<ScholarshipDetailDto> CreateAsync(ScholarshipUpsertRequest request, CancellationToken ct = default)
    {
        Validate(request, isCreate: true);

        var scholarship = new Scholarship { CreatedAt = DateTime.UtcNow };
        request.ApplyTo(scholarship);
        if (scholarship.IsActive)
        {
            scholarship.PublishedAt = scholarship.CreatedAt;
        }

        _db.Scholarships.Add(scholarship);
        await _db.SaveChangesAsync(ct);

        // Wake up the worker so "new scholarship" alerts go out quickly
        if (scholarship.IsActive) _signal.RequestAlertScan();

        return scholarship.ToDetailDto(DateTime.UtcNow);
    }

    public async Task<ScholarshipDetailDto> UpdateAsync(int id, ScholarshipUpsertRequest request, CancellationToken ct = default)
    {
        Validate(request, isCreate: false);

        var scholarship = await _db.Scholarships.FirstOrDefaultAsync(s => s.Id == id, ct)
                          ?? throw new NotFoundException($"Scholarship with id {id} was not found.");

        var wasActive = scholarship.IsActive;
        var oldDeadline = scholarship.Deadline;
        var oldEligibility = scholarship.EligibilityCriteria;
        var oldLanguage = scholarship.LanguageProficiencyRequirement;

        request.ApplyTo(scholarship);
        scholarship.UpdatedAt = DateTime.UtcNow;
        var newlyPublished = !wasActive && scholarship.IsActive;
        if (newlyPublished && !scholarship.PublishedAt.HasValue)
        {
            scholarship.PublishedAt = DateTime.UtcNow;
        }

        if (request.NotifySubscribers)
        {
            var changes = new List<string>();
            var updateType = AppConstants.UpdateTypes.General;

            if (scholarship.Deadline != oldDeadline)
            {
                updateType = AppConstants.UpdateTypes.DeadlineChange;
                changes.Add($"The application deadline changed from {oldDeadline:dd MMM yyyy} to {scholarship.Deadline:dd MMM yyyy}.");
            }

            if (!string.Equals(oldEligibility, scholarship.EligibilityCriteria, StringComparison.Ordinal) ||
                !string.Equals(oldLanguage, scholarship.LanguageProficiencyRequirement, StringComparison.Ordinal))
            {
                if (updateType == AppConstants.UpdateTypes.General)
                    updateType = AppConstants.UpdateTypes.EligibilityChange;
                changes.Add("The eligibility or language requirements have been updated.");
            }

            if (changes.Count == 0)
                changes.Add("The scholarship details have been updated. Please review the latest information.");

            _db.ScholarshipUpdates.Add(new ScholarshipUpdate
            {
                ScholarshipId = scholarship.Id,
                Title = $"{scholarship.Title} has been updated",
                Message = string.Join(" ", changes),
                UpdateType = updateType,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync(ct);

        if (request.NotifySubscribers || newlyPublished) _signal.RequestAlertScan();

        return await GetByIdAsync(id, null, isAdmin: true, countView: false, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var scholarship = await _db.Scholarships.FirstOrDefaultAsync(s => s.Id == id, ct)
                          ?? throw new NotFoundException($"Scholarship with id {id} was not found.");

        // Bookmarks, subscriptions and updates are removed by cascade delete.
        _db.Scholarships.Remove(scholarship);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<ScholarshipDetailDto> SetActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var scholarship = await _db.Scholarships.FirstOrDefaultAsync(s => s.Id == id, ct)
                          ?? throw new NotFoundException($"Scholarship with id {id} was not found.");

        var newlyPublished = !scholarship.IsActive && isActive;
        scholarship.IsActive = isActive;
        scholarship.UpdatedAt = DateTime.UtcNow;
        if (newlyPublished && !scholarship.PublishedAt.HasValue)
        {
            scholarship.PublishedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);

        if (newlyPublished) _signal.RequestAlertScan();

        return await GetByIdAsync(id, null, isAdmin: true, countView: false, ct);
    }

    // ------------------------------------------------------------------
    // Updates / announcements
    // ------------------------------------------------------------------
    public async Task<List<ScholarshipUpdateDto>> GetUpdatesAsync(int scholarshipId, CancellationToken ct = default)
    {
        await EnsureExistsAsync(scholarshipId, ct);

        return await _db.ScholarshipUpdates.AsNoTracking()
            .Where(u => u.ScholarshipId == scholarshipId)
            .OrderByDescending(u => u.CreatedAt)
            .Select(MappingExtensions.UpdateProjection)
            .ToListAsync(ct);
    }

    public async Task<ScholarshipUpdateDto> AddUpdateAsync(int scholarshipId, CreateScholarshipUpdateRequest request,
        CancellationToken ct = default)
    {
        await EnsureExistsAsync(scholarshipId, ct);

        var update = new ScholarshipUpdate
        {
            ScholarshipId = scholarshipId,
            Title = request.Title.Trim(),
            Message = request.Message.Trim(),
            UpdateType = string.IsNullOrWhiteSpace(request.UpdateType) ? AppConstants.UpdateTypes.General : request.UpdateType.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.ScholarshipUpdates.Add(update);
        await _db.SaveChangesAsync(ct);

        _signal.RequestAlertScan();

        return await _db.ScholarshipUpdates.AsNoTracking()
            .Where(u => u.Id == update.Id)
            .Select(MappingExtensions.UpdateProjection)
            .FirstAsync(ct);
    }

    public async Task DeleteUpdateAsync(int scholarshipId, int updateId, CancellationToken ct = default)
    {
        var deleted = await _db.ScholarshipUpdates
            .Where(u => u.Id == updateId && u.ScholarshipId == scholarshipId)
            .ExecuteDeleteAsync(ct);

        if (deleted == 0) throw new NotFoundException("Update not found.");
    }

    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------
    private async Task EnsureExistsAsync(int scholarshipId, CancellationToken ct)
    {
        if (!await _db.Scholarships.AnyAsync(s => s.Id == scholarshipId, ct))
            throw new NotFoundException($"Scholarship with id {scholarshipId} was not found.");
    }

    private async Task FillUserFlagsAsync(List<ScholarshipSummaryDto> items, int? userId, CancellationToken ct)
    {
        if (!userId.HasValue || items.Count == 0) return;

        var ids = items.Select(i => i.Id).ToList();

        var bookmarked = await _db.ScholarshipBookmarks
            .Where(b => b.UserId == userId.Value && ids.Contains(b.ScholarshipId))
            .Select(b => b.ScholarshipId)
            .ToListAsync(ct);

        var subscribed = await _db.ScholarshipSubscriptions
            .Where(s => s.UserId == userId.Value && s.IsActive && ids.Contains(s.ScholarshipId))
            .Select(s => s.ScholarshipId)
            .ToListAsync(ct);

        var bookmarkedSet = bookmarked.ToHashSet();
        var subscribedSet = subscribed.ToHashSet();

        foreach (var item in items)
        {
            item.IsBookmarked = bookmarkedSet.Contains(item.Id);
            item.IsSubscribed = subscribedSet.Contains(item.Id);
        }
    }

    private static IQueryable<Scholarship> ApplySorting(IQueryable<Scholarship> query, string? sortBy, string? sortOrder)
    {
        var descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

        return (sortBy?.Trim().ToLowerInvariant()) switch
        {
            AppConstants.SortOptions.Newest => descending
                ? query.OrderBy(s => s.CreatedAt).ThenBy(s => s.Id)
                : query.OrderByDescending(s => s.CreatedAt).ThenByDescending(s => s.Id),
            AppConstants.SortOptions.Popular => descending
                ? query.OrderBy(s => s.ViewsCount).ThenBy(s => s.Id)
                : query.OrderByDescending(s => s.ViewsCount).ThenBy(s => s.Id),
            AppConstants.SortOptions.Title => descending
                ? query.OrderByDescending(s => s.Title)
                : query.OrderBy(s => s.Title),
            _ => descending
                ? query.OrderByDescending(s => s.Deadline).ThenBy(s => s.Id)
                : query.OrderBy(s => s.Deadline).ThenBy(s => s.Id)
        };
    }

    private static List<string> SplitValues(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? []
            : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

    private static void Validate(ScholarshipUpsertRequest request, bool isCreate)
    {
        if (!AppConstants.DegreeLevels.All.Contains(request.DegreeLevel, StringComparer.OrdinalIgnoreCase))
            throw new BadRequestException($"Degree level must be one of: {string.Join(", ", AppConstants.DegreeLevels.All)}.");

        if (!AppConstants.ScholarshipTypes.All.Contains(request.ScholarshipType, StringComparer.OrdinalIgnoreCase))
            throw new BadRequestException($"Scholarship type must be one of: {string.Join(", ", AppConstants.ScholarshipTypes.All)}.");

        if (isCreate && request.Deadline.ToUniversalTime() < DateTime.UtcNow)
            throw new BadRequestException("The deadline must be in the future.");

        if (request.StartDate.HasValue && request.StartDate.Value < request.Deadline)
            throw new BadRequestException("The program start date must be after the application deadline.");

        if (!Uri.TryCreate(request.OfficialLink, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new BadRequestException("Official link must be a valid http(s) URL.");

        // Store the canonical spelling
        request.DegreeLevel = AppConstants.DegreeLevels.All.First(d => d.Equals(request.DegreeLevel, StringComparison.OrdinalIgnoreCase));
        request.ScholarshipType = AppConstants.ScholarshipTypes.All.First(t => t.Equals(request.ScholarshipType, StringComparison.OrdinalIgnoreCase));
    }
}
