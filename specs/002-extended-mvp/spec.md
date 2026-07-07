# Feature Specification: Extended-MVP Feed Refresh

**Feature Branch**: `002-extended-mvp`  
**Created**: 2026-07-07  
**Status**: Draft  
**Input**: User description: "MVP RSS reader is finished, lets build Extended-MVP"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Refresh Feeds Manually (Priority: P1)

As a local user with existing subscriptions, I can trigger a manual refresh so the app fetches the latest feed entries.

**Why this priority**: Manual refresh is the core capability that differentiates Extended-MVP from MVP and unlocks feed reading value.

**Independent Test**: With at least one known-good subscription, trigger refresh and verify the app returns one or more fetched entries for that subscription.

**Acceptance Scenarios**:

1. **Given** at least one saved subscription, **When** the user starts a manual refresh, **Then** the app attempts to fetch content for each subscription in the current session.
2. **Given** a successful refresh, **When** fetching completes, **Then** the app records fetched entries with at least title and link for display.

---

### User Story 2 - View Refreshed Items (Priority: P2)

As a user, I can see refreshed feed items so I can quickly review what is new from my subscriptions.

**Why this priority**: Fetching has limited value unless users can view the resulting feed items.

**Independent Test**: After a successful refresh, open the subscriptions page and verify item rows show a title and link that can be opened.

**Acceptance Scenarios**:

1. **Given** feed items were fetched during refresh, **When** the user views results, **Then** each displayed item includes a readable title and a link target.
2. **Given** multiple feeds return items, **When** results are shown, **Then** items from all successfully fetched subscriptions are visible in the same session.

---

### User Story 3 - Handle Refresh Failures Clearly (Priority: P3)

As a user, I receive a clear failure message when refresh cannot load a feed so I understand what happened and can retry.

**Why this priority**: Basic error feedback is explicitly required for Extended-MVP and prevents silent failure.

**Independent Test**: Include at least one unreachable or invalid feed URL, trigger refresh, and verify the UI shows a "Failed to load feed" style message.

**Acceptance Scenarios**:

1. **Given** one or more feeds fail during refresh, **When** refresh completes, **Then** the app shows a failure message understandable to non-technical users.
2. **Given** some feeds succeed and others fail, **When** results are displayed, **Then** successful items remain visible while failure messaging is still presented.

### Edge Cases

- User triggers refresh with zero subscriptions saved.
- A subscription URL responds but returns no items.
- A feed item has missing title but valid link.
- One feed is unavailable while others are reachable.
- User triggers refresh again immediately after a prior refresh.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST provide a user-initiated manual refresh action for current-session subscriptions.
- **FR-002**: System MUST attempt to fetch feed content for each saved subscription during manual refresh.
- **FR-003**: System MUST extract and store item title and item link for each fetched entry that can be displayed.
- **FR-004**: System MUST display fetched items in the user interface after refresh completes.
- **FR-005**: System MUST allow users to open each displayed item through its link.
- **FR-006**: System MUST present a clear failure message when a feed cannot be loaded during refresh.
- **FR-007**: System MUST support partial success, where successful feeds still produce visible items even if other feeds fail.
- **FR-008**: System MUST keep refresh behavior manual-only for this phase (no automatic background refresh).
- **FR-009**: System MUST keep Extended-MVP data session-scoped for local usage unless explicitly changed in a future phase.

### Key Entities *(include if feature involves data)*

- **Feed Subscription**: A saved source URL defined in MVP that can be refreshed for items.
- **Feed Item**: A single fetched entry containing at minimum title, link, source subscription reference, and fetch timestamp.
- **Refresh Result**: A session-level outcome object summarizing successful fetches, failed fetches, and user-visible messages.

## Assumptions

- Extended-MVP continues to target a single local user and local development workflows.
- A known-good public feed can be used to validate successful refresh behavior.
- Basic RSS/Atom compatibility is sufficient for this phase; advanced feed-format edge handling remains out of scope.
- Persistence, deletion, and background polling remain post-Extended-MVP enhancements.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 95% of manual refresh attempts against known-good test feeds complete and show at least one item within 5 seconds in local development.
- **SC-002**: 100% of displayed refreshed items contain both a visible title field and an actionable link field.
- **SC-003**: When at least one feed fails, users see a clear failure message in the same refresh flow in 100% of observed test runs.
- **SC-004**: In mixed success/failure scenarios, successful feed items remain visible in at least 95% of observed test runs.
