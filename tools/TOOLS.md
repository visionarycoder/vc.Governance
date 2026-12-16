---
title: Governance Tools Repository
address: governance/tools
owner: agent/pm
version: 1.9.1
last_updated: 2026-12-16
---

# Governance Tools Repository

This repository contains the command‑line tools used by the **vc.Governance** platform.  The .NET tools share `GovernanceTools.slnx`. Run `python3 tools/check_instructions.py` from the repository root to check ownership handoffs, lifecycle transitions, qualification numbering, release versions and local document targets. Review wording changes against the owning rule when a check fails.

---

## The tools at a glance

| Tool | Project | What it checks |
|------|---------|----------------|
| Governance validator | `governance-validator/GovernanceValidator.csproj` | Every `*.md` file (recursive, including `README.md`, `docs/`, `.agents/`) starts with a YAML front‑matter block containing `title`, `address`, `owner`, `version`, and `last_updated`; a suite root (one carrying `framework-lock.json`) additionally requires `status` and `tags`. Also checks that every `*.json` and `*.jsonl` file under the scanned root is well‑formed JSON (each line, for JSONL), excluding build output. The LSI command validates its required fields and cross-field integrity rules. |
| LSI manifest validation | `governance-validator/GovernanceValidator.csproj -- --integrity <manifest.json>` | Checks bidirectional requirement links, independent verification, exact revision/hash evidence, syndrome state, correction bounds, and checkpoint freshness. |
| Role-skill capability | `governance-validator/GovernanceValidator.csproj -- --capability <work-item.json> --map <role-skill-map.json>` | Resolves the work item's role to a role kind and fails when a cited skill is outside the role's baseline-plus-grants allow-list in the capability map. |
| Link checker | `link-checker/LinkChecker.csproj` | Every double‑bracket wikilink resolves to a Markdown file with that name (file name without `.md`, any folder). Regular `[text](path)` links are not checked. |

Both tools accept a root folder to scan, defaulting to the current directory.
Validation returns exit code `0` on success or `1` when a check fails. Incorrect
argument counts for integrity and delivery checks return `2`.

## Install the validator tool

Governance Validator is packaged as `vc.Governance.Validator`. Its command is
`vc-governance-validator` and it requires the .NET 8 runtime. Match the package
version to [VERSION.md](../VERSION.md) at the exact Governance revision adopted
by the consuming project. This applies to development baselines and historical
releases.

Build the package from a Governance checkout at that revision, or extract the
`governance-validator-tool` artifact from the matching successful CI run.

```bash
dotnet pack tools/governance-validator/GovernanceValidator.csproj --configuration Release --output artifacts/tools
```

From the consuming repository root, create the tool manifest once if the
repository needs one. Install the package from the directory containing the
`.nupkg`. Replace the feed path and version with the actual package directory
and the adopted package version.

```bash
dotnet new tool-manifest
dotnet tool install vc.Governance.Validator --version '<adopted-version>' --add-source '<local-feed-directory>'
dotnet tool run vc-governance-validator -- --help
```

Commit the tool manifest so developers and CI can restore the same version
with `dotnet tool restore --add-source '<local-feed-directory>'`.

## Run the installed validator

Use the directory that contains the tool manifest or one of its descendants.
Put validator arguments after the `--` separator. Replace the example paths with
the consuming project's files.

```bash
dotnet tool run vc-governance-validator -- .
dotnet tool run vc-governance-validator -- --integrity path/to/change-set.lsi.json
dotnet tool run vc-governance-validator -- --delivery closed path/to/scope.json path/to/delivery.json
dotnet tool run vc-governance-validator -- --capability path/to/work-item.json --map templates/authority/role-skill-map.json
```

The installed command validates the same records as the source build. Protected
suite deployments select their executable through the adopted framework
installation.

## Run from source

Run from the **repository root** (not from `tools/`):

```bash
dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- .
dotnet run --project tools/link-checker/LinkChecker.csproj -- .
dotnet build tools/GovernanceTools.slnx --configuration Release
dotnet run --project tools/governance-validator/tests/IntegrityValidatorTests.csproj --configuration Release

dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- --integrity path/to/change-set.lsi.json
```

