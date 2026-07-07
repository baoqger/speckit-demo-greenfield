using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public interface IFeedRefreshService
{
    Task<RefreshResult> RefreshFeedsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FeedItem>> ListFeedItemsAsync(CancellationToken cancellationToken = default);
}
