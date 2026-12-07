# RFC-001 — restricted outbox dispatcher

Status: **Proposed — not accepted**. Related: TDD-002, TDD-004. Decision gate: Before worker foundation.

## Summary and problem
How can a dispatcher discover work across tenants without unrestricted tenant-table access?

## Proposed design
Dedicated dispatcher role limited to outbox claim/ack functions or a narrowly scoped queue table; return event ID/workspace/type only as needed; consumer uses normal tenant runtime context. SECURITY DEFINER functions if selected must fix search_path, revoke PUBLIC execute, validate inputs and use non-login owner.

## Alternatives and tradeoffs
General BYPASSRLS rejected; per-workspace polling simpler but inefficient and requires safe workspace enumeration.

## Validation and acceptance criteria
Prove role cannot SELECT applications/documents/credentials; concurrent claim, lease expiry, crash and cross-tenant payload tests; inspect grants and function ownership.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