Success output:

```
All markdown front‑matter validated successfully.
All JSON artifacts validated successfully.
All wikilinks resolved.
```

To scan only part of the repo, pass a different root, e.g. `-- docs/the-method`. Note that wikilinks are then resolved only against files under that root.

### Typical failures and fixes

| Message | Fix |
|---------|-----|
| `missing front‑matter delimiter` | The file must begin with `---`, the YAML block, then a closing `---`. |
| `invalid JSON` | Fix the syntax in the named template file (line number shown for JSONL). |
| `missing required key 'owner'` | Add the key to the front matter (all five keys are required). |
| `broken link` followed by the target | Create a Markdown file with the linked name, or correct the link text. |

### LSI test suite

The dependency-free C# test runner invokes the validator against valid and invalid manifests. Build the tools solution first. Governance CI is self-contained and does not require a sibling application checkout.

## Project delivery

Run the [project delivery workflow](../docs/software-delivery-governance/workflows/project-delivery.md) at the transition being requested. The protected caller selects the gate. This example uses the [approved inventory](../templates/project-delivery/scope.json) and the [delivery record](../templates/project-delivery/delivery.json).

```bash
dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- --delivery closed templates/project-delivery/scope.json templates/project-delivery/delivery.json
```

| Gate | Required evidence, cumulative |
| --- | --- |
| `ready` | Both schema versions are 1. Supply suite ID and CEO launch reference in the baseline. The record binds the exact baseline bytes by lowercase SHA-256, matches the suite and launch, names startup receipts and has an empty blocking holds list. |
| `design` | Supply a current scope with `ontologyDomains` on each required outcome. Each `ontologies` item names a standalone artifact path, covered `ontologyDomains`, `version`, lowercase `sha256` of the bytes and the Scribe `publication` ID. The validator reads the Markdown and checks the exact scope, version, approval status, noun and verb entries and digests. |
| `planned` | Include all eleven review decisions, the approved designs, schedule, first required use case ID and one plan per required outcome. Terminology is mandatory. Record each used ontology address in `ontologyEntries` with its `revision` and `sha256`. |
| `integrated` | Supply the candidate and one real run per required outcome. Match requirement and interaction revisions. Supply distinct passing receipts for success, failure and recovery against the same candidate. |
| `closed` | Require the full project inventory. Match accepted feature keys (`application/feature`) and application IDs exactly. Record current release, support, reconciliation, audit and PM closure evidence. |

Pass the suite root as the final argument when the protected scope file is stored outside the suite. With no root argument, resolve artifacts relative to the scope file directory. Use unique object keys and stable IDs. Application and feature IDs exclude slashes. References use `address@positiveRevision` and resolve to immutable suite records. The protected harness authenticates the PO approval and Scribe publication for each artifact. A reference may identify a frozen inventory of multiple builds or interactions. The candidate identifies the exact build set across applications. Record scenario receipts separately even when a single test run produces them. Use a new approved scope digest when discovery expands the launch inventory. Archive the earlier record and reconcile retained evidence against the new baseline.

Exit 0 means the supplied structure passed. Exit 1 indicates a failed check and exit 2 indicates incorrect argument count. The examples contain illustrative references. The consuming harness must independently retrieve the authorized scope, verify decisions, identities, candidate digests, receipts and holds against their sources, and enforce [LSI](../docs/software-delivery-governance/validation/logical-software-integrity.md). Never let a producer select a weaker gate or supply its own authoritative inventory. Check proposed decisions before the Scribe commits the transition and verify the resulting receipt before enabling dependent work. Reconcile uncertain writes before retry.

## Role-skill capability

The [role-skill capability map](../templates/authority/role-skill-map.json) is the authoritative allow-list of Agentic skills each role may invoke, documented in [role-skill-capabilities.md](../docs/software-delivery-governance/authority/role-skill-capabilities.md). A dispatched work item cites its role address and every skill the work invokes, in the shape of the [work-item example](../templates/authority/work-item.example.json). The map denies by default: a role may invoke the baseline skills plus its granted skills, and every other skill is denied.

```bash
dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- --capability templates/authority/work-item.example.json --map templates/authority/role-skill-map.json
```

