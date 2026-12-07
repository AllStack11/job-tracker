# RFC-002 — cross module transactions

Status: **Proposed — not accepted**. Related: TDD-002, TDD-004, TDD-005. Decision gate: Before application creation.

## Summary and problem
How do multiple DbContexts share tenant context and atomic state/history/outbox?

## Proposed design
Use one explicitly owned Npgsql connection and transaction per command; enlist participating contexts via supported EF transaction APIs; set workspace once transaction-local; prohibit independent commits; dispose/rollback on failure.

## Alternatives and tradeoffs
Single shared DbContext reduces complexity but weakens module ownership; distributed transactions unnecessary.

## Validation and acceptance criteria
Prototype two contexts with real PG, failure after company insert rolls back application/company/outbox; verify connection pooling and retries.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
