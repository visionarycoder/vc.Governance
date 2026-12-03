---
title: Configuration and Secrets
address: standard/implementation/configuration-secrets
type: implementation-standard
owner: agent/sa
status: active
tags: [configuration-and-secrets, implementation, standards]
aliases: [configuration-and-secrets]
version: 1.1.0
last_updated: 2026-12-03
---

# Configuration and Secrets

The Security Architect sets protection and rotation requirements. The DevOps Architect owns provisioning procedures and the DevOps Developer executes authorized rotations. The AA owns component configuration design. Register the owner of each managed configuration artifact.

## Rules

- Separate configuration from code.
- Bind configuration to validated option types at startup.
- Fail startup when required configuration is missing or invalid.
- Use environment-appropriate secret stores.
- Never commit secrets, tokens, private keys, or production connection strings.
- Do not log secrets or complete sensitive configuration objects.
- Define ownership and rotation expectations for every secret.
- Keep environment-specific values out of shared source artifacts.
