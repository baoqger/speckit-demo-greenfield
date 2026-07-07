using System.Net;
using System.Net.Http;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.UnitTests;

public class InMemoryFeedRefreshServiceRefreshTests
{
    [Fact]
    public async Task RefreshFeedsAsync_WithNoSubscriptions_ReturnsEmptyResult()
    {
        var subscriptionService = new StubSubscriptionService([]);
        var httpClientFactory = new StubHttpClientFactory(_ => throw new InvalidOperationException("No request expected."));
        var service = new InMemoryFeedRefreshService(subscriptionService, httpClientFactory);

        var result = await service.RefreshFeedsAsync();

        Assert.Equal(0, result.RequestedSubscriptionCount);
        Assert.Equal(0, result.SucceededSubscriptionCount);
        Assert.Equal(0, result.FailedSubscriptionCount);
        Assert.Empty(result.Items);
        Assert.Empty(result.Failures);
    }

    [Fact]
    public async Task RefreshFeedsAsync_WithMixedResults_ReturnsPartialSuccessCounts()
    {
        var subscriptions = new[]
        {
            new Subscription
            {
                Id = "sub-1",
                Url = "http://example.com/success.xml",
                CreatedAtUtc = DateTimeOffset.UtcNow,
                DisplayOrder = 1
            },
            new Subscription
            {
                Id = "sub-2",
                Url = "http://example.com/failure.xml",
                CreatedAtUtc = DateTimeOffset.UtcNow,
                DisplayOrder = 2
            }
        };

        var subscriptionService = new StubSubscriptionService(subscriptions);
        var httpClientFactory = new StubHttpClientFactory(request =>
        {
            if (request.RequestUri?.AbsoluteUri.Contains("success.xml", StringComparison.OrdinalIgnoreCase) == true)
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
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
                };
            }

            throw new HttpRequestException("Simulated fetch failure.");
        });

        var service = new InMemoryFeedRefreshService(subscriptionService, httpClientFactory);

        var result = await service.RefreshFeedsAsync();

        Assert.Equal(2, result.RequestedSubscriptionCount);
        Assert.Equal(1, result.SucceededSubscriptionCount);
        Assert.Equal(1, result.FailedSubscriptionCount);
        Assert.Single(result.Items);
        Assert.Single(result.Failures);
        Assert.Equal("Item One", result.Items[0].Title);
        Assert.Equal("http://example.com/item-1", result.Items[0].Link);
        Assert.Equal("sub-1", result.Items[0].SubscriptionId);
        Assert.Equal("sub-2", result.Failures[0].SubscriptionId);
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