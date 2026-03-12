<!-- SYNC IMPACT REPORT
==================
Version change: (none — initial constitution) → 1.0.0
Modified principles: N/A (initial adoption)
Added sections:
  - Core Principles (I. Security-First Design, II. Maintainable Architecture,
    III. Code Quality & Testing, IV. Incremental Complexity, V. Cross-Platform Compatibility)
  - Technical Constraints
  - Development Workflow
  - Governance
Removed sections: N/A
Templates:
  ✅ .specify/templates/plan-template.md — Constitution Check gate already present; no changes required
  ✅ .specify/templates/spec-template.md — Requirements format aligns with principles; no changes required
  ✅ .specify/templates/tasks-template.md — Phase/story structure and test guidance align; no changes required
Deferred TODOs: None — all placeholders resolved
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security-First Design

Every feature MUST be evaluated for security implications before implementation begins.

- The backend API MUST enforce CORS, permitting only the explicitly configured frontend origin;
  wildcard (`*`) origins are forbidden in non-development environments.
- External URLs provided by users (feed subscription addresses) MUST be treated as untrusted input
  at all times.
- When feed fetching is introduced (Extended-MVP), all outbound HTTP requests MUST use a
  restrictively configured `HttpClient`: enforced timeouts, maximum response-size limits, and no
  automatic redirect-following to private or internal network addresses (SSRF prevention).
- Secrets, API keys, and credentials MUST NOT be committed to source control; use .NET User Secrets
  for local development and environment variables for all other environments.
- Error responses returned by the API MUST NOT expose internal stack traces, file-system paths, or
  implementation details to callers.

**Rationale**: The application accepts user-supplied URLs and will issue outbound HTTP requests in
Extended-MVP. SSRF, information disclosure, and misconfigured CORS are the primary attack surfaces
for this ASP.NET Core + Blazor WASM architecture and MUST be mitigated before each phase ships.

### II. Maintainable Architecture

A clear separation of responsibilities MUST be maintained between the backend API and the Blazor
WebAssembly frontend at all times.

- The backend MUST NOT contain UI or presentation logic.
- The frontend MUST NOT contain business or data-access logic.
- All public API contracts (endpoints, request/response models) and service interfaces MUST be
  documented with XML doc comments.
- Code MUST follow standard C# naming conventions: PascalCase for types and public members,
  camelCase for local variables and parameters.
- Cross-layer dependencies MUST NOT be introduced without explicit justification documented in the
  relevant `plan.md`.
- Shared models (if a shared project or namespace is introduced) MUST be kept minimal and MUST NOT
  include infrastructure or framework-specific types.

**Rationale**: The architecture is deliberately designed to grow from MVP through Extended-MVP to
Post-MVP. Clean layer boundaries and documented contracts allow each phase to be extended without
requiring rewrites of previously delivered work.

### III. Code Quality & Testing

All non-trivial logic MUST be covered by automated tests before that work is considered complete.

- Unit tests are REQUIRED for all service-layer business logic.
- Integration tests are REQUIRED for all API endpoints before a delivery phase is marked complete.
- Test projects MUST reside under a `tests/` directory that mirrors the source structure.
- All C# projects MUST enable nullable reference types (`<Nullable>enable</Nullable>`) and MUST
  treat compiler warnings as errors (`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`).
- Warning suppressions are permitted only when each suppression is accompanied by an inline comment
  explaining why no alternative exists.
- Code reviews MUST verify test coverage, naming clarity, and adherence to this constitution before
  a pull request is merged.

**Rationale**: Tests are the primary mechanism for verifying correctness across delivery phases.
Compiler-enforced nullability eliminates entire classes of runtime NullReferenceException bugs and
enforces explicit intent throughout the codebase.

### IV. Incremental Complexity (YAGNI)

Only functionality scoped to the current delivery phase (MVP, Extended-MVP, or Post-MVP) MUST be
implemented. Premature work on future phases is not permitted.

