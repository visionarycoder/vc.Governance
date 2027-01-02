---
address: decision/technology
type: decision
decision-type: technology
title: Technology Decision
aliases: [technology-decision]
tags: [technology-decision, decision, record]
owner: agent/ea
status: proposed
authority: agent/ceo
created: 2026-12-02
approved:
supersedes: []
change-set:
version: 1.2.1
last_updated: 2027-01-02
---

# Technology Decision

> [!IMPORTANT]
> This template records technology selections and constraints owned by the Enterprise Architect (EA). It does not create authority. Decision authority comes from software-delivery governance.
>
> This record is separate from the Solution Architect's architecture decision and System Design. It does not define solution structure, component boundaries, contracts, data flows, or other solution architecture concerns.

## Decision

State the technology choice and its scope precisely. Identify framework, platform, service, or tool selections and approved major versions where applicable.

## Context

Describe the requirement or design need that makes a technology decision necessary. Leave unrelated technology gaps undecided until a decision is needed.

## Authority and Ownership

- **Artifact owner:** `agent/ea`
- **Initial project direction:** `agent/ceo`
- **Decision authority:** Identify CEO direction or EA authority under the approved delegation.
- **Scope:** Enterprise / suite / other:
- **Required reviewers:**

The CEO defines initial technology choices at project start. At development start, before SA System Design begins, ownership passes to the EA. The EA maintains this record and the applicable suite technology guidance. Escalate a new technology need from the SA to the EA; escalate to the CEO when CEO direction is needed or the EA misses the governed response period.

## Inputs

- CEO's initial technology direction:
- Requirement or design need:
- Related guidance:
- Link the supporting evidence.

## Selected Technologies

| Category | Technology or service | Approved major version | Scope | Notes |
|----------|------------------------|------------------------|-------|-------|
| | | | | |

Record framework/runtime major versions and technology selections (for example, hosting platform, configuration service, database, or messaging service). For package dependencies, record only the EA-approved major version.

## Status storage and output

New suites default to local SQLite with asynchronous Markdown views for status, Surface Area and corrective work. Record alternatives per affected record type. Specify whether a searchable text view is required. The SA and AA document integration and field mappings in their respective designs.

| Record type and suite scope | Authoritative store | Human-readable, grep-friendly text view required (yes/no) | Output requirements if yes |
| --- | --- | --- | --- |
| | | | |

See [status records](../../../software-delivery-governance/artifacts/status-records.md).

## Package Version Policy

- **Package manager and policy:** NuGet Central Package Management (CPM), unless this decision records an approved alternative.
- **Approved package majors:** List packages and their approved major versions.
- **Minor and patch versions:** Do not pin them in EA guidance. Use floating versions constrained to the approved major (for example, `7.*`) so restore selects the latest compatible minor and patch release.
- **Exceptions:** Record any constraint and its authority here.

## Alternatives Considered

### Alternative 1

### Alternative 2

## Rationale

Explain why the selected technologies meet the stated requirements and constraints.

## Impact

### Technology Guidance

- [ ] Update enterprise or suite technology guidance.

### Implementation and Verification

- [ ] Identify code, configuration, deployment, and verification artifacts affected by this decision.
- [ ] Confirm code review will validate conformance with these technology decisions.

## Required Changes

- [ ]

## Provenance

- **Requested by:**
- **Recorded by:** `agent/ea`
- **Approved by:**
- **Change Set:**

## Supersedes

- Link the previous decision, if any.

## Related

- [Enterprise Technology Requirements](../../../design/architecture/enterprise-technology-requirements.md)
- [Package and Dependency Management](../../../implementation-standards/verification-and-delivery/package-and-dependency-management.md)
- [Authority and Escalation](../../../software-delivery-governance/authority/authority-and-escalation.md)
- [System Design](../../system-design/system-design.md)
