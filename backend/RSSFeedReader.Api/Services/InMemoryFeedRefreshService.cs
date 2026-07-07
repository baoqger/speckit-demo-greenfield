using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class InMemoryFeedRefreshService : IFeedRefreshService
{
    private readonly List<FeedItem> _feedItems = [];
    private readonly object _sync = new();

    public Task<RefreshResult> RefreshFeedsAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(new RefreshResult
            {
                RequestedSubscriptionCount = 0,
                SucceededSubscriptionCount = 0,
                FailedSubscriptionCount = 0,
                Items = _feedItems.ToList(),
                Failures = []
            });
        }
    }

    public Task<IReadOnlyList<FeedItem>> ListFeedItemsAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<FeedItem>>(_feedItems.ToList());
        }
    }
}
