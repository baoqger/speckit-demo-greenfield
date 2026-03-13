using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RSSFeedReader.Api.IntegrationTests;

public class SubscriptionsPostEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public SubscriptionsPostEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostSubscriptions_WithValidUrl_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/api/subscriptions", new
        {
            url = "http://example.com/feed.xml"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task PostSubscriptions_WithBlankUrl_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/subscriptions", new
        {
            url = "   "
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
