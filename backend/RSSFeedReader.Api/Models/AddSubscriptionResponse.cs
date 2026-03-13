namespace RSSFeedReader.Api.Models;

public sealed class AddSubscriptionResponse
{
    public required Subscription Subscription { get; init; }
}
