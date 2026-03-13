namespace RSSFeedReader.Api.Models;

public sealed class Subscription
{
    public required string Id { get; init; }

    public required string Url { get; init; }

    public required DateTimeOffset CreatedAtUtc { get; init; }

    public required int DisplayOrder { get; init; }
}
