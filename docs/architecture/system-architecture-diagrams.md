# System architecture diagram atlas

**Status:** Logical target architecture, not as-built. Read [overview](system-architecture-overview.md) first. C4-style context/container/component views use portable Mermaid flowcharts; lower levels use sequence, ER and state diagrams. Arrows are labeled or explained below; diagrams omit incidental fields and are not executable specifications. All tenant operations require authorization. Proposed designs remain subject to ADRs and [open issues](open-issues.md).

## Navigation

| Level | Diagrams |
|---|---|
| Context and deployment | D01–D04 |
| Modules and frontend | D05–D09 |
| API and domain | D10–D18 |
| Reliability and integrations | D19–D27 |
| Intelligence | D28–D30 |
| Security and offline | D31–D36 |
| Operations | D37–D40 |

## D01 — System context

```mermaid
flowchart LR
U[Job seeker] --> P[Job Tracker]
U --> E[Browser extension]
E --> P
P --> G[Google identity and APIs]
P --> A[OpenRouter BYOK]
P --> M[SMTP provider]
P --> W[Webhook recipients]
P --> B[Offsite backup]
P --> O[Grafana Cloud]
```

External systems are optional except infrastructure required for core operation; arrows represent interactions, not unrestricted access.

## D02 — Container view

```mermaid
flowchart LR
B[React PWA] --> C[Caddy]
E[WXT extension] --> C
C --> S[Static SPA assets]
C --> A[ASP.NET API and SignalR]
A --> P[(PostgreSQL)]
W[.NET worker and Hangfire] --> P
W --> X[External providers]
W --> V[Scanner]
A --> O[OTel collector]
W --> O
P -. durable notifications .-> A
```

API and worker are separate processes sharing module libraries and PostgreSQL; no internal HTTP dependency.

## D03 — Home deployment and network boundaries

```mermaid
flowchart TD
U[Internet client] --> CF[Cloudflare edge]
CF --> T[Outbound tunnel session]
subgraph Home[Home server private network]
T --> F[cloudflared]
F --> C[Caddy]
C --> A[API]
A --> P[(PG volume)]
W[Worker] --> P
W --> V[ClamAV]
A --> L[Alloy]
W --> L
end
Admin[Owner] --> TS[Tailscale]
TS --> SSH[Private SSH]
SSH --> Home
P --> BK[Encrypted backup job]
BK --> S3[Private S3 bucket]
L --> GC[Grafana Cloud]
```

Tunnel initiated outbound by cloudflared; arrows show request path. No public PostgreSQL, scanner or SSH ports.

## D04 — Environment isolation

```mermaid
flowchart LR
CI[GitHub Actions] --> R[GHCR immutable images]
R --> ST[Temporary staging]
R --> PR[Home production]
R --> DE[Cloud demo]
ST --> S[(Staging DB and keys)]
PR --> P[(Real data and keys)]
DE --> D[(Synthetic DB and keys)]
```

No production data or secrets flow to staging/demo.

## D05 — Logical module collaboration

```mermaid
flowchart TD
I[Identity context] --> A[Applications]
I --> R[Relationships]
I --> N[Interviews]
I --> D[Documents]
I --> P[Productivity]
I --> X[Integrations]
I --> L[Intelligence]
I --> W[Automation]
I --> Q[Analytics]
A --> R
N --> A
D --> A
P --> A
X --> A
L --> A
W --> P
W --> X
A -. events .-> Q
A -. events .-> W
N -. events .-> P
```

Arrows are use-case/contract relationships, not necessarily project references. No cross-module direct writes.

## D06 — Vertical slice internals

```mermaid
flowchart TD
HTTP[Endpoint] --> V[Validator]
HTTP --> H[Command handler]
V --> H
H --> D[Domain aggregate]
H --> C[Module contracts]
H --> U[Unit of work]
D --> U
U --> EF[EF Core context]
EF --> DB[(Module schema)]
U --> O[(Outbox)]
Q[Query handler] --> EF
Q --> DTO[Projected DTO]
```

