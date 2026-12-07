# TDD-002 — identity tenancy

Status: Design baseline / implementation details subject to architect review. Release: v0.0.2. ADRs: 015, 030, 059–065 ([register](../adr/README.md)).

## Summary
Authenticate users and prevent cross-workspace access.

## Scope and dependencies
Implement only in the stated release or approved prerequisite slice. Follow [system design](../architecture/system-design.md), [quality policy](../engineering/quality.md) and [backlog](../product/backlog.md). No unrelated module changes.

## Components and data contracts
Identity users, workspaces, memberships and revocable sessions; one personal workspace provisioned atomically with initial account workflow. Owner permission set initially; future roles not exposed. Cookie HttpOnly Secure host-only SameSite=Lax, antiforgery on mutations, session revocation checked server-side. Google sign-in separate from integration consent. Extension OpenIddict PKCE later. Password PBKDF2 calibrated, verification/reset expiring single-use, throttling; MFA/passkeys before public registration.

## Runtime flow and implementation strategy
Resolve authenticated actor, authorize route workspace membership via narrow identity access, begin tenant transaction, parameterized set_config local, execute EF-filtered queries under FORCE RLS, commit/rollback. Runtime non-owner/non-BYPASSRLS; migrator separate. Composite FK (workspace_id,id) for tenant relationships. Missing context fails closed. Never accept workspace from body as authority. Background jobs establish explicit context. See RFC-001/002.

## Failure and security requirements
Fail closed on missing authorization or tenant context. Return safe errors, preserve atomic local invariants, bound retries and resource usage; never log secrets or raw sensitive content. External effects are not assumed atomic with database writes. Apply the specific constraints above.

## Acceptance and verification
Two users cannot read/write/link each other's data; pooled connection reuse after rollback does not leak context; missing context returns no tenant rows; revoked sessions denied; CSRF and role tests.

## Open decisions and exclusions
Exact identity lookup grants, cross-context transaction protocol and account linking need review. No claim of implementation or passing tests. Architect must expand exact schemas/contracts and issue-level acceptance before coding.
