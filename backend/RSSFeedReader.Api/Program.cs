using RSSFeedReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicyName = "FrontendOrigins";

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        if (!builder.Environment.IsDevelopment())
        {
            context.ProblemDetails.Detail = null;
        }
    };
});
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5010",
                "https://localhost:7252",
                "http://localhost:5213",
                "https://localhost:7025")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddSingleton<ISubscriptionService, InMemorySubscriptionService>();
builder.Services.AddSingleton<IFeedRefreshService, InMemoryFeedRefreshService>();
builder.Services.AddHttpClient("FeedFetcher", client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors(CorsPolicyName);

app.MapControllers();

app.Run();

public partial class Program
{
}
