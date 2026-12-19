using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Studify.Common;
using Studify.Common.Extensions;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Controllers;

[ApiController]
[Authorize(Policy = AppConstants.Policies.AdminOnly)]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IUserService _users;
    private readonly INotificationService _notifications;

    public AdminController(IUserService users, INotificationService notifications)
    {
        _users = users;
        _notifications = notifications;
    }

    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<UserDto>>> GetUsers(
        [FromQuery] UserQueryParameters query, CancellationToken ct)
    {
        var result = await _users.GetUsersAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("users/{userId:int}")]
    public async Task<ActionResult<UserDto>> GetUser([FromRoute] int userId, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(userId, ct);
        return Ok(user);
    }

    [HttpPut("users/{userId:int}/role")]
    public async Task<ActionResult<UserDto>> ChangeRole(
        [FromRoute] int userId, [FromBody] ChangeRoleRequest request, CancellationToken ct)
    {
        var updated = await _users.ChangeRoleAsync(User.GetUserId(), userId, request.Role, ct);
        return Ok(updated);
    }

    [HttpPut("users/{userId:int}/status")]
    public async Task<ActionResult<UserDto>> ChangeStatus(
        [FromRoute] int userId, [FromBody] ChangeUserStatusRequest request, CancellationToken ct)
    {
        var updated = await _users.SetStatusAsync(User.GetUserId(), userId, request.IsActive, ct);
        return Ok(updated);
    }

    [HttpDelete("users/{userId:int}")]
    public async Task<ActionResult<MessageResponse>> DeleteUser([FromRoute] int userId, CancellationToken ct)
    {
        await _users.DeleteUserAsync(User.GetUserId(), userId, ct);
        return Ok(new MessageResponse("User deleted successfully."));
    }

    [HttpGet("notifications")]
    public async Task<ActionResult<PagedResult<NotificationDto>>> GetAllNotifications(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
    {
        var result = await _notifications.GetAllNotificationsAsync(page, pageSize, ct);
        return Ok(result);
    }

    // Allows admins to manually trigger an immediate alert & email dispatch cycle
    [HttpPost("notifications/dispatch")]
    public async Task<ActionResult<object>> TriggerDispatch(CancellationToken ct)
    {
        var deadlines = await _notifications.QueueDeadlineRemindersAsync(ct);
        var updates = await _notifications.QueueScholarshipUpdateAlertsAsync(ct);
        var newScholarships = await _notifications.QueueNewScholarshipAlertsAsync(ct);
        var sent = await _notifications.DispatchPendingAsync(100, ct);

        return Ok(new
        {
            deadlineRemindersQueued = deadlines,
            updateAlertsQueued = updates,
            newScholarshipAlertsQueued = newScholarships,
            emailsDispatched = sent
        });
    }

    [HttpPost("notifications/retry-failed")]
    public async Task<ActionResult<object>> RetryFailedNotifications(CancellationToken ct)
    {
        var sent = await _notifications.RetryFailedAndDispatchAsync(ct);
        return Ok(new { emailsDispatched = sent });
    }
}
