using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Studify.Common;
using Studify.Common.Extensions;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Controllers;

[ApiController]
[Route("api/scholarships")]
public class ScholarshipsController : ControllerBase
{
    private readonly IScholarshipService _scholarships;

    public ScholarshipsController(IScholarshipService scholarships)
    {
        _scholarships = scholarships;
    }

    // Public search with query parameters (Hero search & left filter bar)
    // Example: GET /api/scholarships?country=Germany&degreeLevel=Master's&fieldOfStudy=Computer%20Science&scholarshipType=Fully%20Funded&languageProficiency=IELTS&page=1
    [HttpGet]
    public async Task<ActionResult<PagedResult<ScholarshipSummaryDto>>> Search(
        [FromQuery] ScholarshipQueryParameters query, CancellationToken ct)
    {
        var result = await _scholarships.SearchAsync(query, User.GetUserIdOrNull(), User.IsAdmin(), ct);
        return Ok(result);
    }

    // Distinct filter options for Hero dropdowns and left sidebar filter bar
    [HttpGet("filters")]
    public async Task<ActionResult<ScholarshipFilterOptionsDto>> GetFilters(CancellationToken ct)
    {
        var options = await _scholarships.GetFilterOptionsAsync(ct);
        return Ok(options);
    }

    [HttpGet("featured")]
    public async Task<ActionResult<List<ScholarshipSummaryDto>>> GetFeatured([FromQuery] int count = 6, CancellationToken ct = default)
    {
        var items = await _scholarships.GetFeaturedAsync(count, ct);
        return Ok(items);
    }

    [HttpGet("closing-soon")]
    public async Task<ActionResult<List<ScholarshipSummaryDto>>> GetClosingSoon(
        [FromQuery] int days = 30, [FromQuery] int count = 6, CancellationToken ct = default)
    {
        var items = await _scholarships.GetClosingSoonAsync(days, count, ct);
        return Ok(items);
    }

    [HttpGet("showcase")]
    public async Task<ActionResult<HomeShowcaseDto>> GetShowcase(CancellationToken ct = default)
    {
        var showcase = await _scholarships.GetHomeShowcaseAsync(ct);
        return Ok(showcase);
    }

    // Route parameter: GET /api/scholarships/{id:int}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ScholarshipDetailDto>> GetById(
        [FromRoute] int id, [FromQuery] bool countView = true, CancellationToken ct = default)
    {
        var dto = await _scholarships.GetByIdAsync(id, User.GetUserIdOrNull(), User.IsAdmin(), countView, ct);
        return Ok(dto);
    }

    [HttpGet("{id:int}/similar")]
    public async Task<ActionResult<List<ScholarshipSummaryDto>>> GetSimilar(
        [FromRoute] int id, [FromQuery] int count = 4, CancellationToken ct = default)
    {
        var items = await _scholarships.GetSimilarAsync(id, count, ct);
        return Ok(items);
    }

    [HttpGet("{id:int}/updates")]
    public async Task<ActionResult<List<ScholarshipUpdateDto>>> GetUpdates([FromRoute] int id, CancellationToken ct)
    {
        var updates = await _scholarships.GetUpdatesAsync(id, ct);
        return Ok(updates);
    }

    // ---------------- Admin RBAC endpoints ----------------

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpPost]
    public async Task<ActionResult<ScholarshipDetailDto>> Create(
        [FromBody] ScholarshipUpsertRequest request, CancellationToken ct)
    {
        var created = await _scholarships.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ScholarshipDetailDto>> Update(
        [FromRoute] int id, [FromBody] ScholarshipUpsertRequest request, CancellationToken ct)
    {
        var updated = await _scholarships.UpdateAsync(id, request, ct);
        return Ok(updated);
    }

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpPatch("{id:int}/active")]
    public async Task<ActionResult<ScholarshipDetailDto>> SetActive(
        [FromRoute] int id, [FromQuery] bool isActive, CancellationToken ct)
    {
        var updated = await _scholarships.SetActiveAsync(id, isActive, ct);
        return Ok(updated);
    }

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<MessageResponse>> Delete([FromRoute] int id, CancellationToken ct)
    {
        await _scholarships.DeleteAsync(id, ct);
        return Ok(new MessageResponse("Scholarship deleted successfully."));
    }

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpPost("{id:int}/updates")]
    public async Task<ActionResult<ScholarshipUpdateDto>> AddUpdate(
        [FromRoute] int id, [FromBody] CreateScholarshipUpdateRequest request, CancellationToken ct)
    {
        var created = await _scholarships.AddUpdateAsync(id, request, ct);
        return CreatedAtAction(nameof(GetUpdates), new { id }, created);
    }

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpDelete("{id:int}/updates/{updateId:int}")]
    public async Task<ActionResult<MessageResponse>> DeleteUpdate(
        [FromRoute] int id, [FromRoute] int updateId, CancellationToken ct)
    {
        await _scholarships.DeleteUpdateAsync(id, updateId, ct);
        return Ok(new MessageResponse("Scholarship update deleted."));
    }
}
