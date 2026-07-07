namespace RSSFeedReader.Api.Models;

public sealed class ListFeedItemsResponse
{
    public required IReadOnlyList<FeedItem> Items { get; init; }
}
