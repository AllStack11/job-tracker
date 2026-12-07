<div align="center">

# 🎯 Job Tracker

### Your job search, organized. Your next career move, informed.

An intelligent, self-hostable career management platform that brings applications, interviews, contacts, documents, analytics and automation into one workspace.

![Status: Design approved](https://img.shields.io/badge/status-design%20approved-blue)
![License: AGPL-3.0](https://img.shields.io/badge/license-AGPL--3.0-green)
![Target: .NET 10](https://img.shields.io/badge/target-.NET%2010-512BD4)
![Target: React](https://img.shields.io/badge/target-React-61DAFB)
![Target: PostgreSQL](https://img.shields.io/badge/target-PostgreSQL-4169E1)

[Vision](#-why-job-tracker) · [Features](#-planned-capabilities) · [Architecture](#-architecture) · [Roadmap](#-roadmap) · [Documentation](#-documentation)

</div>

> 🚧 **Development status:** Design approved; implementation not started. The features, diagrams and technology stack below describe the target system. There is no live demo, runnable application or verified CI result yet.

## 💡 Why Job Tracker

Job searching is a pipeline, not a spreadsheet. Applications arrive through different websites, conversations disappear into email threads, interview notes get scattered, and it becomes difficult to understand which strategies actually work.

Job Tracker is designed to replace that fragmented workflow with a personal career CRM. Capture an opportunity in seconds, track its lifecycle, prepare for interviews, manage follow-ups and learn from your own search data.

**The goal:** make the job search easier to manage without turning it into another full-time job.

## ✨ Planned capabilities

| Area | What it will do |
|---|---|
| 📋 Application management | Kanban and table views, custom stages, notes, tags, saved views and activity history |
| 🏢 Career CRM | Companies, recruiters, hiring managers, referrals and relationship history |
| 🎙️ Interview management | Multiple rounds, preparation, question library, feedback and outcomes |
| 📁 Document library | Immutable résumé versions, cover letters, attachments and application associations |
| 📅 Productivity | Tasks, reminders, calendar events and upcoming deadlines |
| 📊 Analytics | Conversion funnels, response rates, time in stage, sources and résumé performance |
| 🧩 Browser extension | Explicit job capture with structured extraction and duplicate warnings |
| 📬 Integration inbox | Gmail-derived suggestions, evidence and user-approved changes |
| 🧠 Optional AI | Résumé evidence matching, extraction, interview preparation, drafts and grounded search |
| ⚡ Automation | Configurable follow-up rules, reminders and signed outbound webhooks |
| 📱 PWA | Responsive workspace, installability and later opt-in offline synchronization |
| 🔐 Privacy | Workspace isolation, export, deletion, encrypted credentials and self-hosting |

### 🔄 A day in the life

```mermaid
flowchart LR
    A["🔎 Discover job"] --> B["📥 Capture"]
    B --> C["📋 Track application"]
    C --> D["📅 Prepare and follow up"]
    D --> E["🎙️ Interview"]
    E --> F["📊 Review outcomes"]
    F -. improve strategy .-> A
```

### 📌 Application pipeline

```mermaid
flowchart LR
    S[Saved] --> A[Applied]
    A --> SC[Screening]
    SC --> I[Interviewing]
    I --> O[Offer]
    O --> AC[Accepted]
    A --> R[Rejected]
    I --> R
    S --> CL[Closed]
    A --> W[Withdrawn]
```

The diagram illustrates common paths, not a rigid state machine. Custom stages map to standardized categories; skipping, corrections and confirmed reopening are supported by the design. Archive status is independent of lifecycle stage.

## 🏗️ Architecture

Job Tracker uses a **modular monolith with an independently deployed background worker**. This provides clear domain boundaries, transactional consistency and operational simplicity without prematurely adopting microservices.

```mermaid
flowchart TB
    U["👤 Browser / PWA"] --> EDGE["☁️ Cloudflare Tunnel"]
    EXT["🧩 Browser extension"] --> EDGE
    subgraph HOME["🏠 Home server — Docker Compose"]
        EDGE --> C["Caddy gateway"]
        C --> WEB["React static assets"]
        C --> API["ASP.NET Core API + SignalR"]
        API --> PG[("PostgreSQL + pgvector")]
        WORK[".NET Worker / Hangfire"] --> PG
        WORK --> SCAN["Document scanner"]
        API --> OBS["OpenTelemetry / Alloy"]
        WORK --> OBS
        PG -. durable notifications .-> API
    end
    WORK --> GOOGLE["Google APIs"]
    WORK --> AI["OpenRouter BYOK"]
    WORK --> SMTP["SMTP provider"]
    PG --> BACKUP["Encrypted offsite backup"]
    OBS --> GRAF["Grafana Cloud"]
```

The diagram is a target deployment, with optional integrations and scanner introduced as their features ship. Cloudflare Tunnel is initiated outbound from the home server. Administrative access uses Tailscale; the database is not publicly exposed.

### 🧱 Domain modules

| Module | Responsibility |
|---|---|
| Identity | Accounts, workspaces, membership, sessions and authorization |
| Applications | Applications, lifecycle, notes, custom fields and saved views |
| Relationships | Companies, contacts and application associations |
| Interviews | Rounds, participants, preparation and feedback |
| Documents | Versioned documents and secure storage |
| Productivity | Tasks, reminders, notifications and calendar |
| Analytics | Queries, metrics and later projections |
| Integrations | External connections, sync and suggestions |
| Intelligence | AI requests, usage, retrieval and validated results |
| Automation | Rules, execution state and actions |

Modules communicate through explicit contracts and versioned events. They are logical boundaries within the same system, not independent network services.

### ⚙️ How a mutation works

```mermaid
sequenceDiagram
    participant UI as React client
    participant API as .NET API
    participant DB as PostgreSQL
    participant W as Worker
    UI->>API: Authorized mutation + If-Match
    API->>DB: Begin tenant transaction
    API->>DB: State + history + outbox
    DB-->>API: Commit
    API-->>UI: Updated resource + ETag
    W->>DB: Claim durable event
    W->>DB: Apply idempotent background effect
    W->>DB: Record completion
```

The transactional outbox prevents committed changes from losing their associated events. Delivery is at least once; consumers must handle duplicates. Optimistic concurrency prevents silent overwrites.

### 🛠️ Technology stack

| Layer | Planned technology |
|---|---|
| Frontend | React, Vite, TypeScript, TanStack Router/Query/Table, shadcn/ui, Tailwind |
| Backend | .NET 10 LTS, ASP.NET Core Minimal APIs, EF Core, FluentValidation |
| Database | PostgreSQL, pgvector, full-text search, row-level security |
| Background jobs | Hangfire with PostgreSQL storage |
| API contracts | OpenAPI, Scalar, generated TypeScript client |
| Authentication | ASP.NET Core Identity, OpenIddict, cookies and scoped bearer tokens |
| AI | Microsoft.Extensions.AI, OpenRouter BYOK |
| Extension | WXT, Chromium Manifest V3 |
| Infrastructure | Docker Compose, Caddy, Cloudflare Tunnel, Tailscale |
| Observability | OpenTelemetry, Grafana Alloy, Grafana stack |
| Testing | xUnit, Testcontainers, Vitest, Playwright, Stryker |
| Delivery | GitHub Actions, GHCR, immutable images, manual production approval |

Package versions, compatibility and licensing will be verified during implementation. Redis, Kubernetes and separate vector databases are intentionally deferred until justified.

## 🧠 AI that assists, not decides

AI is optional. The core tracker must remain usable without a model provider. Bring your own key initially; managed inference is a future commercial option.

```mermaid
flowchart LR
    A[Authorized inputs] --> B[Versioned prompt]
    B --> C[Provider adapter]
    C --> D[Structured validation]
    D --> E[Evidence and result]
    E --> F{Application change proposed}
    F -->|Yes| G[User review]
    G -->|Approve| H[Authorized mutation]
    F -->|No| I[Display result]
```

Résumé matching is an evidence-based compatibility heuristic, not a prediction of hiring success. The system will expose supporting evidence and missing requirements rather than invent qualifications. External AI calls are subject to configured data permissions, budgets and usage tracking. No automatic application submission or email sending is planned.

## 🔒 Security and privacy by design

- Workspace-scoped authorization, EF tenant filters, PostgreSQL FORCE RLS and composite tenant foreign keys.
- Revocable secure browser sessions; OAuth code + PKCE for extension access.
- Encrypted provider credentials and externally protected key material.
- Quarantined uploads, pluggable malware scanning and bounded extraction; public uploads fail closed.
- Explicit approval of integration/AI-proposed application changes.
- User-controlled export and deletion, restricted offline caching, no raw sensitive content in telemetry.
- Encrypted offsite backups and tested restoration; separate synthetic portfolio demo.

These are design commitments, not a completed security audit. See [security design](docs/architecture/security.md).

## 🧪 Engineering standards

The project is intended to demonstrate production-oriented engineering rather than just CRUD screens.

| Practice | Intended evidence |
|---|---|
| 🧩 Modular boundaries | Automated architecture tests |
| 🛡️ Tenant isolation | Real PostgreSQL two-workspace tests |
| 🔁 Reliability | Outbox replay, concurrency and crash recovery tests |
| 📐 Contract stability | OpenAPI lint, breaking-change detection and client drift checks |
| 🧬 Test quality | Risk-based coverage and targeted mutation testing |
| 🌐 User experience | Playwright, accessibility and responsive testing |
| 📈 Performance | Representative load tests, query plans and telemetry |
| 📦 Supply chain | Dependency/secret/image scans, SBOM and immutable releases |

See the [quality policy](docs/engineering/quality.md) for gates and thresholds. No passing badges are shown until CI actually produces evidence.

## 🗺️ Roadmap

| Milestone | Focus | Status |
|---|---|---|
| v0.0.1 | Engineering foundation, tooling, Compose and CI | ⏳ Planned |
| v0.0.2 | Identity, tenancy, API, persistence and worker | ⏳ Planned |
| v0.1 | Personally usable application tracker | ⏳ Planned |
| v0.2 | CRM, interviews, documents, tasks and analytics | ⏳ Planned |
| v0.3 | Browser extension, Gmail inbox and calendar | ⏳ Planned |
| v0.4 | Optional AI and résumé intelligence | ⏳ Planned |
| v0.5 | Automation, webhooks and grounded assistant | ⏳ Planned |
| v1.0 | Offline sync, hardening, self-hosting and demo | ⏳ Planned |

The [full backlog](docs/product/backlog.md) is the authoritative work-package tracker. See [roadmap](docs/product/roadmap.md) for release exit criteria. No release dates are promised.

## 📂 Repository layout

Current repository is documentation-first. The following application layout is planned; directories will be introduced when their implementation begins.

```text
job-tracker/
├── apps/
│   ├── api/             # ASP.NET Core host
│   ├── worker/          # Background processing
│   ├── web/             # React PWA
│   └── extension/       # Browser extension
├── src/
│   ├── Modules/         # Domain modules
│   └── BuildingBlocks/  # Shared primitives
├── packages/            # Generated client and shared UI
├── tests/               # Unit, integration, architecture, E2E
├── infrastructure/     # Deployment and observability
├── docs/               # Product and engineering knowledge
└── .github/            # Repository governance and CI
```

## 📚 Documentation

| Reference | Purpose |
|---|---|
| [Product specification](docs/product/specification.md) | Requirements and product boundaries |
| [Architecture overview](docs/architecture/system-architecture-overview.md) | Executive summary and detailed breakdown |
| [Diagram atlas](docs/architecture/system-architecture-diagrams.md) | 40 diagrams from system context to runtime flows |
| [System design](docs/architecture/system-design.md) | Consolidated architecture baseline |
| [Decision register](docs/adr/README.md) | 108 recorded architecture decisions |
| [Intelligence and integrations](docs/architecture/intelligence-integrations.md) | AI and external workflows |
| [Security](docs/architecture/security.md) | Security and privacy design |
| [Open issues](docs/architecture/open-issues.md) | Unresolved implementation decisions |
| [Infrastructure](docs/operations/infrastructure.md) | Hosting, deployment and recovery |
| [Quality](docs/engineering/quality.md) | Testing and verification policy |
| [Coding standards](docs/engineering/coding-standards.md) | Mandatory style, comments, efficiency and security |
| [Governance](docs/engineering/governance.md) | Branching, review and release rules |
| [Agent instructions](AGENTS.md) | Canonical development instructions |

| [Technical design documents](docs/design/README.md) | 13 subsystem implementation references |
| [RFC register](docs/rfcs/README.md) | 13 proposed technical decisions and validation gates |


## 🚀 Getting started

The project is currently in its documentation phase. You can clone the repository to explore the design:

```bash
git clone https://github.com/AllStack11/job-tracker.git
cd job-tracker
```

Start with the architecture overview, then the backlog and engineering policies. Build, migration, Docker startup and test commands will be documented and verified during v0.0.1. There is no runnable deployment command yet.

## 🤝 Development and contributions

Development follows a platform-agnostic Architect/Coder workflow: architect specifies a bounded issue, coder implements and tests, CI verifies, architect reviews the exact commit, and the owner merges. AI assistance is used transparently; it is not a substitute for independent human review.

Read [CONTRIBUTING.md](CONTRIBUTING.md), [AGENTS.md](AGENTS.md) and [SECURITY.md](SECURITY.md) before contributing. External contribution and commercial relicensing terms require review before accepting contributions.

## 📜 License

The public core is licensed under [GNU Affero General Public License v3.0 only](LICENSE). The project is intended to remain independently self-hostable. Future managed or commercial services are planned separately; no proprietary service is implemented. Dependency licensing and contribution terms still require validation.

---

<div align="center">

**🎯 Built to make the job search more organized, measurable and intentional.**

[Explore the architecture](docs/architecture/system-architecture-overview.md) · [Follow development](https://github.com/AllStack11/job-tracker/issues)

</div>
