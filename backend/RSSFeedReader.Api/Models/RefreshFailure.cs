namespace RSSFeedReader.Api.Models;

public sealed class RefreshFailure
{
    public required string SubscriptionId { get; init; }

    public required string SubscriptionUrl { get; init; }

    public required string Message { get; init; }
}
