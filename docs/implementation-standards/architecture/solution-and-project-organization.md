---
title: Solution and Project Organization
address: standard/implementation/solution-organization
type: implementation-standard
owner: agent/sa
status: active
tags: [implementation, solution-and-project-organization, standards]
aliases: [solution-and-project-organization]
version: 1.5.0
last_updated: 2027-01-01
---

# Solution and Project Organization

## Rules

- A solution groups related projects.
- A project is a build unit and normally produces one assembly.
- Add a project only for a concrete boundary, deployment, dependency, reuse, test, or ownership reason.
- Organize namespaces by feature or governed component, not by technical type collections.
- Use the exact project RootNamespace followed by the case-sensitive directory segments below the project. When moving a file, update its namespace, imports, qualified references, generators and metadata lookups in the same change. Start owned namespaces with `vc.`. Use one file-scoped namespace and one top-level type per C# file. Nested declarations stay with their owner. Name the file after the type, ignoring generic parameters when it is the only type of that name in its namespace. If different arities coexist, keep the non-generic name and suffix each generic filename. Use `Identity.cs` and `IdentityOfT.cs` for `Identity` and `Identity<T>`. For multiple parameters use their declared names joined by `And`, as in `QuerySpecOfTAndTResult.cs`. Re-evaluate siblings on addition or removal. Only actual partial declarations may use a descriptive suffix such as `Identity.Serialization.cs`. Keep a primary file for the type. Compiler-generated sources and pure top-level executable statements are exempt. Files that contain only global imports or assembly attributes declare no type. Run `pwsh -NoProfile -File tools/Test-CSharpLayout.ps1` from the repository root before submitting changes.
- Organize production files by the capability that owns their behavior. Place value objects and extension methods with that capability. Keep public business contracts under their owning component. Keep technical foundations within the capabilities that own them. Use `Internal` for private implementation details and `Interceptors` for interception boundaries. Interceptors consume capability contracts. Keep provider SDKs in their implementations and keep values independent of I/O. Use one canonical representation per concept and distinguish different behaviors by name. Avoid catch-all folders named `Primitives`, `Helpers`, `Utilities`, `Providers`, `Extensions` or `Abstractions`. Test fixture groupings and compiler tooling with dedicated roles are separate from runtime layout. Update references, registration, converters, generators, tests and documentation with each move.
- Keep production, unit-test, integration-test, benchmark, and tooling projects separate when their dependencies or lifecycle differ.
- Project references must follow the approved dependency direction and the closed call hierarchy defined in architecture-and-vbd-boundaries.

Implement and publish each [contract project before its service](contracts-and-public-surface.md#contract-publication-before-service-implementation). Let authorized consumers depend on the published contract while the service is in development.

## Default .NET application suite

For new .NET suites, use a root `<SuiteName>.slnx` with solution folders matching the physical paths below. Record exceptions in the SA's System Design. Preserve existing suite layouts unless a migration is approved.

- `docs/docs.csproj` groups suite documentation.
- `src/client/<client-type>/<technology>/` holds each client project. See [Client projects](#client-projects).
- `src/component/{access,engine,manager}` holds capability projects.
- `src/hosting` holds hosts and `src/ifx` holds suite-local [domain-neutral infrastructure](architecture-and-vbd-boundaries.md#ifx-scope).
- `tests/unit/{client,component,hosting,ifx}` and `tests/integration` separate test scopes.

The PM sequences initialization before concurrent project additions. Route shared solution edits through one assigned writer, by default the suite [Scribe](../../software-delivery-governance/roles/scribe.md), using the existing revision and receipt procedure. Use the [vc.Agentic initializer](https://github.com/visionarycoder/vc.Agentic/tree/main/.agents/skills/vbd-solution-initialization). Keep empty directories in Git with a folder-relative placeholder referenced from the solution root. Remove the empty placeholder and its solution entry when the folder gains content. Never replace existing projects on rerun.

### Client projects

For new clients, use separate lowercase directories for the client type and the implementation technology. Mirror both directories in the solution. Initialize the default `desktop` and `web` categories without selecting a technology. Create the technology directory when adding the project.

| Project | Physical directory and solution folder |
| --- | --- |
| `Client.Desktop.Maui.csproj` | `src/client/desktop/maui/` |
| `Client.Desktop.Wpf.csproj` | `src/client/desktop/wpf/` |
| `Client.Web.Blazor.csproj` | `src/client/web/blazor/` |

Use `Client.<ClientType>.<Technology>` for the .NET project name. A flat `desktop.maui` folder or a project directly in `desktop/` omits a required level. Keep the product executable name independent of the project name. For example, set `<AssemblyName>example</AssemblyName>` for `example.exe` on Windows. Verify the effective root namespace and output after the build.

When adding or moving a client, check the physical path, solution folder, project references, host registration and launch instructions. Preserve approved existing layouts until the suite approves a migration.

### Decision ownership

- The CEO provides initial product and technology direction. The [PO](../../software-delivery-governance/roles/product-owner.md) owns feature requirements, use cases and user input documentation when development starts, reviews feature coverage and owns product acceptance. The EA owns top-level technology decisions after handoff and reviews conformance.
- The SA owns the suite structure. The AA defines component projects in detailed design. Developers implement the approved design.
- The [TA](../../software-delivery-governance/roles/test-architect.md) independently owns test requirements, coverage, test harnesses and verification design and accepts test evidence. The SA reviews verification design for conformance and the Test Developer implements the approved tests and test harnesses. Shared resources follow the [environment ownership rules](../../software-delivery-governance/authority/ownership.md#resolving-instructions). Creating test folders grants no approval.

## Suggested project roles

```text
Suite.<OwningComponent>.Contract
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
