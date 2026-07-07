using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class InMemorySubscriptionService : ISubscriptionService
{
    private readonly List<Subscription> _subscriptions = [];
    private readonly object _sync = new();

    public Task<Subscription> AddSubscriptionAsync(string url, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("Subscription URL is required.", nameof(url));
        }

        var normalizedUrl = url.Trim();

        lock (_sync)
        {
            var subscription = new Subscription
            {
                Id = Guid.NewGuid().ToString("N"),
                Url = normalizedUrl,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                DisplayOrder = _subscriptions.Count + 1
            };

            _subscriptions.Add(subscription);

            return Task.FromResult(subscription);
        }
    }

    public Task<IReadOnlyList<Subscription>> ListSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyList<Subscription>>(_subscriptions.ToList());
        }
    }
}
