---
title: Enterprise Technology Requirements
address: design/architecture/enterprise-technology-requirements
type: design
owner: agent/ea
status: active
tags: [enterprise-technology-requirements, architecture, design, technology-stack]
aliases: [enterprise-technology-requirements]
version: 1.2.1
last_updated: 2026-12-02
---

# Enterprise Technology Requirements

At project start, the CEO selects the initial technology choices and framework or platform major versions needed for the suite. The published baseline below is reference guidance for that discussion, not a substitute for the CEO's project-specific direction. When development starts, ownership of the approved project technology requirements passes to the EA, who records and maintains the suite guidance. Categories with no current decision need may remain undecided.

## Published enterprise technology baseline

| Category | Technology choice |
|----------|-------------------|
| .NET runtime | .NET 11 (LTS); the CEO confirms the major runtime version for each project |
| Observability | OpenTelemetry SDK |
| Tracing exporter | OTLP over HTTP |
| Logging | Microsoft.Extensions.Logging (built-in) |
| Message bus | Azure Service Bus |
| Secrets management | Azure Key Vault |
| Configuration | Microsoft.Extensions.Configuration with JSON and environment variables |
| Data storage | SQLite (single-file) |
| Containerization | Docker with Linux containers |

Package versions for these technologies are not pinned in this baseline. NuGet package versions are managed through Central Package Management and use the latest compatible stable release when package work is performed. A service such as Azure App Configuration is a technology selection; it is not implied by the generic configuration entry above. The CEO may select it for a project when a requirement makes the choice necessary.

## Technology gaps and decisions

- Do not fill every possible technology gap at project start. The CEO may defer categories that no current requirement or design needs.
- Once development starts, the EA owns the technology requirements and maintains the technology guidance selected by the CEO.
- If a new technology becomes necessary, the SA escalates the need to the EA. The EA resolves it within delegated authority or requests CEO direction through the standard escalation path. If the EA does not respond within the governed response period, escalate to the CEO.
- Record the decision and its scope using the governed decision-record process, then update this baseline or the applicable suite-specific guidance.
- Record technology choices and relevant framework or platform major versions here. Do not define minor or patch package versions.
- Use NuGet Central Package Management. Select the latest compatible stable version when package work is performed and pin that exact version centrally; do not use floating versions.

This document is the source of truth for the published enterprise baseline. Project technology decisions are recorded in applicable suite guidance after the initial CEO direction.
