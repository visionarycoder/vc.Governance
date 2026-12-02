---
title: Enterprise Technology Requirements
address: design/architecture/enterprise-technology-requirements
type: design
owner: agent/ea
status: active
tags: [enterprise-technology-requirements, architecture, design, technology-stack]
aliases: [enterprise-technology-requirements]
version: 1.2.2
last_updated: 2026-12-02
---

# Enterprise Technology Requirements

At project start, the CEO selects the initial technology choices and framework or platform major versions needed for the suite. The published baseline below is reference guidance for that discussion, not a substitute for the CEO's project-specific direction. When development starts, ownership of the approved project technology requirements passes to the EA, who records and maintains the suite guidance. Categories with no current decision need may remain undecided.

## Published enterprise technology baseline

| Category | Technology choice | EA-approved major version |
|----------|-------------------|---------------------------|
| .NET runtime | .NET 11 (LTS) | .NET 11 |
| Observability | OpenTelemetry SDK | 1.x |
| Tracing exporter | OTLP over HTTP | 0.x |
| Logging | Microsoft.Extensions.Logging (built-in) | 7.x |
| Message bus | Azure Service Bus | 7.x |
| Secrets management | Azure Key Vault | 4.x |
| Configuration | Microsoft.Extensions.Configuration with JSON and environment variables | 7.x |
| Data storage | SQLite (single-file) | 3.x |
| Containerization | Docker with Linux containers | 24.x |

The table records technology choices and package major versions only. At project start, the CEO confirms the applicable technology choices and major versions; the EA records them in suite guidance. A service such as Azure App Configuration is a technology selection and is not implied by the generic configuration entry above. If selected, its package major version is recorded by the EA.

## Technology gaps and decisions

- Do not fill every possible technology gap at project start. The CEO may defer categories that no current requirement or design needs.
- Once development starts, the EA owns the technology requirements and maintains the technology guidance selected by the CEO.
- If a new technology becomes necessary, the SA escalates the need to the EA. The EA updates the technology guidance or requests CEO direction through the standard escalation path. If the EA does not respond within the governed response period, escalate to the CEO.
- Record the decision and its scope using the governed decision-record process, then update this baseline or the applicable suite-specific guidance.
- The EA pins package major versions in technology guidance. Do not pin minor or patch versions there.
- Use NuGet Central Package Management. For each package, use a floating version constrained to the EA-approved major (for example, `7.*`) so NuGet selects the latest compatible minor and patch version.

This document is the source of truth for the published enterprise baseline. Project technology decisions are recorded in applicable suite guidance after the initial CEO direction.
