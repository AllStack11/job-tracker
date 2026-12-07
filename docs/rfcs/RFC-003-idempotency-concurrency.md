# RFC-003 — idempotency concurrency

Status: **Proposed — not accepted**. Related: TDD-003. Decision gate: Before first mutation.

## Summary and problem
How do simultaneous retries avoid duplicate writes?

## Proposed design
Unique workspace/actor/operation/key; canonical validated request fingerprint; acquire key inside same transaction, serialize contenders, replay committed response or 409 mismatch. Bound key/body size and retention; no secrets in response record.

## Alternatives and tradeoffs
Advisory lock alone lacks durable replay; cache alone loses atomicity.

## Validation and acceptance criteria
Concurrent identical requests create once; different body conflict; rollback permits retry; expired key policy documented.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
