namespace RSSFeedReader.UI.Models;

public sealed class FeedItemViewModel
{
    public required string Id { get; init; }

    public required string SubscriptionId { get; init; }

    public required string SubscriptionUrl { get; init; }

    public required string Title { get; init; }

    public required string Link { get; init; }

    public DateTimeOffset? PublishedAtUtc { get; init; }

    public required DateTimeOffset FetchedAtUtc { get; init; }
}
