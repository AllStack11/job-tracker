# TDD-004 — persistence events worker

Status: Design baseline / implementation details subject to architect review. Release: v0.0.2. ADRs: 016, 023–025, 031, 034, 081 ([register](../adr/README.md)).

## Summary
Reliable transactions and background execution.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Module-owned DbContexts and schemas; UUIDv7, bigint version, UTC instants, explicit composite FKs. Central migration runner separate role; clean/upgrade tests, expand-contract. Outbox event ID, workspace, type/schema, aggregate version, payload, occurred/available, lease, attempts, processed/error. State/history/outbox same transaction. Consumer dedupe unique consumer/event, effect and receipt atomic where local.

## Runtime flow and implementation strategy
Claim bounded batches with recoverable leases; backoff/quarantine, no global ordering promise. Hangfire isolated critical/default/integrations/AI/docs pools; durable business operation separate from scheduler. Reconcile pending/expired jobs; stable IDs; cancellation cooperative. PG durable notification plus LISTEN/NOTIFY wakeup/poll; SignalR authorized invalidation only. See RFC-001/004.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Crash before commit no state/event; after commit eventual dispatch; after delivery duplicate safe; expired lease recovered; worker context isolation; missed notification refetch; queue starvation test.

## Open decisions and exclusions
Restricted dispatcher and enqueue reconciliation are blocking RFCs. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
