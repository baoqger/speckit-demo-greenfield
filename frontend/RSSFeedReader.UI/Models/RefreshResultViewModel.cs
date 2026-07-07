namespace RSSFeedReader.UI.Models;

public sealed class RefreshResultViewModel
{
    public required int RequestedSubscriptionCount { get; init; }

    public required int SucceededSubscriptionCount { get; init; }

    public required int FailedSubscriptionCount { get; init; }

    public required IReadOnlyList<FeedItemViewModel> Items { get; init; }

    public required IReadOnlyList<RefreshFailureViewModel> Failures { get; init; }
}

public sealed class RefreshFailureViewModel
{
    public required string SubscriptionId { get; init; }

    public required string SubscriptionUrl { get; init; }

    public required string Message { get; init; }
}
