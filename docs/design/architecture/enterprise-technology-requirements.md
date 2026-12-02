---
title: Enterprise Technology Requirements
address: design/architecture/enterprise-technology-requirements
type: design
owner: agent/ea
status: active
tags: [enterprise-technology-requirements, architecture, design, technology-stack]
aliases: [enterprise-technology-requirements]
version: 1.2.0
last_updated: 2026-12-02
---

# Enterprise Technology Requirements

At project start, the CEO selects the initial technology choices and framework or platform major versions needed for the suite. The published baseline below is reference guidance for that discussion, not a substitute for the CEO's project-specific direction. When development starts, ownership of the approved project technology requirements passes to the EA, who records and maintains the suite guidance. Categories with no current decision need may remain undecided.

## Published enterprise technology baseline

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

A service such as Azure App Configuration is a technology selection. It is not implied by the generic configuration entry above; the CEO may select it for a project when a requirement makes the choice necessary.

## Technology gaps and decisions

- Do not fill every possible technology gap at project start. The CEO may defer categories that no current requirement or design needs.
- Once development starts, the EA owns the technology requirements and maintains the technology guidance selected by the CEO.
- If a new technology becomes necessary, the SA escalates the need to the EA. The EA resolves it within delegated authority or requests CEO direction through the standard escalation path. If the EA does not respond within the governed response period, escalate to the CEO.
- Record the decision and its scope using the governed decision-record process, then update this baseline or the applicable suite-specific guidance.
- Record technology choices and relevant framework or platform major versions here. Do not define minor or patch package versions.
- Use NuGet Central Package Management. Select the latest compatible stable version when package work is performed and pin that exact version centrally; do not use floating versions.

This document is the source of truth for the published enterprise baseline. Project technology decisions are recorded in applicable suite guidance after the initial CEO direction.