Transaction coordination across contexts is an explicit design task.

## D07 — Dependency direction

```mermaid
flowchart TD
Host[API and worker composition roots] --> F[Feature handlers]
Host --> INF[Infrastructure adapters]
F --> DOM[Domain]
F --> PORT[Contracts and ports]
INF --> PORT
INF --> DOM
DOM --> BB[Stable BuildingBlocks]
```

Domain never depends on host, EF or provider SDKs; enforce with architecture tests.

## D08 — Frontend layers

```mermaid
flowchart TD
R[TanStack Router] --> F[Feature pages]
F --> U[UI components]
F --> Q[TanStack Query]
F --> FORM[RHF and Zod]
F --> T[Table and Kanban]
Q --> G[Generated API client]
G --> A[REST API]
S[SignalR client] --> Q
R --> URL[URL filter state]
```

Server state is authoritative; board/table share query data.

## D09 — Optimistic update and conflict

```mermaid
sequenceDiagram
participant U as User
participant C as React Query
participant A as API
participant D as PostgreSQL
U->>C: Move card
C->>C: Snapshot and optimistic update
C->>A: Transition with If-Match
A->>D: Validate version and commit
alt success
D-->>A: New version
A-->>C: Updated resource and ETag
C->>C: Invalidate and refetch
else stale or failure
A-->>C: 412 or error
C->>C: Rollback and refetch
C-->>U: Resolve conflict or retry
end
```

Optimism never bypasses server invariants.

## D10 — Tenant-scoped request

```mermaid
sequenceDiagram
participant C as Client
participant A as API
participant I as Identity
participant P as PostgreSQL
C->>A: Workspace path and API version
A->>I: Authenticate and authorize membership
alt authorized
A->>P: Begin transaction and set_config local
A->>P: Execute tenant-filtered query
P-->>A: RLS-filtered rows
A->>P: Commit or rollback
A-->>C: DTO response
else denied
A-->>C: 401 or 403 or 404
end
```

Membership lookup uses narrowly scoped identity access; tenant context is established before tenant data access.

## D11 — Application creation

```mermaid
sequenceDiagram
participant C as Client
participant A as Endpoint
participant H as Handler
participant P as PostgreSQL
C->>A: POST with idempotency key
A->>H: Validated authorized command
H->>P: Begin tenant transaction
H->>P: Check key and request hash
alt new request
H->>P: Resolve company and insert application
H->>P: Insert history and outbox and response record
H->>P: Commit
H-->>C: 201 Location and ETag
else same request
H-->>C: Replay recorded response
else key reused with different body
H-->>C: 409
end
```

Unique key and concurrency handling must prevent simultaneous duplicate creates.

## D12 — API error and concurrency decisions

```mermaid
flowchart TD
R[Mutation] --> A{Authorized}
A -->|No| X[401 403 or 404]
A -->|Yes| V{Valid request}
V -->|No| E[400 or 422]
V -->|Yes| M{Required If-Match present}
M -->|No| P[428]
M -->|Yes| S{Version matches}
S -->|No| C[412]
S -->|Yes| D{Domain invariant valid}
D -->|No| F[409 or 422]
D -->|Yes| K[Commit and return ETag]
```

Applies to versioned mutations; create does not require If-Match.

## D13 — Async operation lifecycle

```mermaid
stateDiagram-v2
[*] --> Queued
Queued --> Running
Queued --> Cancelled
Running --> Succeeded
Running --> Failed
Running --> Cancelled
Running --> Queued: retry or recovered lease
Succeeded --> [*]
Failed --> [*]
Cancelled --> [*]
```

Cancellation is cooperative; external effects may already have occurred.

## D14 — Application lifecycle categories

