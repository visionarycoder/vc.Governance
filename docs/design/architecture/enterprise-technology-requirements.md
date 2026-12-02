---
title: Enterprise Technology Requirements
address: design/architecture/enterprise-technology-requirements
type: design
owner: agent/ea
status: active
tags: [enterprise-technology-requirements, architecture, design, technology-stack]
aliases: [enterprise-technology-requirements]
version: 1.1.0
last_updated: 2026-12-01
---

# Enterprise Technology Requirements

The EA owns this technology guidance for application suites. The listed choices are the current approved baseline; suite-specific selections or exceptions are recorded when the CEO provides direction. This document records technology choices and major-version guidance. It does not define minor or patch versions.

## Approved technology baseline

| Category | Technology choice | Major-version guidance |
|----------|-------------------|------------------------|
| .NET runtime | .NET 11 (LTS) | .NET 11 |
| Observability | OpenTelemetry SDK | Major 1 |
| Tracing exporter | OTLP over HTTP | Protocol choice; package version is not specified here |
| Logging | Microsoft.Extensions.Logging (built-in) | Framework-aligned |
| Message bus | Azure Service Bus (`Azure.Messaging.ServiceBus`) | Client major 7 |
| Secrets management | Azure Key Vault | Client major 4 |
| Configuration | Microsoft.Extensions.Configuration with JSON and environment variables | Client major 7 |
| Data storage | SQLite (single-file) | Major 3 |
| Containerization | Docker with Linux containers | Major 24 |

A service such as Azure App Configuration is a technology selection. It is not implied by the generic configuration entry above; record it only if a suite requirement makes the choice necessary and the CEO provides direction.

## Technology gaps and decisions

- Do not fill every possible technology gap in advance. Mark a choice as undecided until an actual requirement, System Design, Detailed Design, or implementation needs it.
- When the choice becomes necessary, the EA asks the CEO for direction before the affected design or implementation proceeds. Unrelated work may continue.
- Record the decision and its scope using the governed decision-record process, then update this baseline or the applicable suite-specific guidance.
- Record only technology choices and relevant framework or platform major versions here. Do not specify minor or patch versions, package lock data, or exact dependency versions.
- SA, AA, and DA follow the recorded guidance. Select exact supported package versions through normal package and dependency management within the approved choice and major-version line.
- Propose a new technology or replacement through the EA and CEO decision path. Do not treat an unrecorded proposal as approved guidance.

This document is the source of truth for the approved technology baseline. It does not require a decision for categories a suite does not need.
