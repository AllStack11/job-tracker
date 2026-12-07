# TDD-007 — frontend pwa

Status: Design baseline / implementation details subject to architect review. Release: v0.1–1.0. ADRs: 004, 010–014, 022, 025, 039, 067 ([register](../adr/README.md)).

## Summary
Responsive accessible client with reliable state.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
React/Vite/TS feature folders, TanStack Router URL filters, Query server state keyed workspace, Table/Virtual, dnd-kit, RHF/Zod, shadcn/Tailwind/Lucide, Recharts. Generated client sends version and antiforgery. Desktop sidebar, fixed dashboard, board/table, side panel/full detail; mobile bottom navigation. System theme, reduced motion, WCAG2.2 AA.

## Runtime flow and implementation strategy
Optimistic mutation snapshot/rollback/refetch; 412 explicit conflict; SignalR invalidates only. Lazy routes, bounded bundles, skeletons/errors, keyboard access. PWA shell installability before offline writes. No auth tokens in JS for cookie app; no indiscriminate API caching.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Keyboard and mobile flows, accessible drag alternative, failed optimistic rollback, workspace switch clears query state, generated client compile, Playwright critical flows and axe.

## Open decisions and exclusions
Offline protocol RFC-011; bundle/performance thresholds benchmarked. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
