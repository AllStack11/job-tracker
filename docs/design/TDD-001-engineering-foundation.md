# TDD-001 — engineering foundation

Status: Design baseline / implementation details subject to architect review. Release: v0.0.1. ADRs: 021–027, 068–075, 097–108 ([register](../adr/README.md)).

## Summary
Establish reproducible build and verification before product code.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
apps/api and worker reference module libraries; apps/web uses pnpm workspace; tests separate unit/integration/architecture/E2E. Pin .NET SDK and Node/pnpm versions after compatibility/license checks. Central NuGet versions, nullable and analyzers; lock frontend dependencies. Compose runs PostgreSQL with pgvector capability, isolated dev credentials and health checks. Native local processes may connect to mapped loopback DB; production never publishes DB. Use .env.example placeholders. No empty module projects until needed.

## Runtime flow and implementation strategy
Bootstrap scripts restore, build, migrate test DB and start web/API; document commands for Windows/Linux. CI stable aggregate quality-gate fails if mandatory jobs fail, cancel or unexpectedly skip. Run format/build/unit/real PG integration/architecture, then applicable contracts, mutation, E2E and scans. Pin actions SHA. No production secrets or self-hosted runner.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Clean clone works; real PG test executes; deliberate failing test fails aggregate gate; architecture test catches forbidden dependency; no secrets in artifacts.

## Open decisions and exclusions
SDK/package compatibility, CI runner budgets and actual branch protection settings require verification. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