- The MVP MUST NOT include feed fetching, persistence, background processing, or error handling
  beyond what is strictly required for in-memory subscription management.
- Each phase extension MUST be introduced via a discrete feature branch with its own `spec.md` and
  `plan.md` before implementation starts.
- An abstraction (interface, repository pattern, factory) is only permitted when two or more
  concrete implementations exist or are formally planned within the current phase.
- Any deviation from the minimum-complexity rule MUST be logged in the `Complexity Tracking` table
  of `plan.md` with a justification and a description of the simpler alternative that was rejected.

**Rationale**: This project is a proof-of-concept with a clear, phased roadmap. Premature
abstractions and out-of-scope features increase maintenance burden without delivering user value in
the current phase.

### V. Cross-Platform Compatibility

The application MUST build and run without modification on Windows, macOS, and Linux.

- Windows-specific APIs, hard-coded backslash path separators, and registry calls MUST NOT be used.
- Any file-system operations MUST use `Path.Combine` and `Path.DirectorySeparatorChar`.
- CI/CD pipelines, when introduced, MUST execute tests on at least two of the three target
  platforms.
- Local development setup MUST be achievable without OS-specific tooling.

**Rationale**: Project goals explicitly require cross-platform support. ASP.NET Core and Blazor
WebAssembly are inherently cross-platform; this principle ensures no code accidentally narrows that
compatibility.

## Technical Constraints

- **Runtime**: .NET 8 (LTS) or later. Targeting .NET Framework or .NET Standard is forbidden.
- **Backend style**: Choose either Minimal API or Controller-based API for a project and stay
  consistent; mixing both patterns in the same project is not permitted.
- **Frontend**: Blazor WebAssembly. Template demo pages (`Counter.razor`, `Weather.razor`,
  `Home.razor`) MUST be removed and navigation updated before any MVP UI implementation begins.
- **Storage (MVP)**: In-memory only (`List<T>` or equivalent). No database, no file I/O, no
  external services.
- **Storage (Extended-MVP+)**: EF Core with SQLite is the approved persistence path. Alternative
  ORMs require explicit written justification.
- **Feed parsing**: `System.ServiceModel.Syndication` is the approved RSS/Atom parsing library.
  Third-party parsing libraries require explicit approval.
- **HTTP client (Extended-MVP+)**: MUST use `IHttpClientFactory`. Direct instantiation of
  `new HttpClient()` is forbidden outside of isolated test helpers.
- **Nullable reference types**: MUST be enabled (`<Nullable>enable</Nullable>`) in every C# project.

## Development Workflow

- All work MUST begin on a feature branch created from `main`; direct commits to `main` are not
  permitted.
- Each delivery phase MUST have a corresponding `spec.md` and `plan.md` approved before
  implementation starts.
- A Constitution Check gate (referencing this document) MUST appear in every `plan.md` and MUST be
  verified before Phase 0 research begins and re-verified after Phase 1 design is complete.
- Definition of Done for a phase: all tasks in `tasks.md` checked off, all tests passing, no
  unresolved compiler warnings, and the pull request reviewed and merged.
- Breaking changes to the API contract MUST increment the API version and be documented in the
  relevant `spec.md`.

## Governance

This constitution supersedes all informal practices and undocumented conventions. Amendments MUST
follow semantic versioning:

- **MAJOR**: Backward-incompatible governance change, principle removal, or redefinition that
  invalidates existing plans or tasks.
- **MINOR**: New principle, new mandatory section, or materially expanded guidance.
- **PATCH**: Clarifications, wording improvements, or typo fixes with no semantic change.

All pull requests MUST include a Constitution Check confirming no principles are violated. If a
violation is unavoidable, it MUST be logged in the `Complexity Tracking` table of the relevant
`plan.md` with full justification and a description of the simpler alternative that was considered.

The constitution MUST be reviewed at the start of each delivery phase and amended as needed before
work begins.

**Version**: 1.0.0 | **Ratified**: 2026-03-12 | **Last Amended**: 2026-03-12
