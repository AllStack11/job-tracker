# Architecture review — Architect → Coder / Owner

Post as a PR review or comment. Review the exact head SHA, not merely the PR description. Read the approved issue, diff, tests and relevant canonical references. A same-identity agent review is not independent human approval.

## Identity
- PR / issue / planning ID:
- Reviewed head SHA:
- Base SHA:
- CI run / evidence:
- Review round:

## Verdict
Changes requested / Blocked / Ready for owner review. Explain briefly. Ready requires applicable gates and acceptance criteria satisfied, no unresolved P0/P1, and P2 fixed or explicitly deferred by owner.

## Findings
| ID | Severity | File:line / behavior | Impact | Required fix / verification |
|---|---|---|---|---|
| F-01 | P0/P1/P2/P3 | | | |

P0 critical and P1 high block. P2 fix or explicitly defer; P3 optional. If no findings, state that explicitly; do not invent findings.

## Review evidence
| Area | Result / evidence |
|---|---|
| Scope and acceptance criteria | |
| Architecture and contracts | |
| Security and tenant isolation | |
| Data integrity, migrations, concurrency | |
| Tests, coverage, mutation and CI | |
| Performance, accessibility, comments and docs | |

## Unverified items and deferrals
List missing evidence, unavailable checks and owner-approved deferrals with links. Never treat missing mandatory evidence as passing.

## Next action
Coder addresses findings on the same PR, records fixes and new SHA; CI reruns and Architect re-reviews changed commits. Owner alone merges. Review verdict applies only to the reviewed SHA.
