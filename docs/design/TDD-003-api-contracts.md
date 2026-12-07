# TDD-003 — api contracts

Status: Design baseline / implementation details subject to architect review. Release: v0.0.2. ADRs: 036–042, 019 ([register](../adr/README.md)).

## Summary
Stable versioned REST and generated client.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Workspace path /api/workspaces/{workspaceId}; global /me and discovery. Required X-API-Version: 1. DTO camelCase, UUID strings, UTC ISO8601. POST returns 201 Location ETag; merge patch omitted unchanged, null clears allowed, arrays replace; explicit transitions. If-Match missing 428/stale 412. RFC9457 safe errors with code/traceId/errors. Search typed filters and offset default25 max100 with deterministic ID tie. Bulk atomic proposed cap100.

## Runtime flow and implementation strategy
Idempotency key scoped workspace/actor/operation; canonical request hash, response record committed with mutation; same key different payload 409. Concurrent duplicate requests must serialize via unique constraint/transaction protocol. Async 202 Location operation resource. OpenAPI generation, Scalar, Orval client, Spectral/oasdiff checks; breaking changes new major. Never expose EF entities.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Contract tests for headers, null semantics, status codes, concurrency, simultaneous idempotency, bulk rollback, pagination and generated client drift.

## Open decisions and exclusions
Canonical hash and idempotency race protocol RFC-003; package compatibility unverified. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
