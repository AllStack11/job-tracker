# System architecture overview

**Status:** Approved design baseline; implementation reference, not an as-built inventory. Existing ADR register and approved specifications govern conflicts. Numerical limits are initial targets unless explicitly mandated. See [system design](system-design.md), [ADR register](../adr/README.md), [security](security.md), [intelligence and integrations](intelligence-integrations.md), [operations](../operations/infrastructure.md), [open issues](open-issues.md) and [diagram atlas](system-architecture-diagrams.md).

## 1. Executive summary

Job Tracker is a multi-tenant, self-hostable career CRM with optional AI, external integrations and user-authored automation. Its core tracks applications, companies, contacts, interviews, tasks, documents and analytics without requiring external AI. A React PWA communicates with a .NET 10 modular monolith through a versioned REST API. A separately deployed .NET worker executes durable background jobs. PostgreSQL is the authoritative store, including relational state, history, outbox, job metadata, initial document binaries and eventually vector search. Tenant isolation is enforced through membership authorization, EF filters, composite foreign keys and PostgreSQL row-level security (RLS). Initial production runs on a home server using Docker Compose, Caddy and Cloudflare Tunnel; administrative access is private through Tailscale. A separate cloud demo uses synthetic data.

| Architectural concern | Design |
|---|---|
| Product boundary | Public AGPL core; independent commercial services deferred |
| User experience | React/Vite/TypeScript PWA; table, Kanban, detail, dashboard; WXT extension later |
| Application | ASP.NET Core Minimal APIs, vertical slices, pragmatic DDD, lightweight CQRS |
| Persistence | PostgreSQL, EF Core, module schemas, UUIDv7, optimistic versions |
| Reliability | Atomic state/history/outbox, at-least-once delivery, idempotent consumers |
| Background work | Hangfire PostgreSQL storage, isolated queues, independent worker |
| Security | Identity/OpenIddict, cookies or scoped bearer, RBAC/RLS, encrypted credentials |
| Intelligence | Optional OpenRouter BYOK, Microsoft.Extensions.AI, structured validation, pgvector |
| Operations | Compose, Caddy, Cloudflare Tunnel, Tailscale, OTel/Grafana, encrypted offsite backups |
| Engineering | GitHub Actions, xUnit/Testcontainers, Vitest/Playwright, mutation tests, owner merge |

### Core design principles

- Keep the core usable when AI, Gmail, calendar or telemetry fails.
- Prefer one coherent deployment and database over distributed infrastructure until measured demand justifies extraction.
- Every tenant operation has explicit workspace context. No implicit cross-tenant access.
- Preserve historical business facts independently of mutable current state.
- Treat external messages, model outputs and documents as untrusted. Human approval is required for proposed application mutations.
- Prefer durable state over in-memory scheduling; real-time notifications are hints, not truth.
- Build vertical slices and introduce dependencies only when required by a release.

## 2. System context and trust boundaries

The user interacts through browser/PWA and later a Chromium extension. The browser uses same-origin HTTPS; extension uses OAuth authorization code + PKCE and scoped bearer tokens. Google login is distinct from Gmail/calendar authorization. External services include Google APIs, OpenRouter, SMTP, S3-compatible backup storage, Grafana Cloud and optional webhook recipients. These are separate trust domains; send only authorized minimum data. The cloud demo must not share production databases, credentials or user documents. See atlas D01–D04.

## 3. Containers and deployment

| Container/process | Responsibility | Failure boundary |
|---|---|---|
| Caddy gateway | Static SPA, route API/hubs, security headers | Public entry point |
| API | Authentication, authorization, synchronous use cases, query DTOs, SignalR | Core requests |
| Worker | Outbox, Hangfire jobs, integrations, AI, scanning, reminders | Background backlog; core remains available |
| PostgreSQL | Authoritative data, job storage, search | Core dependency |
| ClamAV adapter/service | Scan quarantined documents | Upload availability only |
| cloudflared | Outbound tunnel to Cloudflare | External connectivity |
| Alloy | Collect/export telemetry | Noncritical, bounded buffers |
| Migrator | Controlled schema changes | Privileged release-only process |

API and worker share domain/module libraries but are independently built and deployed. No worker HTTP API is required. PostgreSQL durable notifications plus LISTEN/NOTIFY wake-up and polling catch-up are the planned worker-to-API bridge. SignalR only invalidates client queries. Redis, separate vector DB, Kubernetes and broker are deferred. Caddy serves the compiled Vite assets; no production Node server.

