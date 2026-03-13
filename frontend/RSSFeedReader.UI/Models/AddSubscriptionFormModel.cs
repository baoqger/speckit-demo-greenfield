using System.ComponentModel.DataAnnotations;

namespace RSSFeedReader.UI.Models;

public sealed class AddSubscriptionFormModel
{
    [Required(ErrorMessage = "Please enter a feed URL.")]
    public string Url { get; set; } = string.Empty;
}
