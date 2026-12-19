using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Studify.Common;
using Studify.Common.Extensions;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Controllers;

[ApiController]
[Authorize]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboards;
    private readonly INotificationService _notifications;

    public DashboardController(IDashboardService dashboards, INotificationService notifications)
    {
        _dashboards = dashboards;
        _notifications = notifications;
    }

    [HttpGet("student")]
    public async Task<ActionResult<StudentDashboardDto>> GetStudentDashboard(CancellationToken ct)
    {
        var dto = await _dashboards.GetStudentDashboardAsync(User.GetUserId(), ct);
        return Ok(dto);
    }

    [HttpGet("notifications")]
    public async Task<ActionResult<PagedResult<NotificationDto>>> GetMyNotifications(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _notifications.GetUserNotificationsAsync(User.GetUserId(), page, pageSize, ct);
        return Ok(result);
    }

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpGet("admin")]
    public async Task<ActionResult<AdminDashboardDto>> GetAdminDashboard(CancellationToken ct)
    {
        var dto = await _dashboards.GetAdminDashboardAsync(ct);
        return Ok(dto);
    }
}
