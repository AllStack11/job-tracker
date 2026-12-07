# RFC-012 — ai ambiguous billing

Status: **Proposed — not accepted**. Related: TDD-010. Decision gate: Before AI provider calls.

## Summary and problem
How to handle timeout/crash after provider may have billed?

## Proposed design
Persist attempt and reservation before call; provider request ID/idempotency if supported; ambiguous outcome marked unknown, avoid blind retry, reconcile usage where available, user-visible retry with budget reservation; conservative accounting.

## Alternatives and tradeoffs
Automatic retries can double charge; no retry reduces availability but protects spend.

## Validation and acceptance criteria
Simulated timeout after acceptance, crash before usage persist, concurrent reservations and reconciliation tests.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
