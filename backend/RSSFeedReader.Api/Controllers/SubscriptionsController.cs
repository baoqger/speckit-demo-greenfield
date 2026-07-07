using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionsController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ListSubscriptionsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ListSubscriptionsResponse>> ListSubscriptions(CancellationToken cancellationToken)
    {
        var subscriptions = await _subscriptionService.ListSubscriptionsAsync(cancellationToken);

        return Ok(new ListSubscriptionsResponse
        {
            Subscriptions = subscriptions
        });
    }

    [HttpPost]
    [ProducesResponseType(typeof(AddSubscriptionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AddSubscriptionResponse>> AddSubscription(
        [FromBody] AddSubscriptionRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid subscription URL",
                Detail = "The url field is required."
            });
        }

        var subscription = await _subscriptionService.AddSubscriptionAsync(request.Url, cancellationToken);
        var response = new AddSubscriptionResponse
        {
            Subscription = subscription
        };

        return StatusCode(StatusCodes.Status201Created, response);
    }
}