Exit 0 means every cited skill is allowed. Exit 1 names the first citation outside the allow-list. Exit 2 means incorrect argument count.

`tools/check_role_skills.py` keeps the map consistent with the role documents and the Agentic skill catalog; it runs in CI and skips the catalog-existence pass when the Agentic checkout is absent (pass `--catalog` to enforce it). `tools/check_suite_rules.py --suite <suite-root>` applies the mechanically decidable suite-side rules — published PO-owned ontology, `vc.Ifx` references for `src/ifx/` projects, Access store ownership — to a consuming suite.

## When to run them

- Before every commit that adds or edits Markdown (new docs, decision records, version bumps).
- Automatically in CI: `.github/workflows/software-delivery.yml` runs the tool build, LSI tests, governance validation, and link check on every push and pull request.
- AI agents are instructed to run both before finishing (see `AGENTS.md` and `CLAUDE.md`).

### Requirements

The SDK is pinned in `tools/global.json` (.NET 11 SDK, roll‑forward to the latest minor); the tools target `net8.0`. The validator restores `YamlDotNet` from NuGet on first run.

---

## Repository layout

```
tools/
├─ governance-validator/      # "GovernanceValidator" console app
│   ├─ GovernanceValidator.csproj
│   └─ Program.cs
├─ link-checker/             # "LinkChecker" console app
│   ├─ LinkChecker.csproj
│   └─ Program.cs
├─ GovernanceTools.slnx      # Solution file that aggregates the two projects
└─ TOOLS.md                  # (this file)
```

Each subdirectory name matches the project name (kebab‑case) and contains the standard .NET project layout (`bin/`, `obj/`, `*.csproj`, `Program.cs`).

---

## Adding a new tool

1. **Create a sub‑directory** named in kebab‑case that reflects the tool’s purpose, e.g. `my‑awesome‑tool`.
2. **Initialize a .NET console project** inside that folder:
   ```bash
   cd my-awesome-tool
   dotnet new console -n MyAwesomeTool
   ```
   This creates `MyAwesomeTool.csproj` and a basic `Program.cs`.
3. **Rename the project file** to match the folder name (optional but recommended):
   ```bash
   mv MyAwesomeTool.csproj my-awesome-tool.csproj
   ```
4. **Add any NuGet packages** the tool needs, e.g. `dotnet add package YamlDotNet`.
5. **Add the project to the solution** so it is built with the others:
   ```bash
   cd ..   # back to the tools root
   dotnet slnx add my-awesome-tool/my-awesome-tool.csproj
   ```
   The command updates `GovernanceTools.slnx` with a new `<Project Path="my-awesome-tool/my-awesome-tool.csproj" />` entry.
6. **Commit the new folder** and the updated `GovernanceTools.slnx`.

---

## Building all tools

From the `tools` root run:
```bash
dotnet build GovernanceTools.slnx -c Release
```
All projects defined in the solution are compiled and their binaries appear under each project's `bin/Release/net8.0/` folder.

---

## Running a tool

Besides `dotnet run` (see Quick usage), you can invoke the built binaries directly, passing the root folder to scan:
```bash
./governance-validator/bin/Release/net8.0/GovernanceValidator ..
./link-checker/bin/Release/net8.0/LinkChecker ..
```
(Paths are relative to `tools/`; on Windows use `GovernanceValidator.exe` and backslashes.)

---

## Why the split‑by‑project layout?

* **Isolation** – each tool has its own dependencies and build output, preventing version clashes.
* **Extensibility** – new tools can be added without modifying existing code.
* **Solution‑wide tooling** – the single `.slnx` file lets CI pipelines build, test, and package all tools together.

---

## FAQ

*Q*: Do I need to rename the namespace inside the source files?
*A*: It is recommended but not required.  Follow the pattern used in the existing projects (`RootNamespace` matches the project name).

*Q*: How do I reference a tool from another project?
*A*: Add a project reference (`dotnet add <other>.csproj reference <tool>/my‑tool.csproj`) or invoke the compiled binary directly.

---

**Maintainer tip** – keep `GovernanceTools.slnx` under version control; it is the single source of truth for which tools belong to the repository.
