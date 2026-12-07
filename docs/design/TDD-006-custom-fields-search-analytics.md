# TDD-006 — custom fields search analytics

Status: Design baseline / implementation details subject to architect review. Release: v0.1–0.5. ADRs: 006, 018, 032–033, 041 ([register](../adr/README.md)).

## Summary
Flexible queries without arbitrary SQL.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Definitions typed and workspace-owned; values unique application/definition; discriminator and typed constraints; stable option IDs, multi-select child rows, currency representation. Rename stable, archive preserves, type migration explicit. Saved view versioned JSON filters/sort/group/columns/mode. Allowlisted field/operator compiler, parameterized LINQ, nesting/count/page/time limits.

## Runtime flow and implementation strategy
Keyword then FTS/trigram, later pgvector. Index workspace/stage/position/activity/applied/company and typed value partial indexes. Analytics direct SQL initially, later event-driven projections with rebuild/checkpoint; cohorts based on submitted applications, category history and effective time. Never use LLM for exact counts.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Invalid field/operator rejected; injection payload harmless; cross-tenant option denied; type constraints; stable pagination; analytics fixture with reopened and archived applications; projection replay parity.

## Open decisions and exclusions
EAV physical constraints and metric definitions RFC-006. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
