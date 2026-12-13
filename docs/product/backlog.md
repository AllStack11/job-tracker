# Full roadmap backlog

Progress: ☑ complete (owner-accepted), ☐ pending. Update comments with PR links, verification evidence or blockers; do not mark complete before applicable exit criteria are met.
Planning IDs, not GitHub issues. Each work package requires architect-approved scope, contracts, dependencies, specific acceptance tests and exclusions before Ready. Sequence within milestone is provisional; previous milestone exit gates are dependencies unless architect documents safe overlap. All items require applicable quality policy and owner merge.

## v0.0.1 — Engineering foundation
| ID | Work package | Verification / exit evidence | Done | Comments |
|---|---|---|---|---|
| JT-001 | Repository bootstrap | Reviewed specification and owner acceptance | ☑ | Repository initialized; bootstrap PR merged. |
| JT-002 | Product specification review | Reviewed specification and owner acceptance | ☑ | Product specification approved in design sessions; bootstrap PR merged. |
| JT-003 | System design and ADR review | Reviewed specification and owner acceptance | ☑ | System design and ADR register approved; bootstrap PR merged. |
| JT-004 | Agent governance | Reviewed specification and owner acceptance | ☑ | Agent governance approved; bootstrap PR merged. |
| JT-005 | .NET solution scaffold | Applicable automated tests, documented behavior and architect review | ☑ | Owner accepted and merged [PR #14](https://github.com/AllStack11/job-tracker/pull/14); [Windows verification](https://github.com/AllStack11/job-tracker/pull/14#issuecomment-7497977885). Owner accepts the missing CI gate during bootstrap; follow-up JT-010. |
| JT-006 | React Vite scaffold | Applicable automated tests, documented behavior and architect review | ☑ | Owner accepted and merged [PR #17](https://github.com/AllStack11/job-tracker/pull/17). [Architect review](https://github.com/AllStack11/job-tracker/pull/17#pullrequestreview-6252481473) and [approved bootstrap verification](https://github.com/AllStack11/job-tracker/issues/16). Frontend harness and CI follow in JT-009 and JT-010. |
| JT-007 | Compose PostgreSQL | Applicable automated tests, documented behavior and architect review | ☑ | Owner accepted and merged [PR #20](https://github.com/AllStack11/job-tracker/pull/20). [Verification handoff](https://github.com/AllStack11/job-tracker/pull/20#issuecomment-7576606498). The time-limited local image exception and replacement are tracked in [#21](https://github.com/AllStack11/job-tracker/issues/21). |
| JT-008 | Backend test harness | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-009 | Frontend test harness | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-010 | CI quality gates | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-011 | Branch protections | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-012 | Bootstrap verification | Applicable automated tests, documented behavior and architect review | ☐ |  |

## v0.0.2 — Platform foundation
| ID | Work package | Verification / exit evidence | Done | Comments |
|---|---|---|---|---|
| JT-013 | Domain primitives | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-014 | Identity registration login logout | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-015 | Email verification and reset | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-016 | PG sessions and CSRF | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-017 | Workspace provisioning and RBAC | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-018 | RLS and composite FKs | Restricted PG role, cross-workspace denial and pool isolation tests | ☐ |  |
| JT-019 | Module migrations | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-020 | API version and errors | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-021 | OpenAPI generated client | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-022 | Idempotency and concurrency | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-023 | Restricted dispatcher spike | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-024 | Transactional outbox | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-025 | Hangfire queues and reconciliation | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-026 | Frontend shell | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-027 | Telemetry and health | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-028 | Two-tenant security checkpoint | Restricted PG role, cross-workspace denial and pool isolation tests | ☐ |  |

## v0.1 — Functional tracker
| ID | Work package | Verification / exit evidence | Done | Comments |
|---|---|---|---|---|
| JT-029 | Company CRUD | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-030 | Application aggregate and creation slice | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-031 | Application editing and archive | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-032 | Pipeline configuration | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-033 | Stage transitions and history | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-034 | Kanban drag drop | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-035 | Table filters sorting pagination | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-036 | Notes and tags | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-037 | Typed custom fields | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-038 | Saved views | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-039 | Atomic bulk | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-040 | CSV import preview and dedupe | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-041 | CSV export | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-042 | Basic dashboard | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-043 | Account export deletion baseline | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-044 | Home deployment and backup restore | Isolated restore with checksum and smoke verification | ☐ |  |

## v0.2 — Career workspace
| ID | Work package | Verification / exit evidence | Done | Comments |
|---|---|---|---|---|
| JT-045 | Contacts and links | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-046 | Interview rounds | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-047 | Interview preparation and question library | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-048 | Tasks | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-049 | Reminders and notifications | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-050 | Document storage abstraction | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-051 | Quarantine and malware scanner | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-052 | Isolated text extraction | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-053 | Immutable versions and attachments | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-054 | Calendar ICS | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-055 | Funnel and cohort analytics | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-056 | Source and document analytics | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-057 | FTS trigram search | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-058 | PWA install and mobile | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-059 | TOTP recovery and passkeys | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-060 | Session management | Applicable automated tests, documented behavior and architect review | ☐ |  |

## v0.3 — Connected workspace
| ID | Work package | Verification / exit evidence | Done | Comments |
|---|---|---|---|---|
| JT-061 | OpenIddict PKCE | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-062 | WXT extension | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-063 | JSON-LD capture | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-064 | DOM adapters and review | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-065 | OAuth credential protection | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-066 | Gmail checkpoint polling | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-067 | Deterministic email classification | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-068 | Matching and dedupe | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-069 | Integration inbox | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-070 | Suggestion approval stale checks | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-071 | Google Calendar one-way | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-072 | Disconnect and revocation | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-073 | Integration reliability and verification review | Applicable automated tests, documented behavior and architect review | ☐ |  |

## v0.4 — Intelligent workspace
| ID | Work package | Verification / exit evidence | Done | Comments |
|---|---|---|---|---|
| JT-074 | AI provider abstraction OpenRouter | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-075 | Model profiles | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-076 | Budget reservation and usage | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-077 | Ambiguous retry spike | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-078 | Prompt schemas and versioning | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-079 | Job extraction | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-080 | Résumé parsing | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-081 | Evidence scoring | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-082 | Interview prep | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-083 | Drafts | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-084 | AI caching | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-085 | Injection and SSRF tests | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-086 | Curated evaluation suite | Applicable automated tests, documented behavior and architect review | ☐ |  |

## v0.5 — Automated workspace
| ID | Work package | Verification / exit evidence | Done | Comments |
|---|---|---|---|---|
| JT-087 | Rule schema and form builder | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-088 | Trigger matcher | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-089 | Delays and DST spike | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-090 | Conditions and trusted task actions | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-091 | Approval action | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-092 | Execution state and retry cancel | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-093 | Templates | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-094 | Signed outbound webhooks | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-095 | Chunking and embedding | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-096 | Hybrid retrieval | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-097 | Grounded assistant tools | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-098 | RAG evaluation | Applicable automated tests, documented behavior and architect review | ☐ |  |

## v1.0 — Stable release
| ID | Work package | Verification / exit evidence | Done | Comments |
|---|---|---|---|---|
| JT-099 | Offline mutation queue | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-100 | Change cursor and tombstones | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-101 | Conflict resolution and cache purge | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-102 | Accessibility audit | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-103 | Threat model and penetration assessment | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-104 | Load and soak tests | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-105 | Restore drill | Isolated restore with checksum and smoke verification | ☐ |  |
| JT-106 | Privacy export deletion verification | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-107 | Cloud synthetic demo | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-108 | Self-hosting guide | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-109 | API docs | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-110 | Portfolio case studies | Applicable automated tests, documented behavior and architect review | ☐ |  |
| JT-111 | Release readiness | Applicable automated tests, documented behavior and architect review | ☐ |  |
