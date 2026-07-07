---

description: "Task list for implementing Extended-MVP feed refresh and item display"
---

# Tasks: Extended-MVP Feed Refresh

**Input**: Design documents from `/specs/002-extended-mvp/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: Automated tests are included because the constitution and plan require unit coverage for service logic and integration coverage for API endpoints.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Web app**: `backend/`, `frontend/`
- Backend tests live in `backend/tests/`
- Frontend implementation lives in `frontend/RSSFeedReader.UI/`

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Add required package and baseline model/service files needed by all stories.

- [ ] T001 Add feed parsing package references in backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
- [ ] T002 [P] Add feed item and refresh response models in backend/RSSFeedReader.Api/Models/FeedItem.cs, backend/RSSFeedReader.Api/Models/RefreshFailure.cs, backend/RSSFeedReader.Api/Models/RefreshResult.cs, backend/RSSFeedReader.Api/Models/RefreshFeedsResponse.cs, and backend/RSSFeedReader.Api/Models/ListFeedItemsResponse.cs
- [ ] T003 [P] Add frontend feed item and refresh summary view models in frontend/RSSFeedReader.UI/Models/FeedItemViewModel.cs and frontend/RSSFeedReader.UI/Models/RefreshResultViewModel.cs

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish backend contracts and registrations that all user stories depend on.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

- [ ] T004 Create feed refresh service contract in backend/RSSFeedReader.Api/Services/IFeedRefreshService.cs
- [ ] T005 Implement in-memory feed refresh service scaffold with result state storage in backend/RSSFeedReader.Api/Services/InMemoryFeedRefreshService.cs
- [ ] T006 [P] Register feed refresh service and named HttpClient configuration in backend/RSSFeedReader.Api/Program.cs
- [ ] T007 [P] Extend frontend API client contract surface for refresh and item listing in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs

**Checkpoint**: Foundation ready; user story implementation can now proceed.

---

## Phase 3: User Story 1 - Refresh Feeds Manually (Priority: P1) 🎯 MVP

**Goal**: Let users trigger manual refresh to fetch latest items from current subscriptions.

**Independent Test**: Add at least one valid feed URL, trigger refresh once, and verify API reports successful refresh with fetched items.

### Tests for User Story 1

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [ ] T008 [P] [US1] Add unit tests for refresh execution and partial success counting in backend/tests/unit/InMemoryFeedRefreshServiceRefreshTests.cs
- [ ] T009 [P] [US1] Add integration tests for POST /api/feeds/refresh success and empty-subscription behavior in backend/tests/integration/FeedsRefreshEndpointTests.cs

### Implementation for User Story 1

- [ ] T010 [US1] Implement manual refresh workflow using current subscriptions in backend/RSSFeedReader.Api/Services/InMemoryFeedRefreshService.cs
- [ ] T011 [US1] Add RSS/Atom parsing and feed-item mapping logic in backend/RSSFeedReader.Api/Services/InMemoryFeedRefreshService.cs
- [ ] T012 [US1] Implement POST /api/feeds/refresh endpoint in backend/RSSFeedReader.Api/Controllers/FeedsController.cs
- [ ] T013 [US1] Add refresh API client call in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs
- [ ] T014 [US1] Add manual refresh action and status summary binding in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: User Story 1 should be fully functional and independently testable.

---

## Phase 4: User Story 2 - View Refreshed Items (Priority: P2)

**Goal**: Display refreshed feed items with visible title and link fields.

**Independent Test**: After a successful refresh, verify UI renders items containing title text and openable links.

### Tests for User Story 2

- [ ] T015 [P] [US2] Add unit tests for feed item list retrieval and item normalization in backend/tests/unit/InMemoryFeedRefreshServiceListItemsTests.cs
- [ ] T016 [P] [US2] Add integration tests for GET /api/feed-items payload shape in backend/tests/integration/FeedItemsGetEndpointTests.cs

### Implementation for User Story 2

- [ ] T017 [US2] Implement feed item list retrieval behavior in backend/RSSFeedReader.Api/Services/InMemoryFeedRefreshService.cs
- [ ] T018 [US2] Implement GET /api/feed-items endpoint in backend/RSSFeedReader.Api/Controllers/FeedsController.cs
- [ ] T019 [P] [US2] Add feed item listing API client call in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs
- [ ] T020 [US2] Implement feed item rendering (title + link) in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
- [ ] T021 [US2] Load and refresh feed item list after manual refresh in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: User Stories 1 and 2 should both work independently and together.

---

## Phase 5: User Story 3 - Handle Refresh Failures Clearly (Priority: P3)

**Goal**: Show clear, non-technical failure messaging while preserving successful results.

**Independent Test**: Include one invalid/unreachable feed and one valid feed, refresh, and verify success items stay visible with failure message shown.

### Tests for User Story 3

- [ ] T022 [P] [US3] Add unit tests for refresh failure message shaping and partial-success preservation in backend/tests/unit/InMemoryFeedRefreshServiceFailureTests.cs
- [ ] T023 [P] [US3] Add integration tests for mixed success/failure refresh response in backend/tests/integration/FeedsRefreshFailureEndpointTests.cs

### Implementation for User Story 3

- [ ] T024 [US3] Implement user-safe refresh failure recording in backend/RSSFeedReader.Api/Services/InMemoryFeedRefreshService.cs
- [ ] T025 [US3] Surface refresh failure summaries in POST /api/feeds/refresh response model handling in backend/RSSFeedReader.Api/Controllers/FeedsController.cs
- [ ] T026 [US3] Implement frontend failure summary display in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
- [ ] T027 [US3] Preserve successful item rendering alongside failures in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: All user stories should now be independently functional.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Final alignment, validation, and documentation updates across stories.

- [ ] T028 [P] Align backend and frontend launch/configuration defaults for Extended-MVP verification in backend/RSSFeedReader.Api/Properties/launchSettings.json, frontend/RSSFeedReader.UI/Properties/launchSettings.json, and frontend/RSSFeedReader.UI/wwwroot/appsettings.json
- [ ] T029 [P] Add implementation alignment notes to Extended-MVP contract and quickstart in specs/002-extended-mvp/contracts/feeds-api.yaml and specs/002-extended-mvp/quickstart.md
- [ ] T030 Run Extended-MVP quickstart validation workflow and record results in specs/002-extended-mvp/quickstart.md

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; can start immediately.
- **Foundational (Phase 2)**: Depends on Setup completion and blocks all user stories.
- **User Story 1 (Phase 3)**: Depends on Foundational completion.
- **User Story 2 (Phase 4)**: Depends on Foundational completion and consumes refresh outputs from US1.
- **User Story 3 (Phase 5)**: Depends on Foundational completion and integrates with US1/US2 refresh + item flows.
- **Polish (Phase 6)**: Depends on completion of all user stories.

### User Story Dependencies

- **User Story 1 (P1)**: First deliverable and core Extended-MVP behavior.
- **User Story 2 (P2)**: Relies on refresh-generated items from US1 but remains independently testable once item APIs/UI are implemented.
- **User Story 3 (P3)**: Relies on refresh and item flows from US1/US2 to validate mixed success/failure behavior.

### Within Each User Story

- Tests MUST be written and fail before implementation.
- Backend service behavior precedes endpoint wiring.
- Backend endpoint work precedes frontend integration.
- UI behavior follows API client implementation.

### Parallel Opportunities

- T002 and T003 can run in parallel after T001.
- T006 and T007 can run in parallel during foundational setup.
- T008 and T009 can run in parallel for US1.
- T015 and T016 can run in parallel for US2.
- T019 can run in parallel with T017 once service contracts are stable.
- T022 and T023 can run in parallel for US3.
- T028 and T029 can run in parallel in polish phase.

---

## Parallel Example: User Story 1

```bash
# Run User Story 1 test authoring in parallel:
Task: "Add unit tests for refresh execution and partial success counting in backend/tests/unit/InMemoryFeedRefreshServiceRefreshTests.cs"
Task: "Add integration tests for POST /api/feeds/refresh success and empty-subscription behavior in backend/tests/integration/FeedsRefreshEndpointTests.cs"

