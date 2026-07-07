using System.Net;
using System.Net.Http;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.UnitTests;

public class InMemoryFeedRefreshServiceListItemsTests
{
    [Fact]
    public async Task ListFeedItemsAsync_AfterRefresh_ReturnsStoredItems()
    {
        var subscriptionService = new StubSubscriptionService(new[]
        {
            new Subscription
            {
                Id = "sub-1",
                Url = "http://example.com/feed.xml",
                CreatedAtUtc = DateTimeOffset.UtcNow,
                DisplayOrder = 1
            }
        });

        var httpClientFactory = new StubHttpClientFactory(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""
            <rss version="2.0">
              <channel>
                <title>Sample Feed</title>
                <item>
                  <title>Item One</title>
                  <link>http://example.com/item-1</link>
                </item>
              </channel>
            </rss>
            """)
        });

        var service = new InMemoryFeedRefreshService(subscriptionService, httpClientFactory);

        await service.RefreshFeedsAsync();
        var items = await service.ListFeedItemsAsync();

        Assert.Single(items);
        Assert.Equal("Item One", items[0].Title);
        Assert.Equal("http://example.com/item-1", items[0].Link);
    }

    [Fact]
    public async Task ListFeedItemsAsync_NormalizesTitleAndLinkByTrimmingWhitespace()
    {
        var subscriptionService = new StubSubscriptionService(new[]
        {
            new Subscription
            {
                Id = "sub-1",
                Url = "http://example.com/feed.xml",
                CreatedAtUtc = DateTimeOffset.UtcNow,
                DisplayOrder = 1
            }
        });

        var httpClientFactory = new StubHttpClientFactory(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""
            <rss version="2.0">
              <channel>
                <title>Sample Feed</title>
                <item>
                  <title>  Item One  </title>
                  <link>  http://example.com/item-1  </link>
                </item>
              </channel>
            </rss>
            """)
        });

        var service = new InMemoryFeedRefreshService(subscriptionService, httpClientFactory);

        await service.RefreshFeedsAsync();
        var items = await service.ListFeedItemsAsync();

        Assert.Single(items);
        Assert.Equal("Item One", items[0].Title);
        Assert.Equal("http://example.com/item-1", items[0].Link);
    }

    private sealed class StubSubscriptionService : ISubscriptionService
    {
        private readonly IReadOnlyList<Subscription> _subscriptions;

        public StubSubscriptionService(IReadOnlyList<Subscription> subscriptions)
        {
            _subscriptions = subscriptions;
        }

        public Task<Subscription> AddSubscriptionAsync(string url, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Subscription>> ListSubscriptionsAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_subscriptions);
        }
    }

    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

        public StubHttpClientFactory(Func<HttpRequestMessage, HttpResponseMessage> handler)
        {
            _handler = handler;
        }

        public HttpClient CreateClient(string name)
        {
            return new HttpClient(new StubMessageHandler(_handler));
        }
    }

    private sealed class StubMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

        public StubMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
        {
            _handler = handler;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_handler(request));
        }
    }
}