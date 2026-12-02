---
title: Package and Dependency Management
address: standard/implementation/packages
type: implementation-standard
owner: agent/sa
status: active
tags: [implementation, package-and-dependency-management, standards]
aliases: [package-and-dependency-management]
version: 1.1.0
last_updated: 2026-12-01
---

# Package and Dependency Management

## Rules

- Follow applicable EA technology guidance for technology choices and framework or platform major versions.
- EA guidance does not pin minor or patch versions. Select exact supported package versions through governed implementation work within the approved technology and major-version line.
- Use approved package sources.
- Centralize shared package versions where the repository structure supports it.
- Commit lock or resolved dependency information when reproducibility requires it.
- Minimize direct dependencies.
- Do not add a package for functionality already available through an approved dependency without justification.
- Review license, support, security, transitive dependencies, and maintenance status before adoption.
- Remove unused dependencies.
- Update dependencies through governed work with verification evidence.
- Keep runtime and target-framework compatibility explicit.
- If a dependency introduces a technology not covered by EA guidance, follow the [technology escalation path](../../software-delivery-governance/authority/authority-and-escalation.md) before adoption.
