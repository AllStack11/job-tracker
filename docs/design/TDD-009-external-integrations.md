# TDD-009 — external integrations

Status: Design baseline / implementation details subject to architect review. Release: v0.3. ADRs: 051–054, 007, 064 ([register](../adr/README.md)).

## Summary
Explicit capture and human-reviewed synchronization.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
WXT Chromium MV3 React TS, OAuth code+PKCE, minimal permissions. Capture JSON-LD then DOM then visible text/optional AI/manual; review before save. Gmail polling checkpoint, initial bounded window, relevance/classification/extraction/matching, stable external event dedupe. Calendar one-way dedicated calendar, app authoritative.

## Runtime flow and implementation strategy
Persist event/suggestion before advancing checkpoint; expired cursor bounded resync. Suggestion evidence/typed diff/expected target version; approval revalidates and atomically mutates/audits/outbox; stale renewed review. Encrypt OAuth credentials; disconnect revoke where supported and stop jobs. No auto-send or auto-merge.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Duplicate event no duplicate suggestion; crash before checkpoint safe; expired cursor recovery; stale approval denied; PKCE/redirect tests; revoked token stops sync; calendar retry mapping.

## Open decisions and exclusions
Google verification and scopes RFC-009; DST RFC-008; SSRF RFC-010. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
