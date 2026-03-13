# Data Model: MVP RSS Subscriptions

## Entity: Subscription

- **Description**: A single feed subscription entered by the user during the current app session.
- **Fields**:
  - `id`: string (server-generated unique identifier)
  - `url`: string (user-supplied feed URL)
  - `createdAtUtc`: string (ISO-8601 timestamp)
  - `displayOrder`: integer (1-based insertion index)
- **Validation Rules**:
  - `url` is required and trimmed.
  - `url` must not be empty after trimming whitespace.
  - Duplicate `url` values are allowed in MVP.
- **State Transitions**:
  - `Created` when a valid non-empty add request is submitted.
  - No update/delete lifecycle in MVP.

## Aggregate: SubscriptionList

- **Description**: Ordered in-memory collection of `Subscription` entities for one runtime session.
- **Behavioral Rules**:
  - New subscriptions append to the end of the list.
  - List resets when application process restarts.
  - Read operations return all subscriptions in insertion order.

## Request/Response Models

- **AddSubscriptionRequest**:
  - `url`: string
- **AddSubscriptionResponse**:
  - `subscription`: Subscription
- **ListSubscriptionsResponse**:
  - `subscriptions`: array of Subscription

## Relationships

- `SubscriptionList` contains zero to many `Subscription` items.
- No additional entities or external relationships are in MVP scope.
