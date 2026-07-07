using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.IntegrationTests;

public class FeedsRefreshEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FeedsRefreshEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IHttpClientFactory>();
                    services.AddSingleton<IHttpClientFactory>(new StubHttpClientFactory(request =>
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
                    }));
                });
            })
            .CreateClient();
    }

    [Fact]
    public async Task PostFeedsRefresh_WithSubscription_ReturnsSuccessfulSummary()
    {
        var addSubscriptionResponse = await _client.PostAsJsonAsync("/api/subscriptions", new
        {
            url = "http://example.com/feed.xml"
        });

        var refreshResponse = await _client.PostAsync("/api/feeds/refresh", content: null);

        Assert.Equal(HttpStatusCode.Created, addSubscriptionResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);

        var payload = await refreshResponse.Content.ReadFromJsonAsync<RefreshFeedsResponse>();
        Assert.NotNull(payload);
        Assert.Equal(1, payload.Result.RequestedSubscriptionCount);
        Assert.Equal(1, payload.Result.SucceededSubscriptionCount);
        Assert.Equal(0, payload.Result.FailedSubscriptionCount);
        Assert.NotEmpty(payload.Result.Items);
    }

    [Fact]
    public async Task PostFeedsRefresh_WithNoSubscriptions_ReturnsEmptySummary()
    {
        var refreshResponse = await _client.PostAsync("/api/feeds/refresh", content: null);

        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);

        var payload = await refreshResponse.Content.ReadFromJsonAsync<RefreshFeedsResponse>();
        Assert.NotNull(payload);
        Assert.Equal(0, payload.Result.RequestedSubscriptionCount);
        Assert.Equal(0, payload.Result.SucceededSubscriptionCount);
        Assert.Equal(0, payload.Result.FailedSubscriptionCount);
        Assert.Empty(payload.Result.Items);
        Assert.Empty(payload.Result.Failures);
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