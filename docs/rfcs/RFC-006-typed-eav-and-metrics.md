# RFC-006 — typed eav and metrics

Status: **Proposed — not accepted**. Related: TDD-006. Decision gate: Before custom fields and analytics.

## Summary and problem
How to enforce typed values and define trustworthy funnel metrics?

## Proposed design
Composite definition/type FK, typed column checks and option ownership; multi-select child rows. Define response as qualifying human/employer response, exclude automatic receipt unless approved; cohort by applied date, distinct applications, explicit reopened handling.

## Alternatives and tradeoffs
JSON-only easier but weaker constraints; stage counts alone distort response metrics.

## Validation and acceptance criteria
DDL prototype rejects mismatched types/options; golden analytics fixtures; query plans and index cost.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
