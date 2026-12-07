# Dependency management policy

## Principles
Prefer platform capabilities and existing approved dependencies over redundant packages. Evaluate maintenance cost, attack surface, compatibility and licensing—not just download count. This policy supplements [coding standards](coding-standards.md), [quality](quality.md) and [governance](governance.md).

## Selection and authority
| Change | Authority / evidence |
|---|---|
| Routine utility within approved architecture | Coder may propose in scoped PR; justify need and alternatives; Architect reviews |
| New architectural framework, persistence/provider dependency or external service | Architect proposal and owner approval before adoption |
| Major upgrade or incompatible contract/runtime change | Impact assessment, migration/rollback plan and owner approval |
| License ambiguity, security exception or paid service | Owner decision; legal/security review as appropriate |

For each new direct dependency record purpose, alternatives (including standard library), supported runtime/platform, maintenance/release history, license, transitive footprint, known vulnerabilities, resource impact and exit strategy proportional to risk. Avoid abandoned, typosquatted or unverified packages; verify publisher and canonical registry. No speculative dependencies.

## Reproducible resolution
- .NET: central package versions in Directory.Packages.props, SDK pinned via global.json, enable and commit NuGet lock files for reproducible application restores; CI uses locked restore once configured.
- Frontend: pin package manager in package.json, commit pnpm-lock.yaml, CI frozen lockfile. Prefer explicit reviewed direct versions and controlled upgrades.
- Containers: approved upstream images, immutable digests for release, update deliberately. GitHub Actions pinned full commit SHA with readable version comments.
- Commit manifest and lockfile changes together; inspect unexpected transitive changes. Never edit generated lockfiles by hand to hide changes.
- Use trusted registries, restrict private/public package resolution where relevant, avoid arbitrary install scripts; allow required build scripts only after review. Never expose registry credentials to untrusted PRs.

## Licensing
Core is AGPL-3.0-only. Record SPDX identifiers, notices, source obligations and distribution/network-use implications; inspect transitive dependencies, bundled assets and container contents. Permissive licenses are generally easier to integrate but still require notice compliance. Copyleft, source-available, noncommercial, proprietary or unknown terms require case-specific review. Do not infer compatibility from an SPDX label alone. Proposed SDK licensing and commercial-service boundaries remain subject to legal validation. No relicensing or license exceptions without owner approval.

## Security and upgrades
Use Dependabot and approved NuGet/pnpm audit, CodeQL, Trivy and SBOM tooling as defined in quality/security policies. Triage findings by severity, reachability, exploitability and exposure; critical release blockers follow existing policy. A scan is not proof of safety.
- Review security alerts promptly; propose weekly routine dependency review and monthly grouped nonbreaking maintenance, adjusted by owner.
- Prefer small upgrade PRs; isolate major upgrades and security fixes from unrelated feature work.
- Test build, contracts, relevant integration/security paths and performance impact; verify lockfile and SBOM changes.
- If no fix exists, document affected versions, mitigation, owner-approved time-limited exception and tracking issue; never silently suppress alerts.
- Remove unused packages and re-evaluate duplicates; preserve rollback-compatible release artifacts.

## PR evidence
Include dependency name/version, reason, alternatives, license/security findings, transitive changes, verification and any required approval. Reference the issue rather than maintain a second package inventory; manifests, lockfiles and release SBOMs are authoritative. Tooling is planned until implemented and verified.
