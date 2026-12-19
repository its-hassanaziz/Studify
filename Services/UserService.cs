using Microsoft.EntityFrameworkCore;
using Studify.Common;
using Studify.Common.Exceptions;
using Studify.Common.Mappings;
using Studify.Data;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IFirebaseAdminGateway _firebase;

    public UserService(AppDbContext db, IFirebaseAdminGateway firebase)
    {
        _db = db;
        _firebase = firebase;
    }

    public async Task<UserDto> GetByIdAsync(int userId, CancellationToken ct = default)
    {
        return await _db.Users.AsNoTracking()
                   .Where(u => u.Id == userId)
                   .Select(MappingExtensions.UserProjection)
                   .FirstOrDefaultAsync(ct)
               ?? throw new NotFoundException("User not found.");
    }

    public async Task<UserDto> UpdateProfileAsync(int userId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        var user = await _db.Users.FindAsync([userId], ct)
                   ?? throw new NotFoundException("User not found.");

        user.FullName = request.FullName.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();
        user.Country = request.Country?.Trim();
        user.CurrentDegreeLevel = request.CurrentDegreeLevel?.Trim();
        user.FieldOfStudy = request.FieldOfStudy?.Trim();
        user.ReceiveNewScholarshipAlerts = request.ReceiveNewScholarshipAlerts;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return user.ToDto();
    }

    public async Task SetNewScholarshipAlertsAsync(int userId, bool enabled, CancellationToken ct = default)
    {
        var updated = await _db.Users
            .Where(u => u.Id == userId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(u => u.ReceiveNewScholarshipAlerts, enabled)
                .SetProperty(u => u.UpdatedAt, DateTime.UtcNow), ct);

        if (updated == 0) throw new NotFoundException("User not found.");
    }

    public async Task<PagedResult<UserDto>> GetUsersAsync(UserQueryParameters query, CancellationToken ct = default)
    {
        var users = _db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            users = users.Where(u => u.FullName.Contains(term) || u.Email.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Role))
            users = users.Where(u => u.Role == query.Role);

        if (query.IsActive.HasValue)
            users = users.Where(u => u.IsActive == query.IsActive.Value);

        var total = await users.CountAsync(ct);
        var items = await users
            .OrderByDescending(u => u.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MappingExtensions.UserProjection)
            .ToListAsync(ct);

        return new PagedResult<UserDto> { Items = items, TotalCount = total, Page = query.Page, PageSize = query.PageSize };
    }

    public async Task<UserDto> ChangeRoleAsync(int adminId, int userId, string role, CancellationToken ct = default)
    {
        var normalizedRole = AppConstants.Roles.All
            .FirstOrDefault(r => r.Equals(role?.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new BadRequestException($"Role must be one of: {string.Join(", ", AppConstants.Roles.All)}.");

        if (adminId == userId)
            throw new BadRequestException("You cannot change your own role.");

        var user = await _db.Users.FindAsync([userId], ct)
                   ?? throw new NotFoundException("User not found.");

        if (AppConstants.Roles.IsSuperAdminEmail(user.Email))
            throw new BadRequestException("The Super Admin account role cannot be modified.");

        user.Role = normalizedRole;
        user.SecurityStamp = Guid.NewGuid().ToString("N");
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return user.ToDto();
    }

    public async Task<UserDto> SetStatusAsync(int adminId, int userId, bool isActive, CancellationToken ct = default)
    {
        if (adminId == userId && !isActive)
            throw new BadRequestException("You cannot deactivate your own account.");

        var user = await _db.Users.FindAsync([userId], ct)
                   ?? throw new NotFoundException("User not found.");

        if (!isActive && AppConstants.Roles.IsSuperAdminEmail(user.Email))
            throw new BadRequestException("The Super Admin account cannot be deactivated.");

        user.IsActive = isActive;
        user.SecurityStamp = Guid.NewGuid().ToString("N");
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(user.FirebaseUid))
        {
            await _firebase.SetUserDisabledAsync(user.FirebaseUid, !isActive, ct);
        }

        return user.ToDto();
    }

    public async Task DeleteUserAsync(int adminId, int userId, CancellationToken ct = default)
    {
        if (adminId == userId)
            throw new BadRequestException("You cannot delete your own account.");

        var target = await _db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.Id, u.Email, u.FirebaseUid })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("User not found.");

        if (AppConstants.Roles.IsSuperAdminEmail(target.Email))
            throw new BadRequestException("The Super Admin account cannot be deleted.");

        // Bookmarks and subscriptions use DeleteBehavior.Restrict, so remove them first in one transaction.
        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        await _db.ScholarshipBookmarks.Where(b => b.UserId == userId).ExecuteDeleteAsync(ct);
        await _db.ScholarshipSubscriptions.Where(s => s.UserId == userId).ExecuteDeleteAsync(ct);
        await _db.Users.Where(u => u.Id == userId).ExecuteDeleteAsync(ct);
        await transaction.CommitAsync(ct);

        if (!string.IsNullOrWhiteSpace(target.FirebaseUid))
        {
            await _firebase.DeleteUserAsync(target.FirebaseUid, ct);
        }
    }
}
