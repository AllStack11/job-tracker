# RFC-013 — deletion restore suppression

Status: **Proposed — not accepted**. Related: TDD-013. Decision gate: Before real user data.

## Summary and problem
How to prevent deleted accounts reappearing after backup restore?

## Proposed design
Maintain minimal protected deletion ledger outside restored DB with retention covering backup horizon; disable access, fence jobs, revoke sessions/integrations, delete data and verify; restore isolated, apply ledger before network exposure. Define legal retention and recovery key custody.

## Alternatives and tradeoffs
DB-only ledger rolls back with backup; indefinite personal identifiers conflict with minimization.

## Validation and acceptance criteria
Restore pre-deletion backup, apply suppression, verify no login/data/jobs; test deletion race and ledger recovery.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
