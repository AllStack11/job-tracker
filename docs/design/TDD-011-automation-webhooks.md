# TDD-011 — automation webhooks

Status: Design baseline / implementation details subject to architect review. Release: v0.5. ADRs: 055–058, 007 ([register](../adr/README.md)).

## Summary
Durable declarative workflows.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Versioned rule JSON trigger/condition/delay/action, form builder, no arbitrary code. Persist execution and step state; Hangfire schedules continuation. Recheck condition and transition correlation after delay. Trusted authored task/reminder actions preauthorized; application mutations require suggestion approval; no auto-send.

## Runtime flow and implementation strategy
Stable action key execution/step; atomic local effect/receipt; bounded steps/depth/concurrency, retry/backoff/cancel/dead letter. Webhook HMAC-SHA256 timestamp and stable event ID, minimal payload, at-least-once delivery, SSRF checks, history.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Replay no duplicate task; reentry skips obsolete delay; cancellation fences future steps; immutable rule version; stale approval; signature and retry tests; loop limits.

## Open decisions and exclusions
Enqueue reconciliation RFC-004, DST RFC-008, SSRF RFC-010. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
