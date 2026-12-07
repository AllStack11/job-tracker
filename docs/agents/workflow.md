# Agent workflow

Platform agnostic: Claude Code and Codex may occupy either role. Use fresh review context where practical. GitHub is the durable handoff; conversations are disposable. No custom orchestrator.

## Lifecycle

```mermaid
flowchart TD
    O[Owner prioritizes] --> A[Architect specifies issue]
    A --> P{Owner approves}
    P -->|Revise| A
    P -->|Approved| C[Coder implements and tests]
    C --> Q[Applicable CI gates]
    Q -->|Failure| C
    Q -->|Pass| R[Architect reviews exact SHA]
    R -->|Changes requested| C
    R -->|Ready| M[Owner reviews and merges]
    M --> B[Confirm backlog completion]
```

| Stage | Owner | Durable artifact |
|---|---|---|
| Prioritize | Owner | Backlog ID and issue |
| Specify | Architect | [Implementation specification](templates/implementation-spec.md) in issue |
| Approve | Owner | Explicit issue approval |
| Implement | Coder | Feature branch and linked PR |
| Verify / handoff | Coder / CI | [Implementation handoff](templates/implementation-handoff.md) and CI evidence |
| Review | Architect | [Architecture review](templates/architecture-review.md) on PR, exact SHA |
| Remediate | Coder | Same PR, new SHA, updated evidence |
| Accept | Owner | Merge and backlog completion |

Use [startup prompts](templates/startup-prompts.md) to switch roles. The GitHub issue and PR templates link to these detailed formats; do not create separate copies of task specifications in docs.

## Entry and exit gates

Architect inspects dependencies, approved ADRs/TDDs and unresolved RFCs; owner approves task scope before Coder starts. Coder checks approval and branch state, follows coding standards, and reports exact verification. CI must pass applicable gates; during bootstrap explicitly report unavailable tooling and obtain owner resolution rather than invent results. Architect reviews exact head SHA, P0/P1 block, P2 fix or owner-approved deferral, P3 optional. New commits require renewed verification and review. Owner alone merges; backlog completion is contingent on acceptance, with merged PR evidence.

## Resume and parallel work

Read AGENTS.md, issue, latest PR comments, branch/commit and CI before resuming. Preserve other agents' changes. Sequential initially; worktrees later with separate Compose project/database, coordinate shared contracts/migrations/dependencies. Do not duplicate canonical designs or weaken policy. See [governance](../engineering/governance.md), [quality](../engineering/quality.md) and [coding standards](../engineering/coding-standards.md).
