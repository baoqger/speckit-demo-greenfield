using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.IntegrationTests;

public class SubscriptionsGetEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public SubscriptionsGetEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetSubscriptions_ReturnsSubscriptionsInInsertionOrder()
    {
        var firstUrl = $"http://example.com/{Guid.NewGuid():N}-1.xml";
        var secondUrl = $"http://example.com/{Guid.NewGuid():N}-2.xml";

        var firstPostResponse = await _client.PostAsJsonAsync("/api/subscriptions", new { url = firstUrl });
        var secondPostResponse = await _client.PostAsJsonAsync("/api/subscriptions", new { url = secondUrl });
        var getResponse = await _client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.Created, firstPostResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secondPostResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var payload = await getResponse.Content.ReadFromJsonAsync<ListSubscriptionsResponse>();

        Assert.NotNull(payload);
        Assert.NotNull(payload.Subscriptions);

        var firstMatchIndex = payload.Subscriptions
            .Select((subscription, index) => new { subscription.Url, Index = index })
            .Single(item => item.Url == firstUrl)
            .Index;

        var secondMatchIndex = payload.Subscriptions
            .Select((subscription, index) => new { subscription.Url, Index = index })
            .Single(item => item.Url == secondUrl)
            .Index;

        Assert.True(firstMatchIndex < secondMatchIndex);
    }
}