# Run User Story 1 implementation support in parallel where dependencies allow:
Task: "Add refresh API client call in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs"
Task: "Implement manual refresh workflow using current subscriptions in backend/RSSFeedReader.Api/Services/InMemoryFeedRefreshService.cs"
```

---

## Parallel Example: User Story 2

```bash
# Run User Story 2 test authoring in parallel:
Task: "Add unit tests for feed item list retrieval and item normalization in backend/tests/unit/InMemoryFeedRefreshServiceListItemsTests.cs"
Task: "Add integration tests for GET /api/feed-items payload shape in backend/tests/integration/FeedItemsGetEndpointTests.cs"

# Run User Story 2 implementation support in parallel where dependencies allow:
Task: "Add feed item listing API client call in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs"
Task: "Implement feed item list retrieval behavior in backend/RSSFeedReader.Api/Services/InMemoryFeedRefreshService.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: User Story 1.
4. Validate refresh endpoint behavior before moving on.

### Incremental Delivery

1. Establish feed refresh infrastructure and API contracts.
2. Deliver User Story 1 manual refresh behavior.
3. Deliver User Story 2 item rendering behavior.
4. Deliver User Story 3 failure messaging and partial-success UX.
5. Run quickstart validation and finalize documentation.

### Parallel Team Strategy

1. One developer can implement backend refresh service while another updates frontend API models/clients after foundational setup.
2. User story test tasks marked [P] can be split among backend contributors.
3. Polish tasks split between configuration verification and documentation/quickstart verification.

---

## Notes

- [P] tasks touch different files and have no dependency on unfinished parallel work.
- [US1], [US2], and [US3] labels map tasks to user stories for traceability.
- Task wording and file paths are executable against the current repository structure.
- Extended-MVP remains manual-refresh-only and session-scoped by design.
