# Threat model — STRIDE

## Scope and status
Target architecture risk assessment, not a penetration test or claim of implemented controls. Read [security design](security.md), [architecture overview](system-architecture-overview.md), [diagram atlas](system-architecture-diagrams.md) and [RFC register](../rfcs/README.md). Applies to personal home deployment, self-hosting and eventual public SaaS; synthetic demo has separate data and credentials.

## Assets and adversaries
Assets: credentials/session keys, workspace application history, résumés and correspondence, OAuth/AI tokens, AI budgets, database/backups, audit evidence and release integrity. Adversaries: unauthenticated internet attacker, malicious or compromised tenant, compromised browser/extension/provider, malicious document or retrieved text, supply-chain attacker, compromised host/admin. Privileged host compromise is not fully mitigated by application RLS.

## Trust boundaries
```mermaid
flowchart LR
    U[Browser / extension] --> E[Cloudflare tunnel / Caddy]
    E --> A[API / identity]
    A --> D[(PostgreSQL / RLS)]
    W[Worker] --> D
    W --> X[External OAuth / AI / webhooks]
    W --> S[Document scanner]
    D --> B[Encrypted offsite backups]
    A --> T[Telemetry collector]
    W --> T
    T --> G[Hosted telemetry]
    H[Owner via Tailscale] --> A
```
Browser to API is untrusted; workspace membership and RLS enforce logical tenant boundary. API/worker to external providers crosses data-processing boundary. Document parsing is an untrusted execution surface. Host administration, CI/release, backup and telemetry each have distinct privileges and secrets. See atlas for detailed flows.

## Risk register
STRIDE: S spoofing, T tampering, R repudiation, I information disclosure, D denial of service, E elevation of privilege. Priority is qualitative pre-control planning (H high, M medium); residual risk remains unassessed until verification. All controls below are planned.

| ID / STRIDE | Scenario / priority | Control and canonical reference | Verification / gate |
|---|---|---|---|
| TM-01 I/E | Tenant changes route/ID or worker context to read/write another workspace — H | Membership, EF filters, FORCE RLS, composite FKs; ADR-030 | Restricted-role negative tests, pooled connections, background jobs; V0.0.2 |
| TM-02 S/E | Session theft, fixation, CSRF or credential stuffing — H | Secure cookies, antiforgery, revocation, rate limits, MFA per security design | Session rotation/revocation, CSRF and auth abuse tests; before relevant exposure |
| TM-03 S/I | OAuth interception or refresh-token theft — H | PKCE, exact redirects, scope separation, rotation, encrypted credentials; ADR-059–065 | Replay, wrong redirect, revoked token and secret-redaction tests; V0.3 |
| TM-04 T/E | SQL/filter injection, mass assignment or XSS — H | Parameterized queries, allowlisted DTO/filter operators, output escaping/CSP | Malicious inputs and authorization regression tests; first affected endpoint/UI |
| TM-05 T/R | Stale updates, duplicate jobs or forged approval alter records — H | Version/ETag, atomic outbox, idempotency, manual approval; ADR-007,019; RFC-003/004 | Race, replay, crash and stale suggestion tests; platform then feature |
| TM-06 I/E | Dispatcher has unrestricted cross-tenant data access — H | Restricted dispatcher design; RFC-001 unresolved | Verify least privilege and denied access to tenant tables; before dispatcher |
| TM-07 T/E/D | Malicious or oversized document exploits parser or consumes resources — H | Quarantine, pluggable scanner, isolated extraction, limits; ADR-096, RFC-007 | Malformed/oversized/archive-bomb fixtures, scanner failure, unauthorized download; before uploads |
| TM-08 I/E | SSRF through job URL, custom AI endpoint or webhook reaches internal services — H | Destination validation, redirect/DNS/actual peer checks, restricted egress; RFC-010 | Loopback/private/metadata/redirect/rebinding tests; before outbound feature |
| TM-09 T/I/E | Prompt injection causes unauthorized tools, disclosure or mutation — H | Treat content as data, scoped retrieval/tools, typed validation, manual approval; ADR-043–050 | Adversarial fixtures, cross-tenant retrieval and tool-denial tests; V0.4–0.5 |
| TM-10 D | AI or sync abuse exhausts money, CPU or worker queues — H | Budgets, quotas, isolated queues, bounded retries; RFC-012 | Concurrent budget reservation, retry ambiguity, queue saturation; before feature |
| TM-11 I | Secrets or private content leak through logs, exports or backups — H | Redaction, no raw prompts, protected keys, encrypted backups, authorized export | Log capture assertions, export authorization, restore/key tests; first affected capability |
| TM-12 T/E | Malicious dependency, workflow or PR compromises release/home server — H | Pinned dependencies/actions, scoped CI, scans/SBOM, manual deploy, no untrusted home runner | Scan, permission review, provenance and deploy checks; V0.0.1 / first deployment |
| TM-13 I/E/D | Home host or admin compromised; service outage — H | Tunnel, Tailscale, network isolation, patching, least privilege, offsite recovery | Port/role review, external uptime and restore drill; first deployment |
| TM-14 T/R | Webhook forged or replayed; audit evidence altered — M | Signed timestamps, stable event IDs, restricted audit writes | Signature/replay tests, audit role permissions; relevant feature |
| TM-15 I/T | Offline cache exposed on shared device or stale sync overwrites data — H | Opt-in restricted cache, logout cleanup, versioned mutations; RFC-011 | Account switching, offline logout limits, conflict/tombstone tests; V1.0 |
| TM-16 I | Deleted workspace resurrected by restore — H | Backup expiry and deletion suppression; RFC-013 unresolved | Isolated restore with deleted tenant fixture before exposing data; before deletion/restore |
| TM-17 D | Flooded API, expensive filters or uploads exhaust DB/resources — H | Bounded pagination/filter complexity, rate limits, cancellation, quotas | Load and abusive input tests; first affected capability |

## Residual risk and release decisions
Home hosting has power/network/physical compromise risks; application encryption does not protect secrets from a fully compromised running host. Offline devices cannot be remotely wiped while disconnected. External AI/OAuth processors may retain data under their terms. Antivirus is not proof of harmless content. Privileged database operators can alter audit data. Public release requires review of applicable high risks, actual control evidence, privacy obligations and owner acceptance; unresolved security-critical RFCs block affected features.

## Maintenance
Architect references threat IDs in affected issues and review; Coder supplies negative tests and evidence. Reassess on new trust boundaries, auth/provider changes, data types, hosting changes or incidents. Track newly discovered threats and mitigations in issues, update this register with verified status/evidence, and escalate exceptions to owner. No risk is considered closed merely because a control is documented.
