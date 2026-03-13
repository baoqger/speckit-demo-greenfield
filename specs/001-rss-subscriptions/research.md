# Phase 0 Research: MVP RSS Subscriptions

## Decision 1: Architecture Split

- **Decision**: Use a separate ASP.NET Core Web API backend and Blazor WebAssembly frontend.
- **Rationale**: Matches stakeholder constraints, keeps responsibilities explicit, and supports
  incremental extension in later phases without rework.
- **Alternatives considered**:
  - Blazor Server only: rejected because the selected stack is explicitly WASM + API.
  - Monolithic backend-rendered UI: rejected because it conflicts with required technology direction.

## Decision 2: Subscription Storage Strategy (MVP)

- **Decision**: Keep subscriptions in memory only for the running process.
- **Rationale**: Delivers MVP fastest, aligns with proof-of-concept scope, and avoids out-of-scope
  persistence complexity.
- **Alternatives considered**:
  - SQLite/EF Core: rejected as post-MVP/Extended-MVP complexity.
  - File-based JSON storage: rejected because persistence is explicitly out of scope for MVP.

## Decision 3: URL Validation and Feed Retrieval

- **Decision**: Accept non-empty URLs without fetching or syntactic/semantic feed validation.
- **Rationale**: MVP objective is subscription list management, not network/feed correctness.
- **Alternatives considered**:
  - URL format validation only: rejected to preserve minimal scope and avoid false failures.
  - Live feed check on add: rejected because it introduces network operations and error handling.

## Decision 4: API Contract Shape

- **Decision**: Provide minimal endpoints for add-subscription and list-subscriptions.
- **Rationale**: Covers all MVP user stories and acceptance criteria while preserving clean
  backend/frontend separation.
- **Alternatives considered**:
  - Single endpoint with mixed behavior: rejected due to poorer clarity and testability.
  - GraphQL endpoint: rejected as unnecessary complexity for MVP.

## Decision 5: Testing Approach

- **Decision**: Use xUnit with unit tests for service logic and integration tests for API behavior.
- **Rationale**: Satisfies constitution quality gates and keeps testing stack simple in .NET.
- **Alternatives considered**:
  - Manual testing only: rejected due to constitution requirement for automated tests.
  - UI end-to-end tests in MVP: deferred; not required to satisfy current feature goals.

## Decision 6: Security Baseline in MVP

- **Decision**: Configure explicit CORS allow-list and sanitized API error responses from the start.
- **Rationale**: Constitution mandates security-first behavior, and these controls are low-cost.
- **Alternatives considered**:
  - Open CORS during MVP: rejected because it violates constitution rules.
  - Detailed exception responses to client: rejected due to information-disclosure risk.