## 4. Module decomposition

| Module | Owns | Principal interactions |
|---|---|---|
| Identity | Users, workspaces, memberships, sessions | Provides identity and authorization context to all modules |
| Applications | Applications, stages, transitions, notes, tags, custom fields, views | References company; publishes lifecycle events |
| Relationships | Companies, contacts, links | Application association via contracts |
| Interviews | Rounds, participants, questions, feedback | References application; emits scheduled/completed |
| Documents | Documents, versions, binary content, associations | References application; emits version/attachment events |
| Productivity | Tasks, reminders, calendar events, notifications | References domain resources; consumes lifecycle events |
| Analytics | Queries, later projections/facts | Reads approved projections/contracts; consumes events |
| Integrations | Connections, checkpoints, external events, suggestions, webhooks | External adapters; proposes changes |
| Intelligence | Provider profiles, AI requests/results, usage, chunks/embeddings | Authorized read contracts; proposes changes |
| Automation | Rules, versions, executions, steps | Consumes events; invokes authorized action contracts |

These are logical boundaries, not ten network services. Module internals are private. Synchronous interactions use explicit typed contracts; async interactions use versioned integration events. Avoid cyclic project references and direct writes to another module's tables. Shared BuildingBlocks contains only stable cross-cutting primitives. Analytics cross-schema read strategy and transaction coordination require architect-approved contracts. See D05–D07.

### Vertical slice anatomy

Endpoint binds request and resolves authorized workspace; validator checks input; command handler orchestrates use case; aggregate enforces invariants; EF context persists state/history/outbox in a coordinated transaction. Query handlers use projections and AsNoTracking where appropriate. Return DTOs, not EF entities. Direct DI handlers; no generic repository or mediator requirement. Domain has no dependency on ASP.NET, EF, provider SDKs or infrastructure. Architecture tests enforce boundaries. A company creation plus application creation may span module contexts; explicit shared transaction coordination is a prerequisite, not an assumed EF feature.

## 5. Frontend architecture

React feature folders align with user workflows. TanStack Router owns routes and URL search/filter state; TanStack Query owns server state and invalidation; TanStack Table/Virtual handle large tables; dnd-kit handles Kanban; RHF/Zod handle forms; shadcn/ui/Tailwind/Lucide provide accessible components; Recharts renders analytics. Generated OpenAPI client centralizes headers and contracts. Local state handles transient UI; no global store unless justified. Use lazy routes, stable query keys including workspace, cancellation, skeletons and explicit error states. Optimistic changes rollback on failure; a 412 conflict triggers refetch and user reconciliation. Board and table are projections of the same applications, not separate stores. PWA installability precedes offline writes. See D08–D09.

## 6. API architecture

REST paths are scoped under /api/workspaces/{workspaceId}; /me and workspace discovery are global. Mandatory X-API-Version: 1. JSON camelCase, UUID strings, UTC ISO8601. OpenAPI/Scalar and generated TypeScript client; contract lint/diff/drift checks. Version-specific DTOs share domain logic. Create returns 201 Location and ETag; Merge Patch distinguishes omitted from null and replaces arrays; mutable fields allowlisted. Explicit transition/archive/restore endpoints enforce domain semantics. If-Match missing 428, stale 412. Idempotency key scoped by workspace/actor/operation; request hash mismatch 409. Bulk atomic, initial proposed cap 100. Offset pagination default25/max100, deterministic ID tie-breaker, possible drift under concurrent writes. Complex search uses declarative typed filters, no arbitrary SQL. RFC9457 Problem Details with safe code/traceId/errors; inaccessible tenant resource 404. Async operations return 202 + Location, durable state and optional progress. See D10–D13.

## 7. Domain and data architecture

Application is the primary aggregate: workspace, company, title, stage, description, compensation/location, source, applied date, priority, archive state and bigint version. Company/contact/interview/task/document are independent aggregates. Only title/company required for quick capture. Custom stages map to standardized categories Saved, Applied, Screening, Interviewing, Offer, Accepted, Rejected, Withdrawn, Closed. Flexible skip/backward/reopen; terminal reopen confirmed, return to Saved correction reason, same-stage no-op. Archive orthogonal; ghosting derived. Applied date semantics preserve historical imports and pre-application closure. Salary min <= max; stage and company tenant-owned. Used stage category immutable. History records prior/new stage and category, actor/source/reason, effective vs recorded time.

