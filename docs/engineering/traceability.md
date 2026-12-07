# Requirements traceability

## Objective
Provide a navigable chain from product intent to accepted implementation and verification without a manually duplicated requirements matrix.

## Canonical chain
```mermaid
flowchart LR
    P[Product requirement] --> I[JT work package / issue]
    A[Accepted ADR / TDD] --> I
    I --> C[Acceptance criteria]
    C --> PR[Implementation PR]
    C --> T[Tests and evidence]
    PR --> R[Exact SHA review]
    T --> R
    R --> M[Owner merge]
    M --> B[Backlog / release]
```

| Artifact | Identifier / link convention |
|---|---|
| Product requirement | Link canonical specification heading; add stable requirement ID only where needed |
| Architecture | ADR-### and TDD-### with relevant section; RFC-### explicitly proposed until accepted |
| Work package | Existing JT-###, milestone and GitHub issue number |
| Acceptance criterion | AC-01, AC-02 scoped to issue; reference as issue #N / AC-01 |
| Verification | Test path/name, exact command or CI job/run, result and head SHA |
| Implementation | PR linked to issue, commit SHA and affected contracts |
| Review | PR comment/review with exact reviewed SHA and finding IDs |
| Completion | Merged PR link in backlog, owner acceptance and release tag when shipped |

## Workflow
Architect maps requirements and accepted decisions to issue scope, defines observable acceptance criteria and verification plan using the [spec template](../agents/templates/implementation-spec.md). Coder maps each criterion to actual tests or other evidence using the [handoff template](../agents/templates/implementation-handoff.md). Architect checks the mapping against the exact PR head using the [review template](../agents/templates/architecture-review.md). Owner accepts and merges; backlog completion is contingent on acceptance. Record release delivery separately from merge.

## Illustrative example (not an existing issue or test)
| Link | Example |
|---|---|
| Product | Application tracking / stage movement |
| Decision | ADR-019 optimistic concurrency |
| Work | Assigned JT item and GitHub issue |
| Criterion | AC-01: stale version must not overwrite a newer stage |
| Evidence | Integration test exercises two concurrent requests; stale request receives 412; state/history unchanged |
| Review | Exact head SHA, test result and PR review |
| Completion | Merged PR reference and release tag when shipped |

## Change control and completeness
- No orphan implementation: every scoped PR references an approved issue or explicit owner-authorized maintenance task.
- No orphan acceptance criterion: each has evidence, or explicit blocked/not-run status; mandatory missing evidence is not a pass.
- No silent requirement change: update issue and canonical source where applicable, obtain owner approval, and revise affected tests.
- Use descriptive behavior test names; reference criterion IDs in test metadata/comments only when useful, not every assertion.
- Avoid duplicating entire requirements or test output in docs. GitHub and CI are evidence sources; retain important release evidence according to operations policy.
- Architect checks links and acceptance coverage during review. Automated checks may be added when issue/PR conventions stabilize; no new tracking service required.
