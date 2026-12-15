---
title: Governance Invariants
address: governance/principles/invariants
type: governance
owner: agent/ceo
status: active
aliases: [governance-invariants]
tags: [governance, governance-invariants]
version: 1.8.0
last_updated: 2026-12-14
---

# Governance Invariants

- **I-01** Every governed entity has a globally unique address.
- **I-02** Every authoritative artifact has exactly one owner.
- **I-03** Ownership lookup is deterministic.
- **I-04** Only the owner or an explicitly CEO-authorized actor may authorize changes to an owned authoritative artifact. For all suite Markdown and status records in any selected store, the suite Scribe applies the authorized change.
- **I-05** Ownership cannot normally be delegated.
- **I-06** Subagents do not acquire their parent's ownership authority.
- **I-07** Only the PM creates and assigns authoritative work.
- **I-08** Messages do not independently create modification authority.
- **I-09** Resolved messages leave active context but remain historically available.
- **I-10** The PM prevents concurrent conflicting authoritative modifications.
- **I-11** Conflicts escalate before conflicting implementation proceeds.
- **I-12** Historical revisions are immutable.
- **I-13** Renames do not destroy historical identity.
- **I-14** Aliases resolve historical names to canonical identities.
- **I-15** Significant decisions survive agent session destruction.
- **I-16** Session history is not authoritative application-suite state.
- **I-17** Derived indexes are rebuildable.
- **I-18** Agents may retrieve needed artifacts and evict irrelevant ones.
- **I-19** Failed governance validation prevents activation.
- **I-20** An agent retains its address through restart, rehydration, rebuild, and rebirth.
- **I-21** The PO owns product requirements, use cases, the entire ontology and user input documentation after handoff. The EA owns technology requirements and the TA owns test requirements.
- **I-22** System architecture is controlled by the SA.
- **I-23** Component architecture and contracts are controlled by the owning AA.
- **I-24** Production implementation operates within AA and SA constraints.
- **I-25** The TA owns all test requirements, coverage and test infrastructure. Test Developers implement and maintain them, including unit tests.
- **I-26** Independent verification is controlled by the TA and implemented by Test Devs. Production contributors cannot author or modify tests for their own work, directly or indirectly.
- **I-27** AAs cannot control verification merely because their components are tested.
- **I-28** Passing verification does not replace PO product acceptance.

- **I-29** The SA submits System Design. Independent EA or CEO approval is required for each revision under the recorded approval route.
- **I-30** Only one PM generation may dispatch or transition work. The independent auditor observes and requests recovery without assuming delivery authority.
- **I-31** The PO determines business priority. The PM sequences delivery. Unresolved ownership goes to the CEO.
- **I-32** The Security Architect owns security and privacy requirements. The DevOps Architect owns delivery and operations design. Neither authority replaces the TA's verification acceptance.

- **I-33** Each suite and canonical agent address has at most one current activation. Sleep preserves ownership, contributor history, pending messages and deadlines.
- **I-34** Delivery activation requires eligible work. Deactivation cannot suspend required monitoring or restore expired authority.

- **I-35** Each suite has one logical runtime authority across human clients, harnesses, hosts and worktrees. Human participation does not create additional control planes.
- **I-36** Local operational databases and private context are never merged through Git. Portable accepted records are immutable, ordered, revision-checked and recoverable; branch merges do not confer authority.
- **I-37** A portable checkpoint references verified published durable records and artifacts. Unpublished state and uncertain external effects require reconciliation; a clone cannot restore live authority.

- **I-38** The governance framework is stand-alone. vc.Framework is the root repository and points to vc.Governance, vc.Agentic, vc.Ifx, and vc.Lingua through its pinned baseline. Together the framework repositories define how to construct an application: they contain no implementation of any consuming project, no references to specific project instances, and no machine-specific absolute paths. Examples and templates use hypothetical names only. Each consuming application suite owns its implementation, work records, and deployment, and the framework remains valid for any suite.
