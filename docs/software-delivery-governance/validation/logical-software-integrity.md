---
title: Logical Software Integrity
address: governance/validation/logical-software-integrity
type: governance
owner: agent/ceo
status: active
aliases: [logical-software-integrity, lsi]
tags: [governance, integrity, traceability, verification]
version: 1.5.0
last_updated: 2026-12-03
---

# Logical Software Integrity

Logical Software Integrity (LSI) is a Change Set gate over authoritative requirements, design, implementation, verification, and recovery evidence. It extends existing ownership, revision, Change Set, verification, and durable-context mechanisms. It does not change VBD decomposition or transfer authority between roles.

## Mandatory development gates

Apply these checks to every development Change Set, including fixes, generated code, test infrastructure and resumed work. The suite PM harness controls transitions. A contributor can submit a candidate and findings. Contributors cannot select their reviewers, supply authoritative run results, approve their own output or advance the gate. External reviewers are independently dispatched agents outside the producing agent's control. They may run in the same suite.

| Before | Required independent observation | If missing or inconsistent |
| --- | --- | --- |
| Enabling writes | Resolve approved requirement and design revisions, scope, trace links, plan approval by the AA for application work, the TA for test work or the DevOps Architect for delivery and operations, current registry grants, independent System Design approval, disjoint implementation and test assignments, required review roles and the harness observation channel. | Withhold write authority. |
| Ready for Review | The harness reads the baseline and complete candidate directly, computes the actual diff and candidate digest, and reconciles all changes with authorized scope and contributor history. Freeze the reviewed snapshot. | Reject unobserved or out-of-scope changes and preserve the discrepancy. |
| Verification | An independent runner builds the frozen candidate and executes the TA-approved test set. Compare expected and executed test identities, outcomes and coverage. Record missing, skipped, disabled or substituted checks as discrepancies. | Withhold passing evidence until resolved and rerun. |
| Acceptance | Each required reviewer independently retrieves the frozen content and approved inputs, checks their domain, and submits a decision directly to the harness. Verify every cited artifact and run against the independent source. | Reject missing, stale, conflicting or unsupported decisions. |
| Integration, closure or release | Recheck the exact candidate, protected inputs, test baseline, observed run, required decisions and absence of blockers including open audit holds against the current target at the point of use. Require a valid verified manifest and the separate harness evidence below. Preserve the existing release authorities. | Deny the transition. A changed candidate requires fresh verification and review against its new digest. |

### Candidate and evidence boundary

Freeze the complete proposed integration tree, including source, tests, configuration, build inputs and generated deliverables. Record its immutable tree identity and the approved baseline. For multiple repositories, bind every repository and tree in the same snapshot. No contributor-controlled path is exempt from comparison.

The suite keeps the versioned LSI manifest, run evidence and approvals in a harness-controlled record history outside that tree. This can be a separate record revision in the same suite. Before finalization, bind the reviewed manifest inputs and trace links to the candidate. The harness records the verified disposition as a separate revision referencing the frozen candidate, reviewed manifest revision and evidence. Record the final manifest digest in the closure receipt. Updating this history never edits the candidate. A change to reviewed inputs, links, tests or deliverables invalidates the affected evidence. Reconcile the tree actually integrated against the approved snapshot.

### Independent evidence

Use the existing suite records. Bind each observation to the Change Set, assignment, execution ID, authenticated actor and delegation lineage, baseline revision, protected-input fingerprint, candidate digest, test revision, run ID and immutable output references with digests. Include the approved check configuration and actual build artifact digest. Keep evidence outside contributor write authority. The harness obtains actor identities from dispatch and results directly from the controlled runner. A developer's report, a copied log or a role label is never sufficient.

Each reviewer records the criterion, specific artifact and location examined, observed result, decision and supporting evidence. Compare assertions with independently retrieved content and recorded outcomes. The PO checks use cases and features, EA checks technology decisions, SA checks System Design, each affected AA checks Detailed Design, and TA checks test design conformance, coverage and results. The Security Architect records security and privacy impact and verifies affected controls. The DevOps Architect verifies affected delivery and operations changes. The Governance Auditor independently compares claimed decisions with observed actions. Reviewers cannot edit the candidate they approve. The Test Developer cannot accept their own tests. Neither a restart nor a different role erases contribution history.

The PM rejects any decision whose author, authority, source or evidence cannot be established. Preserve contradictions as blocking syndromes, pause the affected work, notify the accountable owner and follow bounded correction and escalation. A new run cannot silently erase a failed observation. Only the PM may resume after recorded disposition and reconciliation. If the harness cannot independently observe or protect a required step, leave the work blocked.

## Gate contract

A work item carries one version-controlled `*.lsi.json` manifest for its Change Set. Validate it with:

```text
dotnet run --project tools/governance-validator/GovernanceValidator.csproj -- --integrity path/to/change-set.lsi.json
```

The manifest schema version is 1:

| Field | Contract |
|---|---|
| `schemaVersion` | Integer `1`. |
| `changeSet` | Address of the owning Change Set. |
| `gate` | `working`, `verified`, or `blocked`. |
| `inputs` | Exact authoritative input addresses, revisions, and lowercase SHA-256 hashes (requirements, contracts, and design baselines in scope). |
| `requirements` | Requirement identifiers, their input address, and `implementedBy` and `verifiedBy` arrays. |
| `implementations` | Implementation artifact address, author identity, and `satisfies` requirement identifiers. |
| `verifications` | Verification artifact address, verifier identity, outcome (`pending`, `passed`, or `failed`), `verifies` identifiers, and revision-pinned evidence. |
| `syndromes` | Findings with unique `id`, `code`, `severity` (`blocker` or `warning`), accountable `owner`, `state` (`open` or `resolved`), and artifact `references`. |
| `correction` | `attempts`, `maxAttempts` (1–3), affected artifact `scope`, and `state` (`active`, `closed`, or `escalated`). |
| `checkpoint` | `state` (`valid` or `invalidated`) and fingerprint of the exact input set. |

Every requirement lists the implementation and verification identifiers that point back to it; every implementation and verification lists the requirements it covers. Both directions must agree. A `verified` gate requires implementation and passing verification for every requirement, passing evidence for current input revisions/hashes, and a verifier identity distinct from each implementation author for that requirement. The Test Architect retains verification-design and test-evidence acceptance authority.

The fingerprint is SHA-256 over UTF-8 lines sorted by ordinal address:

```text
address@revision:lowercase-sha256\n
```

The checkpoint fingerprint is `sha256:<hex>` over the concatenated lines. If it differs from current inputs while state is `valid`, validation fails. When an input changes, the PM marks dependent checkpoints `invalidated`, records affected work/evidence, pauses that work, and issues a revised assignment before resumption. Verification evidence is rerun against the revised baseline.

## Ontology dependencies

Record each approved [ontology](../../the-method/ontology.md) entry needed by the Change Set as a protected input with its stable address, revision and SHA-256 digest of the authoritative entry revision. Include referenced rules and relationships used by the decision. Hash the exact stored UTF-8 entry bytes, excluding unrelated entries. Keep the requirement's own input and record `depends-on` links from consumers to entries in the [dependency graph](../artifacts/provenance-and-dependency-graph.md). Reconcile reverse links against the authoritative references.

When the PO approves a change, the PM follows direct and transitive dependencies through requirements, designs, contracts, implementation and tests. Pause affected work, invalidate its checkpoints, reviews and verification evidence, and route impact analysis to the respective owners. Pin the new revisions and reassign before work resumes. Require fresh affected reviews and verification before closure. Unrelated entries retain their revisions and unrelated work continues. An unapproved proposal cannot replace an approved input.

## Syndromes and bounded correction

A syndrome is a durable, addressable integrity finding, not a new authority path. Its owner is the existing artifact owner. An unresolved blocker prevents `verified`. Route product requirement changes to the PO, technology-requirement changes to the EA, system design to the SA, component design and implementation to the owning AA/DA, verification to the TA/Test Dev, security and privacy to the Security Architect, and operations to the DevOps Architect. Send oversight failures directly to the Governance Auditor and any missing authority to the CEO.

Correction is limited to its listed artifact scope and no more than three attempts. Reaching the configured bound requires `escalated` state and a `blocked` gate. Correction cannot silently alter requirements, architecture, verification design, or ownership. Repeated or cross-boundary failures stop automated correction and return to the responsible owner and PM.

## Evidence and trust boundary

The validator checks manifest shape, exact revision/hash references, bidirectional traceability, declared author and verifier differences, syndrome disposition, correction bounds, and checkpoint freshness. It does not authenticate identities or independently reproduce a build. The consuming CI provider must bind the manifest revision and verification run to authenticated actors and immutable run evidence. Protect required checks so local CLI output alone cannot authorize integration.

## Ownership and sequence

The PM owns assignment, manifest association, pause/resume, and Change Set sequencing. Each role retains its assigned authority. A stalled PM follows [PM continuity](../infrastructure/agent-recovery.md#pm-continuity). Evidence is independent of implementation; the work owner does not self-approve verification. The PO accepts product behavior. The EA owns suite technology requirements and validates implementation conformance with approved technology decisions during code review. The SA and AA validate their respective design conformance. Conflicts and exceptions use [authority and escalation](../authority/authority-and-escalation.md).

1. Freeze and hash approved inputs; identify product and technology requirements, VBD boundaries, owners, and acceptance tests.
2. Establish both-direction trace links and implementation scope before work becomes active.
3. Implement within scope. Record findings as syndromes; pause when an input revision changes.
4. Review implementation against product requirements, system and detailed designs, and EA technology decisions; independently verify against exact revisions and hashes; close or escalate findings.
5. Invalidate dependent checkpoints on revision/dependency changes. Rehydrate from authoritative artifacts and replay only after PM reassignment.
6. The harness records `gate` as `verified` only after all mandatory observations and role decisions pass. Validate the resulting manifest before integration. Product acceptance remains with the PO.

## Existing mechanism reuse

LSI is carried by the Change Set and provenance/revision model, uses existing verification roles and workflows, records syndromes through owned artifacts and decisions, and treats checkpoints as disposable derived state under [durable context and rehydration](../infrastructure/durable-context-and-rehydration.md). It creates no parallel role, approval ladder, work queue, or decomposition.

See [required integrations](integration-requirements.md) for follow-up contracts in `vc.Agentic` and `vc.Ifx`.

The consuming harness checks observed scope, contributor independence, and role decisions under the [agent work procedure](../work/agent-work-procedure.md). A successful manifest validation supplies one input to that closure decision.