```mermaid
stateDiagram-v2
[*] --> Saved
Saved --> Applied
Applied --> Screening
Screening --> Interviewing
Interviewing --> Offer
Offer --> Accepted
Applied --> Rejected
Interviewing --> Rejected
Saved --> Closed
Applied --> Withdrawn
Rejected --> Applied: confirmed reopen
Interviewing --> Screening: correction
Applied --> Saved: correction reason
```

Representative transitions only, not an exhaustive allowlist. Flexible skips/backward/reopen; archive separate, ghosting derived.

## D15 — Core logical ER model

```mermaid
erDiagram
WORKSPACE ||--o{ MEMBERSHIP : contains
USER ||--o{ MEMBERSHIP : joins
WORKSPACE ||--o{ COMPANY : owns
WORKSPACE ||--o{ APPLICATION : owns
WORKSPACE ||--o{ STAGE : defines
COMPANY ||--o{ APPLICATION : receives
STAGE ||--o{ APPLICATION : current
APPLICATION ||--o{ STAGE_TRANSITION : records
APPLICATION ||--o{ NOTE : contains
APPLICATION ||--o{ APPLICATION_TAG : tagged
TAG ||--o{ APPLICATION_TAG : links
APPLICATION ||--o{ INTERVIEW : schedules
APPLICATION ||--o{ APPLICATION_CONTACT : links
CONTACT ||--o{ APPLICATION_CONTACT : participates
APPLICATION o|--o{ TASK : relates
```

Logical cardinalities; standalone tasks also supported, so application link may be nullable. All tenant relations use workspace composite keys.

## D16 — Custom fields and saved views

```mermaid
erDiagram
WORKSPACE ||--o{ FIELD_DEFINITION : owns
FIELD_DEFINITION ||--o{ FIELD_OPTION : defines
APPLICATION ||--o{ FIELD_VALUE : has
FIELD_DEFINITION ||--o{ FIELD_VALUE : types
FIELD_VALUE ||--o{ MULTI_SELECT_VALUE : contains
FIELD_OPTION ||--o{ MULTI_SELECT_VALUE : references
WORKSPACE ||--o{ SAVED_VIEW : owns
```

Typed discriminator and constraints; scalar select uses option ID; views store declarative query not copied records.

## D17 — Document version model

```mermaid
erDiagram
WORKSPACE ||--o{ DOCUMENT : owns
DOCUMENT ||--o{ DOCUMENT_VERSION : versions
DOCUMENT_VERSION ||--o| DOCUMENT_CONTENT : stores
APPLICATION ||--o{ APPLICATION_DOCUMENT : attaches
DOCUMENT_VERSION ||--o{ APPLICATION_DOCUMENT : referenced
```

Initial bytea storage; future external provider may omit binary row. Attachment references immutable version.

## D18 — Search and analytics evolution

```mermaid
flowchart LR
D[(Relational state and history)] --> Q[Direct SQL projections]
Q --> A[Analytics API]
D --> F[FTS and trigram indexes]
F --> S[Search API]
D --> E[Outbox events]
E --> P[Incremental analytics facts]
P --> A
D --> C[Authorized chunks]
C --> V[pgvector embeddings]
V --> S
```

Projections and vectors introduced only when needed; exact metrics use SQL.

## D19 — Transactional outbox

```mermaid
sequenceDiagram
participant A as API
participant P as PostgreSQL
participant W as Dispatcher
participant C as Consumer
A->>P: Begin transaction
A->>P: State plus history plus outbox
A->>P: Commit
W->>P: Claim available event with lease
W->>C: Deliver event
C->>P: Deduplicate and apply effect atomically
C-->>W: Acknowledge
W->>P: Mark processed
Note over W,C: Crash before acknowledgement may redeliver
```

Restricted dispatcher access unresolved; consumer must set tenant context.

## D20 — Worker queues and resource isolation