PostgreSQL module schemas: identity, applications, relationships, interviews, documents, productivity, integrations, intelligence, automation, analytics, platform, hangfire. UUIDv7 IDs; workspace_id on tenant rows; unique (workspace_id,id) and composite FK for tenant relationships. timestamptz for instants, date for calendar-only values, numeric(19,4) and ISO4217 for compensation. Explicit version concurrency. Index tenant/stage/position, activity, applied date, company, task due/status, interview date, suggestion state, outbox availability. Board position representation remains open. Module-owned migrations run centrally with separate privileged role, clean and upgrade CI, expand-contract releases.

Typed EAV stores custom field definitions and values with discriminator/typed constraints, stable option IDs, multi-select child rows, explicit type migration and archive semantics. Saved views store versioned declarative filters/sort/group/columns/mode; shared allowlisted compiler for search and rules. FTS/trigram then pgvector; embeddings record source version/hash/model/dimension. Analytics initially direct queries, later incremental projections with rebuild strategy; define cohorts and response-rate semantics before implementation. Documents use metadata and separate bytea contents, immutable versions, provider abstraction and SHA256; future S3 migration requires upload/verify/switch/retain/remove, not a fictional distributed transaction. See D14–D18.

## 8. Event-driven reliability and worker

A mutation transaction commits current state, business history and outbox together. Outbox dispatcher claims bounded batches with recoverable leases, retries with backoff and quarantines persistent failures. Delivery at least once; consumers dedupe by stable event ID and consumer identity, and use aggregate versions where ordering matters. Audit, activity, domain events, outbox and operational logs have distinct purposes. A crash after commit cannot lose the event; a crash after delivery before acknowledgement can duplicate it. Do not promise exactly-once external effects.

Hangfire is execution infrastructure, not business state. Persist operation/execution state separately; reconcile enqueue gaps and expired leases. Queues critical/default/integrations/AI/documents have separate pools and resource budgets; initial concurrency 1/2/1/1/1 is provisional. Use cancellation, timeouts, retry jitter, circuit breakers, provider Retry-After, idempotency and dead-letter handling. Worker must establish authorized workspace context per job. Restricted cross-workspace dispatcher design is a blocking spike: no general BYPASSRLS runtime role. See D19–D22.

## 9. External integrations and automation

WXT extension captures explicitly: JSON-LD JobPosting, DOM adapters, visible text, optional AI, manual fallback; user reviews before save. No crawling or bypass. Gmail polling uses checkpoint, bounded initial sync, relevance filter, classification, dedupe, match and proposed changes. Public OAuth verification may gate availability. Suggestions carry source/evidence, target version, proposed typed diff and review history; approval revalidates and commits mutation/audit/outbox atomically; stale proposals require renewed confirmation. Calendar initially ICS then one-way app-to-dedicated-Google-calendar; app authoritative. Outbound webhooks HMAC timestamp, stable ID, retries, minimal payload and SSRF controls.

Automation rules are versioned declarative trigger/condition/delay/action definitions, not arbitrary scripts. Persist execution and step state; delayed continuation rechecks current state and transition correlation. Trusted user-authored task/reminder actions preauthorized; application mutations require review; no automatic email sending. Limit depth, steps, concurrency, retries and loops. Cancel/reconcile durable jobs. See D23–D27.

## 10. AI and retrieval

Optional Microsoft.Extensions.AI adapters, OpenRouter BYOK first, managed AI later. Profiles fast/balanced/reasoning/embedding; explicit provider/model choice, no silent cross-provider transfer. Git-versioned prompts/schema, structured outputs validated against typed DTOs and domain constraints. Unknown data remains null. Async request reserves budget, calls provider, validates result, records usage and reconciles reservation. Ambiguous external call outcome may incur duplicate charges; reconciliation policy unresolved. Cache by workspace/source hash/version/model/prompt/scoring version. Raw prompts not logged. Provider keys encrypted; custom endpoints require SSRF defense.

Résumé compatibility is evidence-based heuristic, not hiring probability; illustrative weights 40 required skills,25 experience,20 responsibilities,10 preferred,5 education. Mandatory qualifications separately. RAG indexes only permitted sources, chunk/version/hash metadata and embeddings; hybrid FTS/vector retrieval constrained by tenant and authorization; cite source records. Exact analytics use SQL. Assistant tools typed authorized reads or proposed writes, never arbitrary SQL/network. Evaluate extraction, classification, evidence, retrieval, groundedness, injection resistance, latency and cost using versioned synthetic/licensed/anonymized data; live evaluations separate and budgeted. See D28–D30.

## 11. Security and privacy

