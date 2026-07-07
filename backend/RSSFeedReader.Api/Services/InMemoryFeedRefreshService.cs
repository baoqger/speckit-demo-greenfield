using RSSFeedReader.Api.Models;
using System.ServiceModel.Syndication;
using System.Xml;

namespace RSSFeedReader.Api.Services;

public sealed class InMemoryFeedRefreshService : IFeedRefreshService
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly List<FeedItem> _feedItems = [];
    private readonly object _sync = new();

    public InMemoryFeedRefreshService(ISubscriptionService subscriptionService, IHttpClientFactory httpClientFactory)
    {
        _subscriptionService = subscriptionService;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<RefreshResult> RefreshFeedsAsync(CancellationToken cancellationToken = default)
    {
        var subscriptions = await _subscriptionService.ListSubscriptionsAsync(cancellationToken);
        var refreshedItems = new List<FeedItem>();
        var failures = new List<RefreshFailure>();
        var succeededCount = 0;
        var httpClient = _httpClientFactory.CreateClient("FeedFetcher");

        foreach (var subscription in subscriptions)
        {
            try
            {
                await using var stream = await httpClient.GetStreamAsync(subscription.Url, cancellationToken);
                using var xmlReader = XmlReader.Create(stream, new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null
                });

                var feed = SyndicationFeed.Load(xmlReader);
                var fetchedAt = DateTimeOffset.UtcNow;

                foreach (var item in feed?.Items ?? Enumerable.Empty<SyndicationItem>())
                {
                    var link = item.Links.FirstOrDefault(link => link.Uri is not null)?.Uri?.ToString();
                    if (string.IsNullOrWhiteSpace(link))
                    {
                        continue;
                    }
                    link = link.Trim();

                    var title = item.Title?.Text;
                    if (string.IsNullOrWhiteSpace(title))
                    {
                        title = "(untitled item)";
                    }
                    else
                    {
                        title = title.Trim();
                    }

                    refreshedItems.Add(new FeedItem
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        SubscriptionId = subscription.Id,
                        SubscriptionUrl = subscription.Url,
                        Title = title,
                        Link = link,
                        PublishedAtUtc = item.PublishDate == DateTimeOffset.MinValue ? null : item.PublishDate,
                        FetchedAtUtc = fetchedAt
                    });
                }

                succeededCount++;
            }
            catch
            {
                failures.Add(new RefreshFailure
                {
                    SubscriptionId = subscription.Id,
                    SubscriptionUrl = subscription.Url,
                    Message = "Failed to load feed."
                });
            }
        }

        lock (_sync)
        {
            _feedItems.Clear();
            _feedItems.AddRange(refreshedItems);
        }

        return new RefreshResult
        {
            RequestedSubscriptionCount = subscriptions.Count,
            SucceededSubscriptionCount = succeededCount,
            FailedSubscriptionCount = failures.Count,
            Items = refreshedItems,
            Failures = failures
        };
    }

    public Task<IReadOnlyList<FeedItem>> ListFeedItemsAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<FeedItem>>(_feedItems.ToList());
        }
    }
}
