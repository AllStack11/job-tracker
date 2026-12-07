# TDD-013 — operations security quality

Status: Design baseline / implementation details subject to architect review. Release: all releases. ADRs: 035, 068–096, 089 ([register](../adr/README.md)).

## Summary
Reproducible safe deployment and measurable reliability.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Home Ubuntu Compose Caddy/cloudflared/API/worker/PG/Alloy, optional scanner; private DB, Tailscale admin. SOPS+age protected mounted secrets, Data Protection key ring external protection. GHCR immutable digests, manual owner approval, staging separate, privileged migrator. Daily encrypted offsite S3 backup, key ring recovery, 30d retention, monthly restore.

## Runtime flow and implementation strategy
Deploy lock, verified backup, expand-contract migration, health/smoke, compatible image rollback no automatic DB restore. OTel native ILogger via Alloy/Grafana; no tenant IDs metric labels or raw secrets/content. Core readiness PG/key ring, optional providers noncritical. Risk coverage, targeted mutation, real PG integration, architecture, contract, Playwright, scans. Export/delete baseline before real data.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Restore drill RPO24h/RTO4h proposed; migration upgrade/rollback compatibility; secret scan; two-tenant tests; queue/latency/load baseline; privacy deletion and restore suppression.

## Open decisions and exclusions
Hardware/provider/key custody unselected; RFC-013 deletion/restore protocol; actual SLOs benchmarked. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