Defense in depth: HTTPS, same-origin secure HttpOnly host-only cookies, antiforgery, revocable PG sessions; extension OAuth code+PKCE, scoped short-lived bearer and rotated refresh. Identity membership/permission checks precede tenant transaction. EF filters and FORCE RLS with transaction-local parameterized set_config; fail closed if context absent. Runtime non-owner/non-BYPASSRLS, separate migrator. Composite tenant FK protects writes. RLS does not replace authorization or injection prevention. Test pooled connection isolation and two-tenant denial. MFA before public registration, optional users and mandatory admins per policy.

Data Protection protects recoverable credentials with persistent externally protected key ring and purpose isolation; SOPS+age protects infrastructure secrets; passwords/PAT hashed. No agent prod secrets. CSP/HSTS/no-store, safe DTOs, parameterization, SSRF protections, quotas, signed webhooks. Document upload max10MB, quarantine, structural checks, scanner clean before public availability, bounded isolated extraction, private attachment download. Final format allowlist unresolved. No public uploads without working scanner. Offline opt-in restricted data, no tokens/keys/email/résumé binaries by default; logout clears local stores, disconnected device cannot be remotely wiped.

Export ZIP manifest and data/documents, no secrets. Deletion disables access, revokes sessions/integrations, cancels jobs, removes tenant data/embeddings/credentials/cache and handles backup expiry/restore suppression. Audit security-sensitive actions without raw secrets/content. Legal/retention specifics require review. See D31–D35.

## 12. Infrastructure, observability and release

Home Ubuntu LTS, Compose private networks/volumes, Caddy, Cloudflare Tunnel outbound, Tailscale admin, no public DB/scanner ports. Nonroot/pinned images/resource limits, external uptime monitor, encrypted daily offsite S3-compatible backup with checksum/manifest, key ring recovery, 30d retention and monthly isolated restore. Proposed RPO24h/RTO4h; home availability not SLA. Hardware and backup provider TBD. Separate cloud demo synthetic data, separate credentials. Migrate cloud via verified restore and same images when justified.

GitHub Actions build/test/security/contract/coverage/mutation/E2E gates; immutable GHCR images, SBOM/provenance/signatures; owner manual deploy approval, no general runner on home. Release lock, verified backup, privileged migrator, health/smoke, compatible image rollback; no automatic DB restore. Expand-contract. OTel traces/metrics/native ILogger via Alloy to Grafana, bounded labels no tenant IDs, redaction at source. Durable audit separate. Health live minimal public, readiness PG/key ring, details private. Proposed p95 ordinary300ms/search500/dashboard750, outbox99%60s, reminders99%2min; validate on representative hardware. Monitor queue age, DB pool/locks/WAL, disk, errors, provider failures. Progressive caching, Redis only measured need. See D36–D40.

## 13. Implementation and verification map

| Release | Architecture introduced | Required evidence |
|---|---|---|
| v0.0.1 | Repo, solution, Compose, CI | Reproducible bootstrap, tests and owner review |
| v0.0.2 | Identity, RLS, API, outbox, worker | Real PG two-tenant isolation, atomicity, concurrency |
| v0.1 | Application vertical slices | CRUD, history, filters, import/export, backup |
| v0.2 | CRM, docs, analytics, PWA | Scan isolation, reminders, analytics correctness |
| v0.3 | Extension, OAuth, inbox | PKCE, dedupe, checkpoint recovery, approval |
| v0.4 | AI provider and evaluations | Budget, schema/evidence, injection and privacy tests |
| v0.5 | Automation, RAG, webhooks | Replay, delay/reentry, retrieval isolation, signatures |
| v1.0 | Offline sync, hardening, demo | Conflict/deletion, accessibility, load, restore, security |

Risk-based coverage and targeted mutation gates; real PostgreSQL Testcontainers rather than SQLite substitute. Architecture tests, contract drift, Playwright, accessibility and security scans; live AI evaluations separate. See [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md).

## 14. Decisions still requiring implementation design

Restricted dispatcher and enqueue reconciliation; cross-module transaction coordination; board ordering; applied-date and response-rate definitions; EAV constraints; file allowlist/scanner sizing; OAuth verification; DST; ambiguous AI charges; SSRF DNS rebinding; offline cursor/tombstone/idempotency retention; exact package versions/licenses; hardware/backup/key custody; public registration hardening. The diagrams are logical designs, not physical DDL, exact class signatures or deployed topology. Resolve these through architect-approved spikes before affected slices. Update this overview and atlas when ADRs change.
