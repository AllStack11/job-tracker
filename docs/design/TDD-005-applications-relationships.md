# TDD-005 — applications relationships

Status: Design baseline / implementation details subject to architect review. Release: v0.1. ADRs: 006–009, 015–020 ([register](../adr/README.md)).

## Summary
Core tracker vertical slices.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Application owns title, company, stage, description, URL, source, compensation/location, applied date, priority, archive and version. Company/contact separate aggregates; only title/company required capture. Stage maps standardized category; used category immutable. History prior/new stage/category, actor/source/reason/effective/recorded. Flexible transitions, confirmed terminal reopen, correction reason to Saved, same-stage no-op. Archive orthogonal, ghosting derived.

## Runtime flow and implementation strategy
Create company reference or resolve/create company in coordinated transaction; create application/history/outbox/idempotency. Patch allowlist, explicit transition with version, archive/restore. Table and board query same data. Tags/notes independently editable; restrict referenced company deletion. Typed EAV and saved views per TDD-006.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Create/edit/transition/archive with tenant isolation; salary bounds; history atomicity; stale version; duplicate request; import/export roundtrip; board/table consistency.

## Open decisions and exclusions
Board ordering and applied-date semantics RFC-005; cross-module transaction RFC-002. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
