# TDD-010 — ai intelligence

Status: Design baseline / implementation details subject to architect review. Release: v0.4–0.5. ADRs: 043–050, 074 ([register](../adr/README.md)).

## Summary
Optional validated AI with cost and privacy controls.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Microsoft.Extensions.AI chat/embedding adapters; OpenRouter BYOK first, fast/balanced/reasoning/embedding profiles. Git prompt/schema versions, structured DTO validation, unknown null, no fabricated evidence. Async operation, reserve budget, provider call, validate, persist result/usage/reconcile. Cache workspace/source version/hash/model/prompt/scoring version.

## Runtime flow and implementation strategy
Resume heuristic required skills40 experience25 responsibilities20 preferred10 education5 illustrative; mandatory gaps separate, evidence links, not hiring probability. RAG authorized chunks/version/hash/model/dimension, FTS+vector retrieval with tenant filter, typed tools authorized reads or proposed writes. No arbitrary SQL/network, no raw prompt logs, no silent cross-provider transfer.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Mocked provider CI, separate budgeted live eval; schema/evidence/injection/retrieval tests; tenant isolation; reservation concurrency; cache invalidation; ambiguous outcome handling.

## Open decisions and exclusions
Provider billing RFC-012; SSRF RFC-010; weights/evaluation targets validate. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
