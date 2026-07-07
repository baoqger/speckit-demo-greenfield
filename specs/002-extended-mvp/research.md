# Phase 0 Research: Extended-MVP Feed Refresh

## Decision 1: Feed parsing approach

- **Decision**: Use `System.ServiceModel.Syndication` to parse RSS/Atom feeds.
- **Rationale**: This is the constitution-approved parser for Extended-MVP and supports basic RSS/Atom extraction with minimal custom code.
- **Alternatives considered**:
  - Custom XML parsing with raw LINQ to XML: rejected due to higher complexity and brittle format handling.
  - Third-party feed libraries: rejected because they are unnecessary for this phase and require additional approval.

## Decision 2: Refresh execution model

- **Decision**: Implement manual, on-demand refresh only.
- **Rationale**: Matches feature scope and avoids background scheduling complexity.
- **Alternatives considered**:
  - Background polling service: rejected as post-Extended-MVP scope.
  - Auto-refresh on page load intervals: rejected because manual-only behavior is required.

## Decision 3: Storage model for fetched items

- **Decision**: Keep fetched feed items in in-memory collections for runtime session only.
- **Rationale**: Preserves MVP simplicity, aligns with current architecture, and avoids persistence concerns.
- **Alternatives considered**:
  - SQLite persistence in this phase: rejected as post-Extended-MVP enhancement.
  - File-based JSON cache: rejected due to out-of-scope durability requirements.

## Decision 4: Refresh API contract shape

- **Decision**: Add dedicated feed-refresh and feed-item retrieval endpoints while preserving existing subscription APIs.
- **Rationale**: Cleanly separates responsibilities and keeps endpoint intent explicit for testing and UI integration.
- **Alternatives considered**:
  - Overloading subscription endpoints with refresh behavior: rejected due to ambiguous semantics.
  - Single catch-all endpoint returning mixed payloads: rejected due to reduced clarity and maintainability.

## Decision 5: Error handling strategy

- **Decision**: Return simple user-safe failure summaries (e.g., "Failed to load feed") with partial-success support.
- **Rationale**: Meets Extended-MVP requirements without exposing internal exception details.
- **Alternatives considered**:
  - Detailed diagnostics in API/UI: rejected for security and scope reasons.
  - Fail-fast behavior on first feed error: rejected because partial success must be preserved.

## Decision 6: Outbound HTTP safeguards

- **Decision**: Use `IHttpClientFactory`-managed clients with conservative timeouts and bounded response read behavior.
- **Rationale**: Aligns with constitution security constraints for user-supplied feed URLs and avoids unbounded outbound requests.
- **Alternatives considered**:
  - `new HttpClient()` ad hoc calls: rejected by constitution technical constraints.
  - Unlimited fetch/read behavior: rejected due to SSRF and resource abuse risk.
