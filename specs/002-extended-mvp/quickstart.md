# Quickstart: Extended-MVP Feed Refresh

## Prerequisites

- .NET 9 SDK installed
- Git working copy on branch `002-extended-mvp`
- Existing MVP subscription endpoints and UI are already working

## 1. Prepare Local Configuration

1. Confirm backend launch profile exposes `http://localhost:5151`.
2. Confirm frontend launch profile exposes `http://localhost:5213`.
3. Confirm frontend `wwwroot/appsettings.json` points to `http://localhost:5151/api/`.
4. Confirm backend CORS allows frontend origins.

## 2. Implement Backend Refresh and Item APIs

1. Add feed refresh service logic that iterates current subscriptions and fetches each feed.
2. Parse RSS/Atom entries into session-scoped `FeedItem` records (title + link minimum).
3. Return partial-success capable refresh summaries.
4. Add `POST /api/feeds/refresh` endpoint.
5. Add `GET /api/feed-items` endpoint.

## 3. Implement Frontend Refresh UX

1. Add a manual "Refresh" action on the subscriptions page.
2. Call refresh endpoint and show resulting item list.
3. Render each item with visible title and openable link.
4. Show user-safe failure messaging when one or more feeds fail.

## 4. Validate with Automated Tests

1. Run backend unit tests for feed refresh service behavior.
2. Run backend integration tests for refresh and feed-item endpoints.
3. Run frontend build verification.

## 5. Run Locally and Verify Extended-MVP Behavior

1. Start backend API.
2. Start frontend UI.
3. Add known-good subscription URL if none exists, such as `https://devblogs.microsoft.com/dotnet/feed/`.
4. Trigger manual refresh.
5. Verify at least one fetched item appears with title and link.
6. Add one invalid or unreachable feed URL and refresh again.
7. Verify successful items still appear and a failure message is shown.

## 6. Extended-MVP Completion Check

- Manual refresh is user-triggered and not automatic.
- Item display includes title and link fields.
- Failure messaging is clear and non-technical.
- Partial success keeps valid feed items visible.
- Data remains session-scoped for this phase.
