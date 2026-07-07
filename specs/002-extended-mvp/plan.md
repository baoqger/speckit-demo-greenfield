# Implementation Plan: Extended-MVP Feed Refresh

**Branch**: `002-extended-mvp` | **Date**: 2026-07-07 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/002-extended-mvp/spec.md`

## Summary

Extend the completed subscription MVP by adding user-initiated refresh that fetches RSS/Atom items
for current subscriptions and displays item title + link in the UI, while keeping session-scoped
storage, manual refresh only, and basic failure messaging for partial or full refresh failures.

## Technical Context

**Language/Version**: C# on .NET 9  
**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly, `System.ServiceModel.Syndication`, `System.Xml.ReaderWriter`  
**Storage**: In-memory collections only (subscriptions + fetched items kept for process lifetime)  
**Testing**: xUnit (unit + integration)  
**Target Platform**: Local development on Windows, macOS, Linux (backend + WASM frontend)
**Project Type**: Web application (separate backend and frontend projects)  
**Performance Goals**: 95% of refresh runs against known-good feeds complete within 5 seconds locally  
**Constraints**: Manual refresh only, no background polling, simple user-facing errors, no persistence, partial success preserved  
**Scale/Scope**: Single user, local machine, low-volume feeds in one runtime session

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Pre-Phase 0 Gate Review

- **I. Security-First Design**: PASS
  - External feed URLs remain untrusted input.
  - Plan includes restrictive outbound HTTP behavior (timeouts, response limits, SSRF-aware address restrictions).
  - API error payloads stay sanitized.
- **II. Maintainable Architecture**: PASS
  - Backend handles refresh/fetch/parsing; frontend handles interaction and rendering.
- **III. Code Quality & Testing**: PASS
  - Unit tests for refresh service logic and integration tests for refresh/list item endpoints are required.
- **IV. Incremental Complexity (YAGNI)**: PASS
  - No persistence, polling, removal, or advanced parsing planned in this phase.
- **V. Cross-Platform Compatibility**: PASS
  - .NET + Blazor stack and planned APIs remain cross-platform.

### Post-Phase 1 Re-Check

- **I. Security-First Design**: PASS
  - Contract and data model include bounded manual refresh and explicit failure reporting without leaking internals.
- **II. Maintainable Architecture**: PASS
  - Service and controller boundaries preserved in design artifacts.
- **III. Code Quality & Testing**: PASS
  - Quickstart requires unit/integration validation before manual run-through.
- **IV. Incremental Complexity (YAGNI)**: PASS
  - Design excludes background processing and persistence by intent.
- **V. Cross-Platform Compatibility**: PASS
  - No OS-specific dependencies introduced by planned design.

## Project Structure

### Documentation (this feature)

```text
specs/002-extended-mvp/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── feeds-api.yaml
└── tasks.md
```

### Source Code (repository root)

```text
backend/
├── RSSFeedReader.Api/
│   ├── Program.cs
│   ├── Controllers/
│   ├── Models/
│   └── Services/
└── tests/
    ├── unit/
    └── integration/

frontend/
└── RSSFeedReader.UI/
    ├── Program.cs
    ├── Pages/
    ├── Models/
    └── Services/
```

**Structure Decision**: Keep the existing web application split. Extended-MVP adds feed-refresh
and feed-item display behavior into existing backend service/controller and frontend page/client
paths to preserve architecture continuity with MVP.

## Complexity Tracking

No constitution violations or complexity exceptions are required for this plan.
