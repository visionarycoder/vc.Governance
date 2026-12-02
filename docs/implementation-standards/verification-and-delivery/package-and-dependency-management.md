---
title: Package and Dependency Management
address: standard/implementation/packages
type: implementation-standard
owner: agent/sa
status: active
tags: [implementation, package-and-dependency-management, standards]
aliases: [package-and-dependency-management]
version: 1.3.0
last_updated: 2026-12-02
---

# Package and Dependency Management

## Rules

- Follow applicable EA technology guidance for technology choices and package major versions.
- Use NuGet Central Package Management (CPM) for package version declarations. Centralize package versions in `Directory.Packages.props`; omit `Version` from project `PackageReference` items.
- Enable `CentralPackageFloatingVersionsEnabled` in the central props file so package versions can float within their EA-approved major.
- Use a floating version such as `7.*` for a package approved at major version 7. NuGet resolves the latest compatible minor and patch release within that major.
- Commit lock files and use locked-mode restore in CI when reproducible builds are required. Refresh the lock file through governed package update work to move to the latest compatible release.
- Use approved package sources.
- Minimize direct dependencies.
- Do not add a package for functionality already available through an approved dependency without justification.
- Review license, support, security, transitive dependencies, and maintenance status before adoption.
- Remove unused dependencies.
- Update dependencies through governed work with verification evidence.
- Keep runtime and target-framework compatibility explicit.
- If a dependency introduces a technology not covered by EA guidance, follow the [technology escalation path](../../software-delivery-governance/authority/authority-and-escalation.md) before adoption.
