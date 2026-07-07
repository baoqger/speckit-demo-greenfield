---

description: "Task list for implementing MVP RSS subscription management"
---

# Tasks: MVP RSS Subscriptions

**Input**: Design documents from `/specs/001-rss-subscriptions/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: Automated tests are included because the constitution and plan require unit coverage for service logic and integration coverage for API endpoints.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2)
- Include exact file paths in descriptions

## Path Conventions

- **Web app**: `backend/`, `frontend/`
- Backend tests live in `backend/tests/`
- Frontend implementation lives in `frontend/RSSFeedReader.UI/`

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the solution skeleton and baseline project files required by all stories.

- [x] T001 Create backend ASP.NET Core Web API project in backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
- [x] T002 Create frontend Blazor WebAssembly project in frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
- [x] T003 [P] Create backend xUnit test projects in backend/tests/unit/RSSFeedReader.Api.UnitTests.csproj and backend/tests/integration/RSSFeedReader.Api.IntegrationTests.csproj
- [x] T004 [P] Create solution file and add all projects in RSSFeedReader.sln
- [x] T004a Restore NuGet dependencies for all projects in RSSFeedReader.sln (manually completed after initial restore failure)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish core infrastructure that MUST be complete before user story implementation.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete.

- [x] T005 Remove Blazor template demo pages and conflicting routes in frontend/RSSFeedReader.UI/Pages/Home.razor, frontend/RSSFeedReader.UI/Pages/Counter.razor, and frontend/RSSFeedReader.UI/Pages/Weather.razor
- [x] T006 Update navigation shell for MVP routes only in frontend/RSSFeedReader.UI/Layout/NavMenu.razor and frontend/RSSFeedReader.UI/Layout/MainLayout.razor
- [x] T007 [P] Configure backend CORS, problem response handling, and API registration in backend/RSSFeedReader.Api/Program.cs
- [x] T008 [P] Configure frontend API base URL and HttpClient registration in frontend/RSSFeedReader.UI/Program.cs and frontend/RSSFeedReader.UI/wwwroot/appsettings.json
- [x] T009 Create shared backend subscription domain and request/response models in backend/RSSFeedReader.Api/Models/Subscription.cs, backend/RSSFeedReader.Api/Models/AddSubscriptionRequest.cs, backend/RSSFeedReader.Api/Models/AddSubscriptionResponse.cs, and backend/RSSFeedReader.Api/Models/ListSubscriptionsResponse.cs
- [x] T010 Create backend service contract and in-memory store scaffolding in backend/RSSFeedReader.Api/Services/ISubscriptionService.cs and backend/RSSFeedReader.Api/Services/InMemorySubscriptionService.cs

**Checkpoint**: Foundation ready; user story work can now proceed.

---

## Phase 3: User Story 1 - Add a Subscription (Priority: P1) 🎯 MVP

**Goal**: Let the user enter a feed URL and add it as a subscription in the current session.

**Independent Test**: Start the app, submit a non-empty URL, and confirm the API accepts it and the UI shows it as a newly added subscription.

### Tests for User Story 1

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [x] T011 [P] [US1] Add integration tests for POST /api/subscriptions success and blank-input rejection in backend/tests/integration/SubscriptionsPostEndpointTests.cs
- [x] T012 [P] [US1] Add unit tests for subscription creation and whitespace trimming in backend/tests/unit/InMemorySubscriptionServiceAddTests.cs

### Implementation for User Story 1

- [x] T013 [US1] Implement add-subscription behavior in backend/RSSFeedReader.Api/Services/InMemorySubscriptionService.cs
- [x] T014 [US1] Implement POST /api/subscriptions endpoint in backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs
- [x] T015 [P] [US1] Create frontend subscription API client for add requests in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs
- [x] T016 [P] [US1] Create frontend subscription DTOs in frontend/RSSFeedReader.UI/Models/SubscriptionViewModel.cs and frontend/RSSFeedReader.UI/Models/AddSubscriptionFormModel.cs
- [x] T017 [US1] Implement the subscription add form and submit flow in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: User Story 1 should be fully functional and independently testable.

---

## Phase 4: User Story 2 - Review Current Subscriptions (Priority: P2)

**Goal**: Show the current session's subscriptions in insertion order, including an empty state when none exist.

**Independent Test**: Add multiple subscriptions in one session and verify that the list screen shows each one in order; when none exist, verify the empty-state message appears.

### Tests for User Story 2

- [x] T018 [P] [US2] Add integration test for GET /api/subscriptions returning insertion-ordered subscriptions in backend/tests/integration/SubscriptionsGetEndpointTests.cs
- [x] T019 [P] [US2] Add unit tests for ordered list retrieval in backend/tests/unit/InMemorySubscriptionServiceListTests.cs

### Implementation for User Story 2

- [x] T020 [US2] Implement list-subscriptions behavior in backend/RSSFeedReader.Api/Services/InMemorySubscriptionService.cs
- [x] T021 [US2] Implement GET /api/subscriptions endpoint in backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs
- [x] T022 [P] [US2] Extend frontend subscription API client with list retrieval in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs
- [x] T023 [US2] Implement subscription list rendering and empty state in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor
- [x] T024 [US2] Load subscriptions on page initialization and refresh UI after add in frontend/RSSFeedReader.UI/Pages/Subscriptions.razor

**Checkpoint**: User Stories 1 and 2 should both work independently and together.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Final validation and cross-story hardening required for MVP completion.

- [ ] T025 [P] Add launch settings and local port configuration in backend/RSSFeedReader.Api/Properties/launchSettings.json and frontend/RSSFeedReader.UI/Properties/launchSettings.json
- [ ] T026 [P] Add API contract alignment notes and implementation references in specs/001-rss-subscriptions/contracts/subscriptions-api.yaml and specs/001-rss-subscriptions/quickstart.md
- [ ] T027 Run the full quickstart validation workflow and update verification notes in specs/001-rss-subscriptions/quickstart.md

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; can start immediately.
- **Foundational (Phase 2)**: Depends on Setup completion and blocks all user stories.
- **User Story 1 (Phase 3)**: Depends on Foundational completion.
- **User Story 2 (Phase 4)**: Depends on Foundational completion and reuses User Story 1 backend/frontend subscription flow.
- **Polish (Phase 5)**: Depends on completion of both user stories.

### User Story Dependencies

- **User Story 1 (P1)**: First deliverable and MVP slice.
- **User Story 2 (P2)**: Relies on the same subscription storage and page introduced for US1, but remains independently testable once the list endpoint and UI rendering are present.

### Within Each User Story

- Tests MUST be written and fail before implementation.
- Backend service behavior precedes endpoint wiring.
- Backend API work precedes frontend integration.
- UI list/update behavior follows API client implementation.

### Parallel Opportunities

- T003 and T004 can run in parallel after T001 and T002 start.
- T007 and T008 can run in parallel during foundational setup.
- T011 and T012 can run in parallel for US1.
- T015 and T016 can run in parallel after backend API shape is stable.
- T018 and T019 can run in parallel for US2.
- T022 can run in parallel with backend list implementation once the contract is fixed.
- T025 and T026 can run in parallel in the polish phase.

---

## Parallel Example: User Story 1

```bash
# Run User Story 1 test authoring in parallel:
Task: "Add integration tests for POST /api/subscriptions success and blank-input rejection in backend/tests/integration/SubscriptionsPostEndpointTests.cs"
Task: "Add unit tests for subscription creation and whitespace trimming in backend/tests/unit/InMemorySubscriptionServiceAddTests.cs"

