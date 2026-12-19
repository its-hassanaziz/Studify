using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Studify.Common.Extensions;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Controllers;

[ApiController]
[Authorize]
[Route("api/bookmarks")]
public class BookmarksController : ControllerBase
{
    private readonly IBookmarkService _bookmarks;

    public BookmarksController(IBookmarkService bookmarks)
    {
        _bookmarks = bookmarks;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookmarkDto>>> GetMyBookmarks(CancellationToken ct)
    {
        var list = await _bookmarks.GetBookmarksAsync(User.GetUserId(), ct);
        return Ok(list);
    }

    [HttpGet("{scholarshipId:int}/status")]
    public async Task<ActionResult<object>> IsBookmarked([FromRoute] int scholarshipId, CancellationToken ct)
    {
        var isBookmarked = await _bookmarks.IsBookmarkedAsync(User.GetUserId(), scholarshipId, ct);
        return Ok(new { scholarshipId, isBookmarked });
    }

    [HttpPost]
    public async Task<ActionResult<BookmarkDto>> Add([FromBody] AddBookmarkRequest request, CancellationToken ct)
    {
        var dto = await _bookmarks.AddAsync(User.GetUserId(), request, ct);
        return Ok(dto);
    }

    [HttpPost("{scholarshipId:int}/toggle")]
    public async Task<ActionResult<object>> Toggle([FromRoute] int scholarshipId, CancellationToken ct)
    {
        var isBookmarked = await _bookmarks.ToggleAsync(User.GetUserId(), scholarshipId, ct);
        return Ok(new { scholarshipId, isBookmarked });
    }

    [HttpPut("{scholarshipId:int}/notes")]
    public async Task<ActionResult<BookmarkDto>> UpdateNotes(
        [FromRoute] int scholarshipId, [FromBody] UpdateBookmarkNotesRequest request, CancellationToken ct)
    {
        var dto = await _bookmarks.UpdateNotesAsync(User.GetUserId(), scholarshipId, request.Notes, ct);
        return Ok(dto);
    }

    [HttpDelete("{scholarshipId:int}")]
    public async Task<ActionResult<MessageResponse>> Remove([FromRoute] int scholarshipId, CancellationToken ct)
    {
        await _bookmarks.RemoveAsync(User.GetUserId(), scholarshipId, ct);
        return Ok(new MessageResponse("Bookmark removed."));
    }
}
