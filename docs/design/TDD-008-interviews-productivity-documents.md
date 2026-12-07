# TDD-008 — interviews productivity documents

Status: Design baseline / implementation details subject to architect review. Release: v0.2. ADRs: 029, 096, 025 ([register](../adr/README.md)).

## Summary
Career CRM and secure immutable documents.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Interviews independent rounds with timezone, participants, outcome, prep and feedback; tasks linked or standalone, origin and due dates; durable reminders/notifications. Documents metadata/version/content separate; immutable versions, SHA256, provider per version, initial bytea, max10MB. Attachment references version.

## Runtime flow and implementation strategy
Upload validates size/signature/structure, quarantine, scan via IMalwareScanner, clean available, malicious reject/remove, unavailable stays quarantined. Isolated bounded extraction; private authorized attachment download. Public fail closed. Future S3 upload/verify/switch/retain/remove. Reminders use durable schedule and idempotent delivery; ICS first.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Referenced version cannot mutate/delete; cross-tenant download denied; scanner failure quarantines; malicious fixture rejected; retry no duplicate reminder; timezone tests.

## Open decisions and exclusions
File allowlist and scan policy RFC-007; DST RFC-008. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