```mermaid
flowchart TD
D[(Durable operations and outbox)] --> H[Hangfire scheduling]
H --> C[Critical pool]
H --> N[Default pool]
H --> I[Integration pool]
H --> A[AI pool]
H --> S[Document pool]
C --> P[(PostgreSQL)]
N --> P
I --> X[External APIs]
A --> L[Model provider]
S --> V[Scanner]
R[Reconciler] --> D
R --> H
```

Queue isolation prevents slow AI jobs starving reminders; resource limits still required.

## D21 — Enqueue gap recovery

```mermaid
sequenceDiagram
participant A as API
participant D as Durable state
participant H as Hangfire
participant R as Reconciler
A->>D: Commit pending operation
A->>H: Attempt enqueue
alt enqueue succeeds
H->>D: Claim operation idempotently
else crash or enqueue failure
R->>D: Find eligible unclaimed operation
R->>H: Enqueue stable operation reference
H->>D: Claim operation idempotently
end
```

Illustrative recovery design; atomic claim and reconciliation protocol require spike.

## D22 — Real-time invalidation

```mermaid
sequenceDiagram
participant W as Worker
participant P as PostgreSQL
participant A as API
participant C as Client
W->>P: Commit result and durable notification
P-->>A: LISTEN NOTIFY wakeup
A->>P: Read durable notification
A-->>C: SignalR resource version hint
C->>A: Refetch REST resource
A-->>C: Authoritative DTO
Note over A,P: Poll catch-up if wakeup missed
```

Authorize workspace group membership; duplicates/out-of-order hints tolerated.

## D23 — Browser extension capture

```mermaid
flowchart TD
U[Explicit capture click] --> J{JSON-LD available}
J -->|Yes| R[Review extracted fields]
J -->|No| D{DOM adapter}
D -->|Yes| R
D -->|No| V[Visible text]
V --> A{AI enabled}
A -->|Yes| E[Optional extraction]
A -->|No| M[Manual entry]
E --> R
M --> R
R --> K[Duplicate warning and confirmation]
K --> S[Create via API]
```

Minimal permissions, no crawling; PKCE authentication.

## D24 — Gmail incremental sync

```mermaid
sequenceDiagram
participant W as Worker
participant G as Gmail
participant P as PostgreSQL
participant U as User
participant A as API
W->>P: Read checkpoint
W->>G: Fetch incremental changes
G-->>W: Messages and history cursor
W->>W: Filter classify extract match
W->>P: Deduplicate and persist events and suggestions
W->>P: Advance checkpoint after durable processing
U->>A: Fetch inbox
A->>P: Read authorized suggestions
P-->>A: Suggestions
A-->>U: Inbox suggestion
U->>A: Review suggestion
Note over W,G: Expired cursor triggers bounded resync
```

User approval through API; raw retention minimized.

## D25 — Suggestion approval

```mermaid
sequenceDiagram
participant U as User
participant A as API
participant P as PostgreSQL
U->>A: Approve or edit proposed diff
A->>P: Load suggestion and target version
alt stale target
A->>P: Mark stale
A-->>U: Renew review
else valid and authorized
A->>P: Atomic mutation audit outbox and applied status
A-->>U: Updated resource
end
```

Dismiss is a separate audited action; no automatic application mutation.

## D26 — Automation execution state

```mermaid
stateDiagram-v2
[*] --> Pending
Pending --> Running
Running --> Waiting: delay
Waiting --> Running: continuation
Running --> AwaitingApproval: proposed mutation
AwaitingApproval --> Running: approved
AwaitingApproval --> Skipped: dismissed
Running --> Skipped: condition false
Running --> Succeeded
Running --> Failed
Waiting --> Cancelled
Pending --> Cancelled
Running --> Cancelled
AwaitingApproval --> Cancelled
Succeeded --> [*]
Skipped --> [*]
Failed --> [*]
Cancelled --> [*]
```

Immutable rule version, durable steps, bounded retries and reentry correlation.

## D27 — Follow-up automation and outbound delivery

