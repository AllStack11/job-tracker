# RFC-009 — google oauth release

Status: **Proposed — not accepted**. Related: TDD-009. Decision gate: Before public Gmail integration.

## Summary and problem
What scopes and verification are required?

## Proposed design
Inventory minimal scopes and current Google requirements; separate login from integration clients/consent; private test mode only within provider limits; gate public Gmail independently; document deletion/revocation and data handling.

## Alternatives and tradeoffs
Broad scopes increase risk; scraping mail unsupported; push adds infrastructure.

## Validation and acceptance criteria
Verify current provider policy, consent flow, token refresh/revocation, checkpoint expiry and public approval evidence.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
