namespace RSSFeedReader.UI.Models;

public sealed class SubscriptionViewModel
{
    public required string Id { get; init; }

    public required string Url { get; init; }

    public required DateTimeOffset CreatedAtUtc { get; init; }

    public required int DisplayOrder { get; init; }
}
