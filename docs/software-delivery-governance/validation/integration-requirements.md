---
title: LSI Integration Requirements
address: governance/validation/lsi-integration-requirements
type: governance
owner: agent/ceo
status: active
aliases: [lsi-integration-requirements]
tags: [governance, integration, integrity]
version: 1.9.0
last_updated: 2026-12-29
---

# LSI Integration Requirements

## Responsibilities

| Owner | Responsibility |
| --- | --- |
| vc.Governance | Defines assignment, authority, workflow, LSI schema, pause and escalation rules, and acceptance criteria. Its validator checks manifest consistency. |
| vc.Agentic | Supplies reusable instructions for agents to load the adopted Governance procedure, maintain trace links, report findings, stop at correction bounds, and request review. Skills direct agents to evidence held by the consuming project and guide adoption of the runtime directory, portable event records and coordinated execution. They do not provide a production runtime. |
| Application suite and its PM harness | Host the agents and control project records across selected stores. Route Markdown, status and ownership registry writes through the suite Scribe and retain independent harness evidence. Pin the Governance revision and LSI schema per run. Bind actor, reviewer, role, run and delegation lineage to trusted dispatch records. Reconcile scope, invalidate stale checkpoints, pause and reassign work, verify reviewer independence and preserve the observed run ID, source revision, outcome and immutable evidence reference. Bind CI evidence to the authenticated verification run. |
| vc.Ifx | Supplies reusable framework capabilities and associated executable tests. When a project uses its build/test evidence tooling, retain revision-bound artifact hashes, reproducible results and failure syndromes. Introduce shared mechanisms only when justified across consumers and keep them in their VBD-owning projects. |
| vc.Lingua | Supplies the agent communication language (Lingua v1): the Wire profile (default agent-to-agent transmission) and the Human profile (readable rendering for human review), with the software ontology and lexicons. It defines message content representation; it does not grant authorization. |

The consuming suite implements and hosts the [runtime directory](../infrastructure/durable-context-and-rehydration.md#agent-runtime-directory), authenticated coordination endpoint, protected local persistence, portable event publication and import validation. Reuse Ifx transactional revision and receipt primitives where applicable. The suite must qualify the actual host, remote clients and Git publication boundary; library samples and structurally valid event files are not deployment evidence.

The application suite also hosts the [Governance Auditor](../roles/governance-auditor.md) and independent [recovery supervisor](../infrastructure/agent-recovery.md#pm-continuity) outside PM control. The harness checks the active PM generation on every consequential action. The supervisor is a suite service with bounded authority, never an alternate decision maker.

## Qualification evidence

Before normal application development, run every [onboarding exercise](../../ONBOARDING.md#exercise-the-configured-harness) against the suite's [runtime controls](../work/agent-work-procedure.md#runtime-enforcement). Use disposable resources and the deployed enforcement paths. The TA owns the test requirements. Test Developers independent of implementation contributors execute the approved design. The Governance Auditor checks observed effects and provenance independently of the PM. A simulated report alone cannot qualify a suite.

1. Bind the run to a trusted baseline outside worker control. Include the suite, unique run ID, participating harness revisions, adopted Governance revision, SHA-256 digests of both the effective [recovery policy](../infrastructure/agent-recovery.md#recovery-policy) and onboarding file, and all contributor identities. Bind distinct observer, TA and auditor identities independent of the contributors. Preserve the exact bytes used.
2. For each case, preserve its expected and observed results separately. Link one observer receipt to the case ID, baseline digest, execution ID, timestamp, candidate revision, observation, outcome and SHA-256 digest of the case evidence. Include candidate revisions, subcase results, source references and recovery receipts in that immutable evidence. Failed, missing, blocked or unexercised cases remain visible.
3. Bind the baseline and each case receipt by digest in the frozen report. Require complete, unique case coverage and verify recorded digests against independently retrieved artifacts. The TA accepts test evidence and the auditor confirms independent observation in separate authenticated decisions bound to the exact report digest. Keep evidence and decisions outside producer write authority. The PM records readiness through the Scribe only when both decisions are affirmative, all cases pass and no blocking holds remain. Reject missing, conflicting or stale evidence and route failures through governed correction.
4. Invalidate readiness when the adopted rules, harness implementation, participating harness configuration, recovery policy or enforcement boundary changes. Preserve earlier outcomes and run the complete qualification again against the new baseline. Replacing a failed process under the same qualified configuration still requires [recovery reconciliation](../infrastructure/agent-recovery.md#pm-continuity).

### Duplicate prevention qualification

For Q55 through Q68, attach the [code reuse conformance cases](https://github.com/visionarycoder/vc.Lingua/blob/034030162263b8f83e0c8f2d9ccd66f0eaf3f42a/docs/code-reuse-conformance.md) at the adopted revision. Record the exact Software vocabulary, contract table, protocol and fixture digests. Exercise each participating harness build and mode, including Codex, Hermes Agent, GitHub Copilot, Claude Code and OpenCode where deployed. Run the cross-harness cases in both directions for every distinct participating pair. Five harnesses in one mode each require 20 ordered pairs. A single-harness deployment still requires independent sessions for concurrency and identity tests. Never claim support for an untested configuration.

The TA must record immutable fixture inputs and expected effects before execution. Use the contract fixture for logical time, thresholds and request sequencing. Capture independent observations of the actual worktree, staging area, protected references, decisions, journal, index and caller inventory. Count writes, grants, effects and missing observations separately. Require every expected outcome, zero unintended effects and complete evidence for all subcases. Repeat covered discovery and write checks for every registered source class. Validate the actual analyzer against the approved labeled examples separately from deterministic protocol inputs. A mock response cannot qualify a live control.

Bind the source inventory, model, tokenizer, normalization, coverage, comparison rules, policy and approved quality limits to the report. Requalify after a change to those controls. For ordinary source edits, reconcile changed inputs and repeat affected decisions and independent scans. Do not reuse a passing report across a changed control configuration.

## Acceptance evidence

- Record the observed results of the [project startup exercise](../../ONBOARDING.md#exercise-the-configured-harness) in the consuming project.
- Exercise every [mandatory transition](logical-software-integrity.md#mandatory-development-gates) with independent evidence. One approved consumer Change Set passes Governance LSI validation and protected repository CI.
- A second identity independently verifies a change; self-verification is rejected.
- Tests cover forward and reverse requirement traceability.
- Changing a protected input without invalidating its checkpoint is rejected; invalidation pauses work until PM reassignment and verification rerun.
- An open blocker prevents the verified gate. Correction at its attempt bound escalates and remains blocked.
- Governance, Agentic, Ifx, and Lingua retain separate ownership. This document does not authorize edits in the latter three repositories.

The Governance validator checks structure and consistency. Each consuming repository must bind its evidence to its authenticated CI provider and protected required checks.
