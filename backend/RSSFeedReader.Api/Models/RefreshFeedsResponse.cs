namespace RSSFeedReader.Api.Models;

public sealed class RefreshFeedsResponse
{
    public required RefreshResult Result { get; init; }
}
