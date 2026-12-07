# RFC-004 — durable enqueue reconciliation

Status: **Proposed — not accepted**. Related: TDD-004, TDD-011. Decision gate: Before Hangfire worker.

## Summary and problem
How to recover DB commit versus scheduler enqueue gaps?

## Proposed design
Persist pending operation/execution with stable ID; enqueue after commit; periodic reconciler finds eligible unclaimed work; atomic claim with lease/version; duplicate scheduler jobs no-op; fence expired workers before local writes.

## Alternatives and tradeoffs
Relying solely on Hangfire job IDs or in-memory callbacks cannot prove business state consistency.

## Validation and acceptance criteria
Inject crash before enqueue, after enqueue, after effect and before ack; recover without duplicate local effects; verify lease fencing.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
