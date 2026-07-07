using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FeedsController : ControllerBase
{
    private readonly IFeedRefreshService _feedRefreshService;

    public FeedsController(IFeedRefreshService feedRefreshService)
    {
        _feedRefreshService = feedRefreshService;
    }

    [HttpGet("/api/feed-items")]
    [ProducesResponseType(typeof(ListFeedItemsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ListFeedItemsResponse>> ListFeedItems(CancellationToken cancellationToken)
    {
        var items = await _feedRefreshService.ListFeedItemsAsync(cancellationToken);

        return Ok(new ListFeedItemsResponse
        {
            Items = items
        });
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(RefreshFeedsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<RefreshFeedsResponse>> RefreshFeeds(CancellationToken cancellationToken)
    {
        var result = await _feedRefreshService.RefreshFeedsAsync(cancellationToken);

        return Ok(new RefreshFeedsResponse
        {
            Result = result
        });
    }
}
