namespace RSSFeedReader.Api.Models;

public sealed class RefreshResult
{
    public required int RequestedSubscriptionCount { get; init; }

    public required int SucceededSubscriptionCount { get; init; }

    public required int FailedSubscriptionCount { get; init; }

    public required IReadOnlyList<FeedItem> Items { get; init; }

    public required IReadOnlyList<RefreshFailure> Failures { get; init; }
}
