# RFC-007 — document scan policy

Status: **Proposed — not accepted**. Related: TDD-008. Decision gate: Before uploads.

## Summary and problem
Which formats and scanner modes are safe and practical?

## Proposed design
Propose PDF/DOCX initially, TXT pending explicit decision; reject encrypted/macro/executable content; public uploads fail closed; private scanner opt-out explicit; isolate extraction, decompression/time/memory bounds; benchmark ClamAV.

## Alternatives and tradeoffs
Cloud scanning introduces sensitive data transfer; signature-only validation insufficient for public uploads.

## Validation and acceptance criteria
Malformed/oversize/zip bomb/malware fixtures; scanner outage; memory peak and quarantine cleanup tests.

## Rollout and consequences
Run a bounded architect spike with reproducible evidence before dependent implementation. Record selected design, rejected alternatives, security/operational consequences and migration impact in an ADR if architectural policy changes. Update affected TDDs, diagrams and backlog. No production rollout or implementation approval implied.

## Decision record
Owner decision: pending. Architect review: pending. Evidence: pending.
