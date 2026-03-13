using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class InMemorySubscriptionService : ISubscriptionService
{
    private readonly List<Subscription> _subscriptions = [];
    private readonly object _sync = new();

    public Task<Subscription> AddSubscriptionAsync(string url, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Implemented in task T013.");
    }

    public Task<IReadOnlyList<Subscription>> ListSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Implemented in task T020.");
    }
}
