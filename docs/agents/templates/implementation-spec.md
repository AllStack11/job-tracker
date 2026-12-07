# Implementation specification — Architect → Coder

Use as the body of the implementation issue. Replace placeholders; mark irrelevant sections N/A with rationale. Reference canonical sections/ADR IDs, not copied architecture. A proposed RFC is not approval.

## Identity and approval
- Planning ID: JT-___
- Milestone:
- Issue / parent:
- Dependencies (issue/PR links and status):
- Baseline commit:
- Owner approval: Pending (owner records approval on issue)

## Objective
Problem, expected outcome and why this work is needed now.

## Scope and exclusions
- In scope:
- Out of scope:
- Affected modules/files (anticipated, not an exhaustive implementation prescription):

## Canonical references
- ADRs / accepted RFCs:
- TDD and exact sections:
- Product / security / quality requirements:

## Task-specific design
Describe only new or task-specific contracts, invariants, API/data changes, transaction boundaries, error behavior, concurrency, migration and compatibility requirements. Identify authorization, tenant isolation, sensitive data and performance constraints. Link existing rules instead of restating them.

## Acceptance criteria
- [ ] AC-01: Given ___, when ___, then ___.
- [ ] AC-02: ___

## Verification plan
| Criterion | Test level / scenario | Expected result |
|---|---|---|
| AC-01 | | |

Include relevant negative/security, concurrency, migration, accessibility and performance cases. Reference quality policy for thresholds. Identify required checks unavailable during bootstrap.

## Sequence, risks and blockers
- Implementation order:
- Open decisions / owner escalation:
- Risks and mitigation:
- Ready for coding only when dependencies and required decisions are resolved and owner approval is recorded.
