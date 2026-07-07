using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.UnitTests;

public class InMemorySubscriptionServiceListTests
{
    [Fact]
    public async Task ListSubscriptionsAsync_WithNoSubscriptions_ReturnsEmptyList()
    {
        var service = new InMemorySubscriptionService();

        var result = await service.ListSubscriptionsAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task ListSubscriptionsAsync_ReturnsSubscriptionsInInsertionOrder()
    {
        var service = new InMemorySubscriptionService();

        await service.AddSubscriptionAsync("http://example.com/first.xml");
        await service.AddSubscriptionAsync("http://example.com/second.xml");

        var result = await service.ListSubscriptionsAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("http://example.com/first.xml", result[0].Url);
        Assert.Equal("http://example.com/second.xml", result[1].Url);
        Assert.Equal(1, result[0].DisplayOrder);
        Assert.Equal(2, result[1].DisplayOrder);
    }
}