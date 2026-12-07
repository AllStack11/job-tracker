# RFC-008 — timezones and dst

Status: **Proposed — not accepted**. Related: TDD-008, TDD-009, TDD-011. Decision gate: Before reminders/calendar schedules.

## Summary and problem
How should recurring local schedules behave across DST?

## Proposed design
Store instants UTC plus IANA timezone and local recurrence intent. Propose shift nonexistent local time forward and choose earlier ambiguous occurrence; persist occurrence ID and show next run; owner approve semantics.

## Alternatives and tradeoffs
Fixed UTC recurrence drifts local time; skipping nonexistent times may surprise users.

## Validation and acceptance criteria
Spring/fall transition fixtures, timezone change, duplicate execution and calendar mapping.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
