---
title: VERSION
address: governance/version
owner: agent/pm
version: 0.9.2
last_updated: 2027-01-02
---

# VERSION

0.9.2
This is the version of the **vc.Governance** repository: the software delivery governance framework, the method documents, the implementation standards, and the validation tooling. It is the value shown in the [README](README.md).

## Versioning rules

- The version follows `MAJOR.MINOR.PATCH`.
- **MAJOR** – a change to governance authority, roles, or artifact ownership that alters how existing work is governed.
- **MINOR** – new or restructured framework content, standards, or tooling capability (for example moving content under `docs/` or adding agent entry points).
- **PATCH** – corrections, clarifications, and link or formatting fixes.
- When the version changes, update this file, the `version` and `last_updated` front matter of `README.md`, and any document whose content changed. Set the Governance Validator tool's `PackageVersion` to the same version in `tools/governance-validator/GovernanceValidator.csproj`.

The 0.4.0 development baseline continues the governance rules, evidence schemas and qualification cases from 2.18.9. Resolve applicable rules from the adopted revision. Existing suites follow the [onboarding migration](docs/ONBOARDING.md#start-a-consuming-project) when adopting a new baseline.

## Change history

| Version | Date | Summary |
|---------|------|---------|
| 0.9.2 | 2027-01-02 | Linked the documentation index, table of contents and topic guides. Corrected template metadata, setup instructions and validator examples. |
| 0.9.1 | 2026-12-29 | Updated the validator to YamlDotNet 18.1.2 for GHSA-r5w3-c3gf-w53h. Included the MIT notice in the validator package and build output. |
| 0.9.0 | 2026-12-29 | Added mandatory duplicate prevention, architectural dispositions, write controls and independent verification for protected delivery. Added qualification cases Q55 through Q68. |
| 0.8.1 | 2026-12-29 | Applied the same YamlDotNet security fix to the Framework maintenance baseline. |
| 0.8.0 | 2026-12-15 | Added GitHub Copilot startup support and aligned the Claude Code and Gemini CLI launchers with repository discovery. |
| 0.7.0 | 2026-12-13 | Deepened the validator default mode: every `*.json` and `*.jsonl` file under the scanned root is now checked for well-formedness (previously only files under `templates/`), and a suite root carrying `framework-lock.json` additionally requires the `status` and `tags` front-matter keys. Extracted the default-mode scan into the testable `RepositoryValidator` with fixture tests. |
| 0.6.0 | 2026-12-13 | Added the role-to-skill capability map with its authoritative governance document, the validator `--capability` mode that fails a dispatched work item citing a skill outside its role's allow-list, and the `check_role_skills.py` and `check_suite_rules.py` checks wired into CI. |
| 0.5.0 | 2026-12-13 | Added the authorized dis-adoption workflow to framework adoption: CEO-directed removal of the framework scaffold under a bound external decision, a confirmed-stopped host requirement, archive-before-removal recovery and the evidence-retention invariant. |
| 0.4.0 | 2026-12-12 | Stated the stand-alone governance framework principle as invariant I-38 and added the purity enforcement check (`tools/check_purity.py` with a documented allowlist and denylist, wired into `check_instructions.py` and CI). Removed the third-party platform example and the trading example row; replaced the machine-specific example path with a placeholder. |
| 0.3.0 | 2026-12-12 | Added the role-combination waiver provision: a CEO-granted waiver record schema, a governance doc, and a validator `--waiver` mode that relaxes only the enumerated separation-of-duties checks. The default path is unchanged. |
| 0.2.18 | 2026-12-08 | Reset the repository and validator version to the 0.x development series. Require source-branch deletion to protect against concurrent updates. |
| 2.18.9 | 2026-12-08 | Clarified source-branch cleanup after a successful merge and recording the outcome at closure. |
| 2.18.8 | 2026-12-07 | Standardized Markdown authoring and front-matter updates. Required Mermaid in System Designs and activity diagrams. |
| 2.18.7 | 2026-12-07 | Clarified optional upstream Ifx consumption, reset approvals and requalification. Strengthened checks for missing boundary ownership evidence. |
| 2.18.6 | 2026-12-07 | Clarified generic technical APIs, resource ownership, boundary review, intake and evidence for an authorized development reset. |
| 2.18.5 | 2026-12-07 | Clarified IFX scope and business contract ownership. Added ownership and input-conflict checks to existing design and implementation reviews. |
| 2.18.4 | 2026-12-05 | Clarified proposal intake and exact specialist grants. Bound worker intent and clarification decisions to work transitions, and bound service work to verified contract publications. |
| 2.18.3 | 2026-12-05 | Bound dispatch and start to the current approved assignment, worker confirmation, and exact component architect. |
| 2.18.2 | 2026-12-05 | Packaged Governance Validator as a .NET tool and added developer installation guidance and an installed-package CI check. |
| 2.18.1 | 2026-12-05 | Enforced the standalone, published PO ontology requirement before design and implementation. Added business domain coverage and entry revision checks and revised Q42. |
| 2.18.0 | 2026-12-04 | Defined protected planning dispatch at readiness and extended Q41–Q42 to distinguish authorized planning from implementation, including automated scheduling. |
| 2.17.0 | 2026-12-04 | Mapped framework installation, existing requirements intake, qualification and upgrade recovery to existing delivery receipts and gates. |
| 2.16.0 | 2026-12-04 | Defined the `.agentic` runtime directory, portable immutable records, single multi-human runtime authority, replay and migration rules, and Q50–Q53 qualification. |
| 2.15.0 | 2026-12-04 | Required instruction consistency at acceptance for every change across the three framework repositories. Added a dedicated CI check and merge queue coverage. |
| 2.14.1 | 2026-12-04 | Reconciled ownership, bootstrap, recovery, release evidence and store guidance. Added instruction consistency checks. |
| 2.14.0 | 2026-12-04 | Assigned database, infrastructure and client specialists and clarified PO journey and UAT ownership. Existing suites must migrate grants under the approved 2.x policy. |
| 2.13.0 | 2026-12-04 | Embedded work transition rules and added dependency, recovery, client acceptance, environment and data migration guidance. Added bounded suite initialization, requirements completeness, integration planning and end-to-end evidence, and scope reconciliation through project closure. Added four delivery checks and onboarding cases Q41–Q44. |
| 2.12.0 | 2026-12-04 | Defined virtual actors, durable delivery, on-demand activation, sleep, recovery and qualification across suite harnesses. |
| 2.11.0 | 2026-12-03 | Required contract publication before service work, minimum implementation plans, independent duplicate analysis, architect-led IFX reuse, debt priorities and audited increment closure. Defined local SQLite defaults and Scribe views for new suites. |
| 2.10.0 | 2026-12-03 | Defined runtime enforcement, configurable recovery deadlines and independent operational qualification before suite development. |
| 2.9.0 | 2026-12-03 | Added independent System Design approval, audit and PM continuity, ownership registration, CEO appointments, PO priorities, DevOps delivery and security oversight. |
| 2.8.0 | 2026-12-03 | Added PM-assigned ontology generation, exclusive PO ownership, Scribe publication and entry-level LSI dependencies. Clarified component handler responsibilities and EA/CPM package version resolution. |
| 2.7.0 | 2026-12-03 | Required independent LSI evidence at development transitions and added harness acceptance exercises. |
| 2.6.0 | 2026-12-03 | Defined PO ownership of user input and TA ownership of testing. Moved unit test implementation to Test Developers and coverage decisions to the TA. Added the default .NET suite layout. |
| 2.5.0 | 2026-12-03 | Extended exclusive Scribe writes to EA-selected status stores and defined optional searchable text views. |
| 2.4.0 | 2026-12-02 | Clarified suite hosting and restored the Scribe procedure for serialized Markdown writes. |
| 2.3.0 | 2026-12-02 | Added consuming project startup and acceptance exercises and clarified harness ownership of operational evidence. |
| 2.2.0 | 2026-12-02 | Added the agent work procedure and revision-specific acceptance record. |
| 2.1.0 | 2026-12-02 | Defined component-internal handler placement and role responsibilities, handler DI dispatch, outcome responses, and project ontology creation/refinement. |
| 2.0.0 | 2026-12-02 | Added Enterprise Architect authority for CEO-directed suite technology decisions, deferred technology gaps, package major-version guidance, an EA-owned technology decision record, technology-conformance code review, and handoff/escalation timing. |
| 1.11.0 | 2026-11-27 | Logical Software Integrity gates, validator, tests, and CI enforcement; removed stale application-specific cross-repository build dependencies. |
| 1.10.0 | 2026-11-27 | Clone-detection workflow (surface-area review guidance reused; written code compared for duplicates like Visual Studio Code Clone Detection); implementation plan reviewed and approved before writing code; PM role fulfilled by the coding harness; acceptance verifies shared-code leverage. |
| 1.9.0 | 2026-11-27 | IFX reuse-escalation workflow (DA → AA → IFX AA → IFX DA, source migration tickets, PM unblock notification); PM ownership of ticket execution flow, work monitoring, and effort restart; zero-cost pause as the block state of a blocked DA, no additional agent phase. |
| 1.8.0 | 2026-11-25 | Closed component call hierarchy (Client → Manager; Manager → Engine/Access; Engine → Access; Manager ↔ Manager via the message bus as a virtual client); Util component type (`Suite.Util.<Capability>` with durable Application Architect and developer agent); handler-pattern rule for Manager, Engine, and Access components. |
| 1.7.2 | 2026-11-25 | Added manager-status.md manager completion tracker. |
| 1.7.1 | 2026-11-25 | Added handler guidance and common-folder ban. |
| 1.6.0 | 2026-11-25 | Generic dependency checks and governance file updates. |
| 1.5.0 | 2026-11-24 | Governance validator also checks that JSON and JSONL files under `templates/` are well-formed. |
| 1.4.0 | 2026-11-24 | Added `templates/agent-context/` (manifest, event, and checkpoint templates for durable agent context). |
| 1.3.0 | 2026-11-24 | Added durable context and rehydration-by-address governance (`durable-context-and-rehydration.md`), linked from agent recovery and context management; removed unrelated climate-report notes. |
| 1.2.0 | 2026-11-24 | Framework Markdown consolidated under `docs/`; duplicate nested folders and placeholder stubs removed; agent entry points (`.agents/`, `AGENTS.md`, `CLAUDE.md`, `GEMINI.md`, Copilot instructions) added; tooling guide expanded; `vc.Governance.slnx` added. |
| 1.0.0 | 2026-11-17 | Initial governance documents, validator and link checker, CI workflow. |
