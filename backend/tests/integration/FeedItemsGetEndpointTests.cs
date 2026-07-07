using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.IntegrationTests;

public class FeedItemsGetEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FeedItemsGetEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IHttpClientFactory>();
                    services.AddSingleton<IHttpClientFactory>(new StubHttpClientFactory(_ =>
                    {
                        return new HttpResponseMessage(HttpStatusCode.OK)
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
                        };
                    }));
                });
            })
            .CreateClient();
    }

    [Fact]
    public async Task GetFeedItems_AfterRefresh_ReturnsExpectedPayloadShape()
    {
        var addSubscriptionResponse = await _client.PostAsJsonAsync("/api/subscriptions", new
        {
            url = "http://example.com/feed.xml"
        });
        var refreshResponse = await _client.PostAsync("/api/feeds/refresh", content: null);
        var getResponse = await _client.GetAsync("/api/feed-items");

        Assert.Equal(HttpStatusCode.Created, addSubscriptionResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var payload = await getResponse.Content.ReadFromJsonAsync<ListFeedItemsResponse>();
        Assert.NotNull(payload);
        Assert.NotNull(payload.Items);
        Assert.NotEmpty(payload.Items);
        Assert.Equal("Item One", payload.Items[0].Title);
        Assert.Equal("http://example.com/item-1", payload.Items[0].Link);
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