# Run User Story 1 frontend support tasks in parallel:
Task: "Create frontend subscription API client for add requests in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs"
Task: "Create frontend subscription DTOs in frontend/RSSFeedReader.UI/Models/SubscriptionViewModel.cs and frontend/RSSFeedReader.UI/Models/AddSubscriptionFormModel.cs"
```

---

## Parallel Example: User Story 2

```bash
# Run User Story 2 test authoring in parallel:
Task: "Add integration test for GET /api/subscriptions returning insertion-ordered subscriptions in backend/tests/integration/SubscriptionsGetEndpointTests.cs"
Task: "Add unit tests for ordered list retrieval in backend/tests/unit/InMemorySubscriptionServiceListTests.cs"

# Run User Story 2 API/UI support in parallel where dependencies allow:
Task: "Extend frontend subscription API client with list retrieval in frontend/RSSFeedReader.UI/Services/SubscriptionsApiClient.cs"
Task: "Implement list-subscriptions behavior in backend/RSSFeedReader.Api/Services/InMemorySubscriptionService.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: User Story 1.
4. Validate POST behavior and UI add flow before moving on.

### Incremental Delivery

1. Establish solution and foundational configuration.
2. Deliver User Story 1 as the first demonstrable MVP slice.
3. Add User Story 2 to complete subscription visibility behavior.
4. Run quickstart validation and finalize local configuration.

### Parallel Team Strategy

1. One developer can complete backend setup while another prepares frontend scaffolding in Phase 1.
2. After Phase 2, backend and frontend tasks within a story can split across developers using the [P] markers.
3. Polish tasks can be split between configuration verification and documentation verification.

---

## Notes

- [P] tasks touch different files and have no dependency on unfinished parallel work.
- [US1] and [US2] labels map each task to a user story for traceability.
- File paths are written to be directly executable even before the projects exist.
- MVP scope explicitly excludes feed fetching, refresh, persistence, deletion, and background jobs.