```mermaid
flowchart TD
E[Application applied event] --> M[Match rule version]
M --> P[Persist execution]
P --> D[Schedule seven-day delay]
D --> C{Still applied and same transition}
C -->|No| S[Skip]
C -->|Yes| T[Idempotent task creation]
T --> N[Durable notification]
T --> W[Optional webhook event]
W --> H[Sign timestamp and payload]
H --> X[Recipient]
X -->|Failure| R[Bounded retry or dead letter]
R --> H
```

Task creation is preauthorized by trusted rule; webhook requires configured subscription and SSRF controls.

## D28 — AI request and budget

```mermaid
sequenceDiagram
participant U as User
participant A as API
participant P as PostgreSQL
participant W as Worker
participant L as Model provider
U->>A: Request analysis
A->>P: Reserve budget and persist operation
A-->>U: 202 operation location
W->>P: Claim request and load authorized inputs
W->>L: Versioned prompt and schema
L-->>W: Output and usage
W->>W: Validate structured result
W->>P: Persist result and reconcile usage
Note over W,L: Ambiguous provider outcome requires reconciliation
U->>A: Poll operation or refetch
A-->>U: Validated result
```

Provider call not atomic with DB; no guarantee against duplicate billing.

## D29 — Résumé compatibility

```mermaid
flowchart TD
R[Immutable resume version] --> X[Extract evidence]
J[Stored job description] --> Q[Extract requirements]
X --> M[Deterministic and semantic matching]
Q --> M
M --> W[Weighted heuristic]
M --> G[Mandatory qualification gaps]
W --> O[Score and evidence links]
G --> O
O --> U[User review]
```

Illustrative weights documented in overview; no hiring probability or invented experience.

## D30 — RAG indexing and assistant retrieval

```mermaid
flowchart LR
D[Authorized source versions] --> C[Extract normalize chunk]
C --> E[Embedding adapter]
E --> P[(Tenant scoped chunks and vectors)]
Q[User query] --> A[Authorized retrieval]
P --> A
F[FTS and structured filters] --> A
A --> R[Rank and assemble context]
R --> L[Model]
L --> V[Validate grounded answer]
V --> U[Answer with source links]
L --> T[Typed tool request]
T --> K[Authorization and allowlist]
K --> S[Read or proposed mutation]
```

No arbitrary network/SQL; retrieved text is untrusted; exact analytics via typed SQL queries.

## D31 — Authentication channels

```mermaid
flowchart TD
B[Browser] --> I[Identity login]
I --> S[(Revocable PG session)]
I --> C[Secure HttpOnly cookie]
C --> A[API plus antiforgery]
E[Extension] --> O[OpenIddict authorize]
O --> P[PKCE code exchange]
P --> T[Scoped access token and rotated refresh]
T --> A
A --> W[Workspace membership and permission]
```

Google sign-in separate from integration OAuth; token storage isolated from PWA.

## D32 — Tenant isolation defense in depth

```mermaid
flowchart TD
R[Authenticated request] --> M{Membership and permission}
M -->|Denied| X[Reject]
M -->|Allowed| T[Transaction-local workspace context]
T --> F[EF tenant filters]
F --> P[FORCE RLS]
P --> K[Composite workspace FK]
K --> D[(Tenant rows)]
W[Authorized worker job] --> T
Z[Privileged migrator] -. schema changes only .-> D
```

Composite FK applies to writes; RLS applies to tenant reads/writes. No general worker bypass.

## D33 — Credential protection

```mermaid
flowchart LR
U[Authorized credential input] --> A[API]
A --> DP[Data Protection purpose isolation]
K[Externally protected key ring] --> DP
DP --> P[(Encrypted credential)]
P --> W[Authorized worker]
K --> W
W --> X[Provider call]
S[SOPS age encrypted config] --> M[Protected mounted secrets]
```

Plaintext only in authorized process memory as needed; never logs or client response.

