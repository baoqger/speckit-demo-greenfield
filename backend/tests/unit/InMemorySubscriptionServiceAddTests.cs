using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.UnitTests;

public class InMemorySubscriptionServiceAddTests
{
    [Fact]
    public async Task AddSubscriptionAsync_CreatesNewSubscription()
    {
        var service = new InMemorySubscriptionService();

        var result = await service.AddSubscriptionAsync("http://example.com/feed.xml");

        Assert.NotNull(result);
        Assert.NotEqual(string.Empty, result.Id);
        Assert.Equal("http://example.com/feed.xml", result.Url);
        Assert.Equal(1, result.DisplayOrder);
    }

    [Fact]
    public async Task AddSubscriptionAsync_TrimsWhitespaceFromUrl()
    {
        var service = new InMemorySubscriptionService();

        var result = await service.AddSubscriptionAsync("  http://example.com/feed.xml  ");

        Assert.Equal("http://example.com/feed.xml", result.Url);
    }
}
