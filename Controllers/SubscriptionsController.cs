using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Studify.Common.Extensions;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Controllers;

[ApiController]
[Authorize]
[Route("api/subscriptions")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptions;

    public SubscriptionsController(ISubscriptionService subscriptions)
    {
        _subscriptions = subscriptions;
    }

    [HttpGet]
    public async Task<ActionResult<List<SubscriptionDto>>> GetMySubscriptions(CancellationToken ct)
    {
        var list = await _subscriptions.GetSubscriptionsAsync(User.GetUserId(), ct);
        return Ok(list);
    }

    [HttpGet("{scholarshipId:int}/status")]
    public async Task<ActionResult<object>> IsSubscribed([FromRoute] int scholarshipId, CancellationToken ct)
    {
        var isSubscribed = await _subscriptions.IsSubscribedAsync(User.GetUserId(), scholarshipId, ct);
        return Ok(new { scholarshipId, isSubscribed });
    }

    // Triggered when a logged-in student clicks "Get Scholarship Updates" on a scholarship page
    [HttpPost]
    public async Task<ActionResult<SubscriptionDto>> Subscribe([FromBody] SubscribeRequest request, CancellationToken ct)
    {
        var dto = await _subscriptions.SubscribeAsync(User.GetUserId(), request, ct);
        return Ok(dto);
    }

    [HttpPut("{scholarshipId:int}")]
    public async Task<ActionResult<SubscriptionDto>> Update(
        [FromRoute] int scholarshipId, [FromBody] UpdateSubscriptionRequest request, CancellationToken ct)
    {
        var dto = await _subscriptions.UpdateAsync(User.GetUserId(), scholarshipId, request, ct);
        return Ok(dto);
    }

    [HttpDelete("{scholarshipId:int}")]
    public async Task<ActionResult<MessageResponse>> Unsubscribe([FromRoute] int scholarshipId, CancellationToken ct)
    {
        await _subscriptions.UnsubscribeAsync(User.GetUserId(), scholarshipId, ct);
        return Ok(new MessageResponse("Unsubscribed from scholarship alerts."));
    }
}
