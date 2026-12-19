using Microsoft.EntityFrameworkCore;
using Studify.Common.Exceptions;
using Studify.Common.Mappings;
using Studify.Data;
using Studify.DTOs;
using Studify.Models;
using Studify.Services.Interfaces;

namespace Studify.Services;

public class BookmarkService : IBookmarkService
{
    private readonly AppDbContext _db;

    public BookmarkService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<BookmarkDto>> GetBookmarksAsync(int userId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var items = await _db.ScholarshipBookmarks.AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookmarkedAt)
            .Select(MappingExtensions.BookmarkProjection)
            .ToListAsync(ct);

        return items.Select(i => i.WithComputedFields(now)).ToList();
    }

    public async Task<BookmarkDto> AddAsync(int userId, AddBookmarkRequest request, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        var scholarshipExists = await _db.Scholarships
            .AnyAsync(s => s.Id == request.ScholarshipId && s.IsActive, ct);
        if (!scholarshipExists)
            throw new NotFoundException($"Scholarship with id {request.ScholarshipId} was not found.");

        var existing = await _db.ScholarshipBookmarks
            .FirstOrDefaultAsync(b => b.UserId == userId && b.ScholarshipId == request.ScholarshipId, ct);

        if (existing is not null)
        {
            if (request.Notes is not null)
            {
                existing.Notes = request.Notes.Trim();
                await _db.SaveChangesAsync(ct);
            }

            return await LoadDtoAsync(existing.Id, now, ct);
        }

        var bookmark = new ScholarshipBookmark
        {
            UserId = userId,
            ScholarshipId = request.ScholarshipId,
            Notes = request.Notes?.Trim(),
            BookmarkedAt = now
        };

        _db.ScholarshipBookmarks.Add(bookmark);
        await _db.SaveChangesAsync(ct);

        return await LoadDtoAsync(bookmark.Id, now, ct);
    }

    public async Task<BookmarkDto> UpdateNotesAsync(int userId, int scholarshipId, string? notes, CancellationToken ct = default)
    {
        var bookmark = await _db.ScholarshipBookmarks
            .FirstOrDefaultAsync(b => b.UserId == userId && b.ScholarshipId == scholarshipId, ct)
            ?? throw new NotFoundException("Bookmark not found.");

        bookmark.Notes = notes?.Trim();
        await _db.SaveChangesAsync(ct);

        return await LoadDtoAsync(bookmark.Id, DateTime.UtcNow, ct);
    }

    public async Task RemoveAsync(int userId, int scholarshipId, CancellationToken ct = default)
    {
        var deleted = await _db.ScholarshipBookmarks
            .Where(b => b.UserId == userId && b.ScholarshipId == scholarshipId)
            .ExecuteDeleteAsync(ct);

        if (deleted == 0)
            throw new NotFoundException("Bookmark not found.");
    }

    public Task<bool> IsBookmarkedAsync(int userId, int scholarshipId, CancellationToken ct = default) =>
        _db.ScholarshipBookmarks.AnyAsync(b => b.UserId == userId && b.ScholarshipId == scholarshipId, ct);

    public async Task<bool> ToggleAsync(int userId, int scholarshipId, CancellationToken ct = default)
    {
        var existing = await _db.ScholarshipBookmarks
            .FirstOrDefaultAsync(b => b.UserId == userId && b.ScholarshipId == scholarshipId, ct);

        if (existing is not null)
        {
            _db.ScholarshipBookmarks.Remove(existing);
            await _db.SaveChangesAsync(ct);
            return false;
        }

        var scholarshipExists = await _db.Scholarships
            .AnyAsync(s => s.Id == scholarshipId && s.IsActive, ct);
        if (!scholarshipExists)
            throw new NotFoundException($"Scholarship with id {scholarshipId} was not found.");

        _db.ScholarshipBookmarks.Add(new ScholarshipBookmark
        {
            UserId = userId,
            ScholarshipId = scholarshipId,
            BookmarkedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private async Task<BookmarkDto> LoadDtoAsync(int bookmarkId, DateTime nowUtc, CancellationToken ct)
    {
        var dto = await _db.ScholarshipBookmarks.AsNoTracking()
            .Where(b => b.Id == bookmarkId)
            .Select(MappingExtensions.BookmarkProjection)
            .FirstAsync(ct);

        return dto.WithComputedFields(nowUtc);
    }
}
