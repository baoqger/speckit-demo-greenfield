namespace RSSFeedReader.Api.Models;

public sealed class ListSubscriptionsResponse
{
    public required IReadOnlyList<Subscription> Subscriptions { get; init; }
}
