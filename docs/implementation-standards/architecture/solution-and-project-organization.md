---
title: Solution and Project Organization
address: standard/implementation/solution-organization
type: implementation-standard
owner: agent/sa
status: active
tags: [implementation, solution-and-project-organization, standards]
aliases: [solution-and-project-organization]
version: 1.4.1
last_updated: 2026-12-04
---

# Solution and Project Organization

## Rules

- A solution groups related projects.
- A project is a build unit and normally produces one assembly.
- Add a project only for a concrete boundary, deployment, dependency, reuse, test, or ownership reason.
- Organize namespaces by feature or governed component, not by technical type collections.
- Match namespace and folder structure unless a documented constraint prevents it.
- Keep production, unit-test, integration-test, benchmark, and tooling projects separate when their dependencies or lifecycle differ.
- Project references must follow the approved dependency direction and the closed call hierarchy defined in architecture-and-vbd-boundaries.

Implement and publish each [contract project before its service](contracts-and-public-surface.md#contract-publication-before-service-implementation). Let authorized consumers depend on the published contract while the service is in development.

## Default .NET application suite

For new .NET suites, use a root `<SuiteName>.slnx` with solution folders matching the physical paths below. Record exceptions in the SA's System Design. Preserve existing suite layouts unless a migration is approved.

- `docs/docs.csproj` groups suite documentation.
- `src/client/{desktop,web}` holds clients.
- `src/component/{access,engine,manager}` holds capability projects.
- `src/hosting` holds hosts and `src/ifx` holds suite-local shared infrastructure.
- `tests/unit/{client,component,hosting,ifx}` and `tests/integration` separate test scopes.

The PM sequences initialization before concurrent project additions. Route shared solution edits through one assigned writer, by default the suite [Scribe](../../software-delivery-governance/roles/scribe.md), using the existing revision and receipt procedure. Use the [vc.Agentic initializer](https://github.com/visionarycoder/vc.Agentic/tree/main/.agents/skills/vbd-solution-initialization). Keep empty directories in Git with a folder-relative placeholder referenced from the solution root. Remove the empty placeholder and its solution entry when the folder gains content. Never replace existing projects on rerun.

### Decision ownership

- The CEO provides initial product and technology direction. The [PO](../../software-delivery-governance/roles/product-owner.md) owns feature requirements, use cases and user input documentation when development starts, reviews feature coverage and owns product acceptance. The EA owns top-level technology decisions after handoff and reviews conformance.
- The SA owns the suite structure. The AA defines component projects in detailed design. Developers implement the approved design.
- The [TA](../../software-delivery-governance/roles/test-architect.md) independently owns test requirements, coverage, test harnesses and verification design and accepts test evidence. The SA reviews verification design for conformance and the Test Developer implements the approved tests and test harnesses. Shared resources follow the [environment ownership rules](../../software-delivery-governance/authority/ownership.md#resolving-instructions). Creating test folders grants no approval.

## Suggested project roles

```text
Suite.Component.Contracts
Suite.Component.Manager
Suite.Component.Engine
Suite.Component.Access
Suite.Component.Client
Suite.Component.IFX
Suite.Util.<Capability>
Suite.Component.UnitTests
Suite.Component.IntegrationTests
Suite.Component.Benchmarks
```

Use only the project roles required by the approved design.

Util projects are closed entry libraries: other components reference only the entry project. A Util may hide a complete VBD stack behind that entry library, but the hidden stack is an implementation detail of the Util.
