# RFC-010 — ssrf egress controls

Status: **Proposed — not accepted**. Related: TDD-009, TDD-010, TDD-011. Decision gate: Before custom endpoints/webhooks.

## Summary and problem
How to prevent user-configured URLs reaching private services?

## Proposed design
HTTPS allowlist where possible; resolve and reject private/link-local/loopback/metadata IPv4/IPv6; validate actual connected address and every redirect or disable redirects; bounded time/body; restricted egress network; no credential forwarding across origins.

## Alternatives and tradeoffs
String URL checks alone fail DNS rebinding and redirects; blanket custom endpoint ban reduces flexibility.

## Validation and acceptance criteria
DNS rebinding, IPv6 mapped addresses, redirect to metadata, oversized response, credential leakage tests.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
