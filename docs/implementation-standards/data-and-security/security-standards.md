---
title: Security Standards
address: standard/implementation/security
type: implementation-standard
owner: agent/security-architect
status: active
tags: [implementation, security-standards, standards]
aliases: [security-standards]
version: 1.1.0
last_updated: 2026-12-03
---

# Security Standards

The [Security Architect](../../software-delivery-governance/roles/security-architect.md) owns security and privacy requirements and independent conformance review. Link each applicable control to its requirement, affected scope, implementation owner and TA verification evidence.

## Required practices

- Apply least privilege to identities, files, processes, services, databases, and network access.
- Validate untrusted input at trust boundaries.
- Encode output for its target context.
- Use approved cryptographic and authentication libraries.
- Do not create custom cryptography.
- Do not load or execute code from unknown origins without an approved isolation boundary.
- Do not use BinaryFormatter or equivalent unsafe binary serialization.
- Do not use .NET Remoting for new implementation.
- Keep secrets outside source control and deployable artifacts.
- Patch supported runtimes and dependencies through governed work.
- Threat-model externally reachable or high-value capabilities.
- Record security exceptions and compensating controls as decisions.
