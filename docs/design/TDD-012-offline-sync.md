# TDD-012 — offline sync

Status: Design baseline / implementation details subject to architect review. Release: v1.0. ADRs: 067, 019, 031 ([register](../adr/README.md)).

## Summary
Restricted opt-in offline data and conflict recovery.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Dexie IndexedDB workspace/user partition; shell service worker, opt-in applications/tasks/interviews, notes configurable; no credentials/email/resume binaries by default. Client UUIDv7, mutation ID, base version and effective time. Dedicated change feed with durable sequence and tombstones, not outbox.

## Runtime flow and implementation strategy
Reconnect authorize, submit idempotent mutations, report explicit conflicts, pull changes after cursor, atomically apply local changes and cursor. Safe non-overlap merge only if proven. Expired cursor full authorized resync; logout clears local data. Disconnected device cannot be remotely erased.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Duplicate replay, stale conflict, deleted resource tombstone, expired cursor, interrupted local transaction, logout isolation, revoked workspace access.

## Open decisions and exclusions
RFC-011 must establish cursor ordering, retention, reset and idempotency horizon. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
