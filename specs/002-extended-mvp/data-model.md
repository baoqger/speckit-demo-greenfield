# Data Model: Extended-MVP Feed Refresh

## Entity: FeedSubscription

- **Description**: Existing subscription URL managed in MVP and used as refresh input.
- **Fields**:
  - `id`: string (server-generated unique identifier)
  - `url`: string (subscription URL)
  - `createdAtUtc`: string (ISO-8601)
  - `displayOrder`: integer (insertion order)
- **Validation Rules**:
  - URL remains required and trimmed from MVP behavior.
- **State Transitions**:
  - Existing MVP create lifecycle remains unchanged.

## Entity: FeedItem

- **Description**: Item fetched from an RSS/Atom feed during manual refresh.
- **Fields**:
  - `id`: string (generated item identifier for session tracking)
  - `subscriptionId`: string (source subscription reference)
  - `subscriptionUrl`: string (source URL snapshot)
  - `title`: string (required display text; fallback text allowed when feed title missing)
  - `link`: string (required display link)
  - `publishedAtUtc`: string? (nullable ISO-8601 if feed provides timestamp)
  - `fetchedAtUtc`: string (ISO-8601 refresh timestamp)
- **Validation Rules**:
  - `title` must not be empty after normalization.
  - `link` must not be empty for displayable item rows.
- **State Transitions**:
  - Created on successful refresh parse.
  - Replaced/updated by subsequent refreshes in current session.

## Entity: RefreshFailure

- **Description**: User-safe record of one failed subscription refresh.
- **Fields**:
  - `subscriptionId`: string
  - `subscriptionUrl`: string
  - `message`: string (user-facing, non-sensitive)
- **Validation Rules**:
  - `message` must be non-empty and avoid internal diagnostic details.

## Aggregate: RefreshResult

- **Description**: Summary response returned from manual refresh operation.
- **Fields**:
  - `requestedSubscriptionCount`: integer
  - `succeededSubscriptionCount`: integer
  - `failedSubscriptionCount`: integer
  - `items`: array of `FeedItem`
  - `failures`: array of `RefreshFailure`
- **Behavioral Rules**:
  - Supports partial success when some feeds fail.
  - Does not discard successful items when failures occur.

## Response Models

- **RefreshFeedsResponse**:
  - `result`: RefreshResult
- **ListFeedItemsResponse**:
  - `items`: array of FeedItem
