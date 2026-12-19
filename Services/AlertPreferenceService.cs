using Microsoft.EntityFrameworkCore;
using Studify.Common;
using Studify.Common.Exceptions;
using Studify.Common.Mappings;
using Studify.Data;
using Studify.DTOs;
using Studify.Models;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class AlertPreferenceService : IAlertPreferenceService
{
    private readonly AppDbContext _db;

    public AlertPreferenceService(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<AlertPreferenceDto>> GetAsync(int userId, CancellationToken ct = default) =>
        _db.ScholarshipAlertPreferences.AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.SubscribedAt)
            .Select(MappingExtensions.AlertPreferenceProjection)
            .ToListAsync(ct);

    public async Task<AlertPreferenceDto> CreateAsync(int userId, AlertPreferenceRequest request, CancellationToken ct = default)
    {
        var country = Normalize(request.Country);
        var degree = NormalizeDegree(request.DegreeLevel);
        var field = Normalize(request.FieldOfStudy);
        var type = NormalizeScholarshipType(request.ScholarshipType);

        var duplicate = await _db.ScholarshipAlertPreferences.AnyAsync(p =>
            p.UserId == userId &&
            p.Country == country &&
            p.DegreeLevel == degree &&
            p.FieldOfStudy == field &&
            p.ScholarshipType == type, ct);

        if (duplicate)
            throw new ConflictException("You already have an alert preference with the exact same criteria.");

        var entity = new ScholarshipAlertPreference
        {
            UserId = userId,
            Country = country,
            DegreeLevel = degree,
            FieldOfStudy = field,
            ScholarshipType = type,
            IsActive = request.IsActive,
            SubscribedAt = DateTime.UtcNow
        };

        _db.ScholarshipAlertPreferences.Add(entity);

        // Ensure the user's global alert flag is enabled when creating an active alert preference
        if (request.IsActive)
        {
            await _db.Users.Where(u => u.Id == userId && !u.ReceiveNewScholarshipAlerts)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.ReceiveNewScholarshipAlerts, true), ct);
        }

        await _db.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<AlertPreferenceDto> UpdateAsync(int userId, int id, AlertPreferenceRequest request, CancellationToken ct = default)
    {
        var entity = await _db.ScholarshipAlertPreferences
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId, ct)
            ?? throw new NotFoundException("Alert preference not found.");

        entity.Country = Normalize(request.Country);
        entity.DegreeLevel = NormalizeDegree(request.DegreeLevel);
        entity.FieldOfStudy = Normalize(request.FieldOfStudy);
        entity.ScholarshipType = NormalizeScholarshipType(request.ScholarshipType);
        entity.IsActive = request.IsActive;

        await _db.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task DeleteAsync(int userId, int id, CancellationToken ct = default)
    {
        var deleted = await _db.ScholarshipAlertPreferences
            .Where(p => p.Id == id && p.UserId == userId)
            .ExecuteDeleteAsync(ct);

        if (deleted == 0)
            throw new NotFoundException("Alert preference not found.");
    }

    private static string? Normalize(string? val) =>
        string.IsNullOrWhiteSpace(val) ? null : val.Trim();

    private static string? NormalizeDegree(string? val)
    {
        if (string.IsNullOrWhiteSpace(val)) return null;
        return AppConstants.DegreeLevels.All.FirstOrDefault(d => d.Equals(val.Trim(), StringComparison.OrdinalIgnoreCase))
               ?? throw new BadRequestException($"Invalid degree level. Allowed: {string.Join(", ", AppConstants.DegreeLevels.All)}.");
    }

    private static string? NormalizeScholarshipType(string? val)
    {
        if (string.IsNullOrWhiteSpace(val)) return null;
        return AppConstants.ScholarshipTypes.All.FirstOrDefault(t => t.Equals(val.Trim(), StringComparison.OrdinalIgnoreCase))
               ?? throw new BadRequestException($"Invalid scholarship type. Allowed: {string.Join(", ", AppConstants.ScholarshipTypes.All)}.");
    }
}
