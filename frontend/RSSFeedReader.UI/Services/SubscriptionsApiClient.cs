using System.Net;
using System.Net.Http.Json;
using RSSFeedReader.UI.Models;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionsApiClient
{
    private readonly HttpClient _httpClient;

    public SubscriptionsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<SubscriptionViewModel> AddSubscriptionAsync(string url, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("subscriptions", new { url }, cancellationToken);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new InvalidOperationException("Please enter a valid non-empty URL.");
        }

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<AddSubscriptionResponseDto>(cancellationToken: cancellationToken);

        if (payload?.Subscription is null)
        {
            throw new InvalidOperationException("API returned an unexpected response.");
        }

        return payload.Subscription;
    }

    public async Task<IReadOnlyList<SubscriptionViewModel>> ListSubscriptionsAsync(CancellationToken cancellationToken = default)
    {
        var payload = await _httpClient.GetFromJsonAsync<ListSubscriptionsResponseDto>("subscriptions", cancellationToken);

        if (payload?.Subscriptions is null)
        {
            throw new InvalidOperationException("API returned an unexpected response.");
        }

        return payload.Subscriptions;
    }

    private sealed class AddSubscriptionResponseDto
    {
        public SubscriptionViewModel? Subscription { get; init; }
    }

    private sealed class ListSubscriptionsResponseDto
    {
        public IReadOnlyList<SubscriptionViewModel>? Subscriptions { get; init; }
    }
}
