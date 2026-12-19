using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Studify.Common.Extensions;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Controllers;

[ApiController]
[Authorize]
[Route("api/alert-preferences")]
public class AlertPreferencesController : ControllerBase
{
    private readonly IAlertPreferenceService _preferences;
    private readonly IUserService _users;

    public AlertPreferencesController(IAlertPreferenceService preferences, IUserService users)
    {
        _preferences = preferences;
        _users = users;
    }

    [HttpGet]
    public async Task<ActionResult<List<AlertPreferenceDto>>> GetMine(CancellationToken ct)
    {
        var list = await _preferences.GetAsync(User.GetUserId(), ct);
        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<AlertPreferenceDto>> Create([FromBody] AlertPreferenceRequest request, CancellationToken ct)
    {
        var dto = await _preferences.CreateAsync(User.GetUserId(), request, ct);
        return CreatedAtAction(nameof(GetMine), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AlertPreferenceDto>> Update(
        [FromRoute] int id, [FromBody] AlertPreferenceRequest request, CancellationToken ct)
    {
        var dto = await _preferences.UpdateAsync(User.GetUserId(), id, request, ct);
        return Ok(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<MessageResponse>> Delete([FromRoute] int id, CancellationToken ct)
    {
        await _preferences.DeleteAsync(User.GetUserId(), id, ct);
        return Ok(new MessageResponse("Alert preference removed."));
    }

    // Master toggle for receiving new scholarship email alerts
    [HttpPut("global-toggle")]
    public async Task<ActionResult<MessageResponse>> SetGlobalAlerts([FromQuery] bool enabled, CancellationToken ct)
    {
        await _users.SetNewScholarshipAlertsAsync(User.GetUserId(), enabled, ct);
        return Ok(new MessageResponse(enabled
            ? "New scholarship alerts enabled."
            : "New scholarship alerts paused."));
    }
}
