# RFC-011 — offline cursor retention

Status: **Proposed — not accepted**. Related: TDD-012. Decision gate: Before offline sync.

## Summary and problem
How to ensure no missed changes and safe long-offline replay?

## Proposed design
Evaluate transactionally serialized per-workspace change counter or commit-ordered feed; do not assume sequence allocation equals commit order. Tombstones and idempotency retention tied to supported offline horizon; expired cursor requires full resync; mutation base version explicit.

## Alternatives and tradeoffs
Timestamp cursor can miss ties/late commits; outbox retention too short; indefinite tombstones costly.

## Validation and acceptance criteria
Concurrent commit order, interrupted sync, expired cursor, deletion and replay tests; approve retention/horizon.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
