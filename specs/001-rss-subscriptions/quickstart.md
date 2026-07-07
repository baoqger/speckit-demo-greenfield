# Quickstart: MVP RSS Subscriptions

## Prerequisites

- .NET 9 SDK installed
- Git working copy on branch `001-rss-subscriptions`

## 1. Create Solution Skeleton

1. Create backend Web API project under `backend/RSSFeedReader.Api`.
2. Create frontend Blazor WebAssembly project under `frontend/RSSFeedReader.UI`.
3. Remove default Blazor demo pages (`Home.razor`, `Counter.razor`, `Weather.razor`) and update
   navigation so only MVP routes remain.
4. Restore dependencies for the full solution with `dotnet restore RSSFeedReader.sln`.

## 2. Implement MVP API

1. Add in-memory subscription service in backend.
2. Implement `POST /api/subscriptions` for adding non-empty URLs.
3. Implement `GET /api/subscriptions` for returning insertion-ordered list.
4. Configure CORS to allow only the frontend origin.
5. Ensure API error responses do not expose stack traces.

## 3. Implement MVP UI

1. Build a single subscription page with URL input and Add button.
2. Call backend add endpoint when user submits URL.
3. Refresh or update local UI state from list endpoint after successful add.
4. Render empty-state message when list is empty.

## 4. Validate with Automated Tests

1. Run backend unit tests for subscription service behaviors.
2. Run backend integration tests for add/list endpoints and blank URL rejection.

## 5. Run Locally

1. Start backend API and confirm listening port (default `http://localhost:5151`).
2. Set frontend API base URL in `wwwroot/appsettings.json`.
3. Start frontend (default `http://localhost:5213`).
4. Add two subscription URLs and verify both appear immediately in order.
5. Reload app and verify subscriptions reset (in-memory only).

## 6. MVP Completion Check

- User can paste URL and add subscription.
- UI shows updated list immediately.
- No feed fetching, feed item display, or persistence behavior present.

## 7. API Contract Alignment Notes

- OpenAPI server URL aligns with backend local HTTP profile: `http://localhost:5151`.
- `POST /api/subscriptions` maps to `AddSubscription` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`.
- `GET /api/subscriptions` maps to `ListSubscriptions` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`.
- In-memory ordered storage behavior is implemented in `backend/RSSFeedReader.Api/Services/InMemorySubscriptionService.cs`.
- Request/response schema models map to:
   - `backend/RSSFeedReader.Api/Models/AddSubscriptionRequest.cs`
   - `backend/RSSFeedReader.Api/Models/AddSubscriptionResponse.cs`
   - `backend/RSSFeedReader.Api/Models/ListSubscriptionsResponse.cs`

## 8. Verification Notes (2026-07-07)

### Automated validation

1. `dotnet restore RSSFeedReader.sln` succeeded.
2. `dotnet test backend/tests/unit/RSSFeedReader.Api.UnitTests.csproj` succeeded (4 passed, 0 failed).
3. `dotnet test backend/tests/integration/RSSFeedReader.Api.IntegrationTests.csproj` succeeded (3 passed, 0 failed).
4. `dotnet build frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj` succeeded.

### Live quickstart smoke validation

1. Backend started with `dotnet run --project backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj --launch-profile http` and listened on `http://localhost:5151`.
2. Frontend started with `dotnet run --project frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj --launch-profile http` and listened on `http://localhost:5213`.
3. Runtime checks passed:
    - Initial GET subscription count: `0`
    - After two POSTs, GET subscription count: `2`
    - Last two URLs remained insertion-ordered:
       - `http://example.com/phase5-first.xml`
       - `http://example.com/phase5-second.xml`
    - Frontend root responded with HTTP `200`.