## D34 — Document quarantine and scanning

```mermaid
flowchart TD
U[Multipart upload] --> V{Size signature structure valid}
V -->|No| R[Reject]
V -->|Yes| Q[(Quarantined binary and metadata)]
Q --> S{Scanner outcome}
S -->|Malicious| D[Reject and remove content]
S -->|Unavailable| H[Remain quarantined]
S -->|Clean| A[Mark available]
A --> E[Isolated bounded extraction]
A --> L[Authorized attachment download]
```

Public fail closed; private optional scanner policy explicit. Final file allowlist unresolved.

## D35 — Workspace deletion and offline privacy

```mermaid
flowchart TD
U[Recent auth and confirmation] --> D[Disable workspace access]
D --> R[Revoke sessions and integrations]
R --> J[Cancel or fence jobs]
J --> P[Delete relational data and credentials]
P --> F[Delete files embeddings and caches]
F --> B[Record restore suppression]
B --> E[Backup expiry]
R --> C[Connected client clears local data]
```

Disconnected device cannot be remotely erased; restore suppression must survive restoration.

## D36 — Offline sync proposed flow

```mermaid
sequenceDiagram
participant C as PWA
participant I as IndexedDB
participant A as API
participant P as PostgreSQL
C->>I: Store opt-in mutation with UUID and version
C->>A: Reconnect and submit mutation batch
A->>P: Authorize dedupe and validate versions
A-->>C: Applied results or explicit conflicts
C->>A: Pull changes after durable cursor
A-->>C: Changes and tombstones
C->>I: Apply authorized changes and advance cursor
Note over C,I: Clear on logout and isolate workspace
```

Dedicated change feed not outbox; retention and conflict semantics require design.

## D37 — Telemetry and audit separation

```mermaid
flowchart LR
A[API] --> O[OTel and ILogger]
W[Worker] --> O
O --> L[Alloy]
L --> G[Grafana metrics logs traces]
G --> AL[Alerts and runbooks]
A --> P[(PG security audit)]
W --> P
A --> H[(Business history)]
W --> H
U[External uptime monitor] --> AL
```

No raw prompts/documents/secrets or tenant IDs in metric labels.

## D38 — CI and manual release

```mermaid
flowchart TD
PR[Feature PR] --> Q[Build lint test security contract mutation gates]
Q --> R[Architect review exact commit]
R --> M[Owner squash merge]
M --> B[Build immutable images SBOM signatures]
B --> S[Staging migration and smoke]
S --> A[Owner deploy approval]
A --> L[Deployment lock and verified backup]
L --> D[Privileged migrator]
D --> U[Update Compose digests]
U --> H{Health and smoke}
H -->|Pass| OK[Release verified]
H -->|Fail| RB[Compatible image rollback]
```

No automatic DB restore; expand-contract migration compatibility required.

## D39 — Backup and restore

```mermaid
flowchart LR
P[(PostgreSQL)] --> D[Consistent pg_dump]
K[Protected key ring] --> B[Recovery backup]
D --> E[Compress encrypt checksum manifest]
B --> E
E --> S[Private offsite S3]
S --> V[Verify and decrypt in isolated restore]
V --> R[(Restored database)]
R --> X[Apply deletion suppression and smoke tests]
```

Daily backups, 30d retention, monthly restore; separate recovery key custody.

## D40 — Scaling progression

```mermaid
flowchart TD
H[Home single server] --> M{Measured bottleneck}
M -->|DB or backup pressure| D[Managed PG or object storage]
M -->|Worker backlog| W[Scale isolated workers]
M -->|API saturation| A[Multiple API replicas]
A --> R[Redis only if coordination needed]
D --> E{Independent module scaling justified}
W --> E
R --> E
E -->|Yes| S[Extract bounded module]
E -->|No| K[Keep modular monolith]
```

Cloud migration can precede scaling for availability/security; no Kubernetes by default.
