---
title: Software Delivery Governance
address: governance
owner: agent/pm
version: 0.9.2
last_updated: 2027-01-02
---

# Software Delivery Governance

![Validation CI](https://github.com/visionarycoder/vc.Governance/actions/workflows/software-delivery.yml/badge.svg)

**Current version: 0.9.2** (see [VERSION.md](VERSION.md))

> [!tip] Find a document
> Use the [topic index](docs/index.md) to choose a workflow or the [table of contents](docs/toc.md) to browse every page.

Every change requires [instruction consistency](docs/software-delivery-governance/work/work-acceptance.md#instruction-consistency). Run `python3 tools/check_instructions.py` locally. CI checks the candidate before the full validation job.

Protected delivery requires [duplicate prevention and independent verification](docs/software-delivery-governance/workflows/clone-detection.md) before implementation, at each write and before integration. Qualify the configured harness under [onboarding](docs/ONBOARDING.md#exercise-the-configured-harness).

The [work lifecycle](docs/software-delivery-governance/work/work-lifecycle.md) defines the executable transition table consumed by suite adapters. Rebuild the validator when adopting a changed table and requalify the consuming harness.

For a new or existing suite, follow [framework adoption and upgrade](docs/software-delivery-governance/workflows/framework-adoption.md). Start with [project delivery](docs/software-delivery-governance/workflows/project-delivery.md). Use the [dispatch rules](docs/software-delivery-governance/workflows/project-delivery.md#dispatch-before-implementation) to prepare an independently approved plan after readiness. Follow the initialization, requirements, integration and closure gates. Use the [validator and example records](tools/TOOLS.md#project-delivery) to reconcile an independently approved scope with the delivery evidence.

Choose [guidance, standalone verification, or protected delivery](docs/software-delivery-governance/workflows/framework-adoption.md#select-how-to-use-governance) for the scope you need. A standalone role-skill check uses the citation and the adopted capability map.

## Purpose

The [ownership registry](docs/software-delivery-governance/authority/ownership.md) identifies decision owners. The [Governance Auditor](docs/software-delivery-governance/roles/governance-auditor.md) observes delivery independently. The suite hosts [PM recovery](docs/software-delivery-governance/infrastructure/agent-recovery.md#pm-continuity) and the [release workflow](docs/software-delivery-governance/workflows/release.md).

`vc.Governance` is a documentation-and-tooling repository that defines how software is delivered under the Volatility-Based Decomposition (VBD) method. It is **process-only**: it contains no product code. It specifies who holds authority, how work and artifacts are governed, what standards implementations must meet, and provides tooling that keeps the Markdown knowledge base consistent.

The application suite under development hosts its agents and controls its project records. Each [virtual actor](docs/software-delivery-governance/infrastructure/agent-identity-and-persistence.md) keeps a stable address and durable mailbox while sleeping. The harness wakes eligible workers as capacity allows. Its [Scribe](docs/software-delivery-governance/roles/scribe.md) serializes all Markdown updates and writes to the selected [status record store](docs/software-delivery-governance/artifacts/status-records.md). New suites default to local SQLite for status, Surface Area and corrective work. The Scribe publishes Markdown views asynchronously. The [agent runtime directory](docs/software-delivery-governance/infrastructure/durable-context-and-rehydration.md#agent-runtime-directory) separates portable accepted records from local operational SQLite and supports one logical control plane for multiple humans and platforms.

Check the [Surface Area and justify new code](docs/software-delivery-governance/workflows/implementation.md) before implementation. Follow [IFX reuse escalation](docs/software-delivery-governance/workflows/ifx-reuse-escalation.md) and [technical debt priorities](docs/software-delivery-governance/workflows/clone-detection.md) through independent increment review.

Publish each [component contract](docs/implementation-standards/architecture/contracts-and-public-surface.md#contract-publication-before-service-implementation) before service implementation so consumers can develop in parallel with the provider.

Before suite delivery, apply the [runtime enforcement contract](docs/software-delivery-governance/work/agent-work-procedure.md#runtime-enforcement), adopt the [recovery defaults](docs/software-delivery-governance/infrastructure/agent-recovery.md#recovery-policy) and complete the [qualification exercises](docs/ONBOARDING.md#exercise-the-configured-harness).

## Agent harnesses

| Harness | Entry point |
| --- | --- |
| Codex | [AGENTS.md](AGENTS.md) with a startup hook in [.codex/hooks.json](.codex/hooks.json) |
| Claude Code | [CLAUDE.md](CLAUDE.md) with a startup hook in [.claude/settings.json](.claude/settings.json) |
| GitHub Copilot | [Copilot instructions](.github/copilot-instructions.md) and [startup hook](.github/hooks/entry.json) |
| Gemini CLI | [GEMINI.md](GEMINI.md) with a startup hook in [.gemini/settings.json](.gemini/settings.json) |
| OpenCode | [AGENTS.md](AGENTS.md), loaded natively by OpenCode |

The Codex, Claude Code, Gemini CLI, and GitHub Copilot startup hooks direct agents to the same [.agents/README.md](.agents/README.md) governance entry point. OpenCode reads the root `AGENTS.md` automatically.

## What the repository contains

| Path | Contents |
|------|----------|
| `docs/` | Governance rules, design methods, implementation standards and qualification guides. |
| `docs/software-delivery-governance/` | The governance model: `principles`, `roles` (including the Enterprise Architect technology-stack authority), `authority` (ownership, escalation, role-skill capabilities, councils, subagents/swarms), `artifacts` (lifecycle, decision records, change sets, revisions, provenance), `workflows`, `work`, `messaging`, `infrastructure` (address resolution), and `validation`. Entry point: `software-delivery-governance.md`. |
| `docs/design/architecture/enterprise-technology-requirements.md` | Enterprise technology baseline and stack-selection guidance owned by the EA. |
| `docs/the-method/templates/decision-records/technology-decision.md` | EA-owned technology decision record, separate from SA architecture decisions. |
| `docs/the-method/` | The project-design method: ontology, requirements analysis, decomposition, composition, detailed design, design validation, activities and dependencies, project network, effort estimation, scheduling and risk, and the governance specification. |
| `docs/implementation-standards/` | Engineering standards: `architecture`, `code-quality`, `data-and-security`, `framework-guidance`, `verification-and-delivery`, review `checklists`, and `templates`. Entry point: `implementation-standards.md`. |
| `templates/` | [Decision record starter](templates/decision-records/template.md), [agent context](templates/agent-context/README.md), [LSI manifest](templates/logical-software-integrity/change-set.lsi.json), [role-skill map](templates/authority/role-skill-map.json) and [project delivery](templates/project-delivery/). |
| `scripts/` | Helper scripts, e.g. `new-record.sh`, which scaffolds a record from the template. |
| `vc.Governance.slnx` | Visual Studio solution: opens both tools plus the key docs, scripts and templates as solution items. |
| `tools/` | .NET console tools (`governance-validator`, `link-checker`) aggregated by `GovernanceTools.slnx`; see [tools/TOOLS.md](tools/TOOLS.md). |
| Logical Software Integrity | LSI policy, manifest validator, automated tests, and integration contracts. |
| `logs/gov-actions.jsonl` | Optional, version-controlled append-only log of governance actions. |
| `.github/workflows/software-delivery.yml` | CI that runs the validator and link checker. |
| `docs/ONBOARDING.md` | Setup and contributor workflow guide. |

## Documentation conventions

Every Markdown file must start with YAML front matter containing `title`, `address`, `owner`, `version`, and `last_updated`. The validator checks this recursively across the repository (including this README and the tooling docs), and the link checker verifies that wikilinks resolve. The repository version lives in [VERSION.md](VERSION.md); bump it and `last_updated` when making a release-level change. Validate an LSI manifest with `dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- --integrity <manifest.json>`.

## Prerequisites

- Git
- .NET 11 SDK and .NET 8 runtime ([download](https://dotnet.microsoft.com/download))
- Python 3.10 or later for instruction checks and the four session-start hooks. GitHub Copilot uses `python3` on Unix
- Any terminal able to run `dotnet` (PowerShell, Bash, CMD)

## Quick start

Consuming projects can install the validator as the `vc.Governance.Validator`
.NET tool and invoke `vc-governance-validator`. The [tools guide](tools/TOOLS.md) covers
building the package, installing it, and running each validation mode.

From the repository root:

```bash
python3 tools/check_instructions.py
dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- .
dotnet run --project tools/link-checker/LinkChecker.csproj -- .
```

Success prints:

```
Instruction checks passed for 15 transitions and 68 qualification cases.
All markdown front‑matter validated successfully.
All JSON artifacts validated successfully.
All wikilinks resolved.
```

Failures are written to stderr with the file path and problem. CI runs the same checks on each push.

See the [agent work procedure](docs/software-delivery-governance/work/agent-work-procedure.md) for assignment, execution, recovery, and acceptance.

## Common tasks

- **Validate an LSI manifest:** use the `--integrity` command above; see [Logical Software Integrity](docs/software-delivery-governance/validation/logical-software-integrity.md).
- **Add a decision record:** follow the [decision record procedure](docs/ONBOARDING.md#adding-a-new-decision-record).
- **Log a governance action:** append a JSON line to `logs/gov-actions.jsonl`.
- **Add or change a document:** update the [front matter](docs/implementation-standards/verification-and-delivery/documentation-standards.md#markdown-and-front-matter) and [table of contents](docs/toc.md), check the topic index and run the quick start checks.

## Where to start reading

1. [ONBOARDING.md](docs/ONBOARDING.md) – setup and workflow.
2. [software-delivery-governance/software-delivery-governance.md](docs/software-delivery-governance/software-delivery-governance.md) – the governance model.
3. [The Method](docs/the-method/the-method.md) – the design method.
4. [implementation-standards/implementation-standards.md](docs/implementation-standards/implementation-standards.md) – engineering standards.
