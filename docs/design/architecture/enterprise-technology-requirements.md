---
title: Enterprise Technology Requirements
address: design/architecture/enterprise-technology-requirements
type: design
owner: agent/ea
status: active
tags: [enterprise-technology-requirements, architecture, design, technology-stack]
aliases: [enterprise-technology-requirements]
version: 1.3.0
last_updated: 2026-12-03
---

# Enterprise Technology Requirements

At project start, the CEO selects the initial technology choices and framework or platform major versions needed for the suite. The published baseline below is reference guidance for that discussion, not a substitute for the CEO's project-specific direction. When development starts, before the SA begins System Design, ownership of the approved project technology requirements passes to the EA, who records and maintains the suite guidance. Categories with no current decision need may remain undecided.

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

The application data storage choice applies separately from [delivery status records](../../software-delivery-governance/artifacts/status-records.md). Status uses Markdown until a scoped EA decision selects another store.

## Technology gaps and decisions

- Do not fill every possible technology gap at project start. The CEO may defer categories that no current requirement or design needs.
- Once development starts, before SA System Design begins, the EA owns the technology requirements and maintains the technology guidance selected by the CEO.
- If a new technology becomes necessary, the SA escalates the need to the EA. For a blocking technology decision, the EA's response target is one hour. The PM reminds the EA at 30 minutes; if there is no response within one hour, escalate to the CEO. A response that identifies work in progress or a need for CEO direction counts as a response; the PM tracks the decision to resolution under the standard escalation path.
- Record suite-level technology selections in the EA-owned [technology decision record](../../the-method/templates/decision-records/technology-decision.md). This record is separate from the SA's architecture decisions and System Design; it captures technology choices and constraints, not solution architecture.
- The EA pins package major versions in technology guidance. Do not pin minor or patch versions there.
- Use NuGet Central Package Management. For each package, use a floating version constrained to the EA-approved major (for example, `7.*`) so NuGet selects the latest compatible minor and patch version.

This document is the source of truth for the published enterprise baseline. Project technology decisions are recorded in applicable suite guidance after the initial CEO direction.
