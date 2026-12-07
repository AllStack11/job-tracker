# RFC-005 — pipeline order and effective dates

Status: **Proposed — not accepted**. Related: TDD-005. Decision gate: Before Kanban and lifecycle analytics.

## Summary and problem
How to represent board order and historical application dates?

## Proposed design
Evaluate sparse numeric ranks per stage with transactional rebalance and deterministic ID tie; version moves. Preserve effective versus recorded timestamps; require applied date for submitted categories unless explicit historical unknown policy approved.

## Alternatives and tradeoffs
Dense integer reorder increases writes; fractional ranks require precision/rebalance; deriving applied date from creation misstates imports.

## Validation and acceptance criteria
Concurrent moves, rank exhaustion, reopen/skip/import fixtures; approve exact applied-date rules.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
