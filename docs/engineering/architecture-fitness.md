# Architectural fitness functions

## Purpose and status
Translate accepted architectural constraints into repeatable verification. This is the target enforcement catalog, not evidence that checks already exist. See [ADR register](../adr/README.md), [system design](../architecture/system-design.md), [technical designs](../design/README.md) and [quality policy](quality.md) for normative requirements and thresholds.

## Enforcement catalog

| ID | Invariant / reference | Verification and failure condition | Introduce |
|---|---|---|---|
| AF-01 | Domain independence (ADR-023) | NetArchTest / project graph: domain references infrastructure, host or provider SDK | V0.0.1 |
| AF-02 | Module boundaries (ADR-023) | Dependency tests: cross-module internal types or DbContexts accessed outside approved contracts | V0.0.1, expand with modules |
| AF-03 | Acyclic dependencies | Project and assembly graph: cycle in module dependencies | V0.0.1 |
| AF-04 | API DTO boundaries (ADR-036–042) | Architecture/contract tests: persistence entities exposed as API contracts | V0.0.2 |
| AF-05 | Tenant isolation (ADR-015,030) | Real PostgreSQL restricted role: cross-workspace read/write, absent context, pool reuse or composite FK bypass succeeds | V0.0.2 |
| AF-06 | Optimistic concurrency (ADR-019) | Concurrent requests: stale If-Match overwrites state or missing precondition accepted | V0.0.2 |
| AF-07 | Atomic mutation and outbox (ADR-016) | Fault injection: state/history/outbox partial commit or duplicate consumer effect | V0.0.2 |
| AF-08 | Durable jobs (ADR-024,080) | Crash/retry tests: lost work, duplicate internal effect or critical queue starvation | V0.0.2 |
| AF-09 | API compatibility (ADR-038,039,042) | OpenAPI lint/diff, generated client drift and compile: unauthorized breaking change or stale client | V0.0.2 |
| AF-10 | Migration safety (ADR-034) | Clean and upgrade PostgreSQL tests: schema drift, failed migration or lost representative data | V0.0.2 |
| AF-11 | Secret and dependency hygiene | Gitleaks, dependency audit, image scans, SBOM: violation of accepted security policy | V0.0.1 onward |
| AF-12 | Effective tests (ADR-070,071) | Coverage and targeted mutation gates: applicable thresholds missed | V0.0.1 onward |
| AF-13 | Performance (ADR-083) | Smoke/bundle checks and controlled benchmarks: approved regression budget exceeded | V0.0.1 onward |
| AF-14 | Manual approval (ADR-007,057) | Integration/AI/automation tests: unauthorized application mutation or stale suggestion accepted | V0.3 onward |
| AF-15 | Safe document handling (ADR-029,096) | Quarantine/download tests: unscanned public upload available or unauthorized bytes returned | V0.2 |
| AF-16 | AI isolation and budget (ADR-043–050) | Mocked provider/adversarial tests: cross-tenant retrieval, unauthorized tool use or budget bypass | V0.4 onward |
| AF-17 | Accessible UI | axe and keyboard/E2E checks: applicable accessibility requirement fails | V0.0.1 onward |
| AF-18 | Recoverability (ADR-035,091) | Isolated restore: checksum mismatch, unavailable keys, deleted data re-exposed or recovery target missed | First deployment onward |

## Implementation pattern
- Architect identifies applicable IDs in each issue; Coder implements checks alongside the affected feature. Prefer executable rules over reviewer memory.
- Use real production-like assemblies and restricted database roles. A test discovering zero target types/tables must fail once those targets are expected; bootstrap exceptions must be explicit and tracked.
- Exercise negative controls: intentionally forbidden dependency or cross-tenant fixture must fail the relevant check. Do not ship the violating production code.
- Keep checks in the appropriate architecture, integration, security, contract or performance suite; do not force runtime invariants into static dependency tests.
- Publish test results and affected IDs in PR evidence. Fast deterministic checks run on PRs; expensive controlled load/restore/evaluation checks follow the quality policy schedule.
- Aggregate required checks into the stable quality-gate. Required skipped/cancelled checks fail; not-yet-applicable checks have explicit applicability conditions.

## Change and exception control
Changing a rule requires the same approval as changing its source decision. Never delete or weaken a check merely to pass CI. Record owner-approved exceptions with scope, rationale, compensating controls, expiry and follow-up issue. No critical security test quarantine. Review this catalog when an ADR or module boundary changes.

## Initial rollout
V0.0.1 establishes graph/dependency checks, scan/coverage plumbing and non-vacuous test discovery. V0.0.2 adds real tenant, transaction, migration and contract checks. Later releases extend the catalog as capabilities appear. Exact commands and tool versions are recorded only after verification.
