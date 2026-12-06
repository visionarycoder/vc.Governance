---
title: Release
address: governance/workflows/release
type: governance
owner: agent/ceo
status: active
aliases: [release]
tags: [governance, release]
version: 1.4.1
last_updated: 2026-12-06
---

# Release

Require the [integrated decision](project-delivery.md#plan-and-prove-integration) for the release scope before promotion. After health verification, supply the release and handoff evidence to [project reconciliation](project-delivery.md#reconcile-and-close). A successful deployment alone cannot close a project.

When accepting integration work that supplies a release artifact, the protected harness independently reads the actual artifact bytes and computes their SHA-256 digest. Record the immutable artifact identity and observed digest against the exact frozen candidate and independently verified build. Recheck the binding against the actual artifact bytes before completing the work. Missing or conflicting evidence blocks completion even when an earlier receipt still matches. Apply the [LSI release gate](../validation/logical-software-integrity.md#mandatory-development-gates).

A release candidate requires PO product acceptance, SA technical acceptance, and TA verification evidence. The PM orchestrates release and cannot override a failed acceptance authority.

## Authorization and execution

For managed environments require the Infrastructure AA’s accepted target revision and actual provisioning evidence. For schema changes bind the Database Architect’s reviewed migration digest, compatibility window, reconciliation and recovery evidence. For interactive clients require PO journey acceptance on the candidate. Recheck these inputs before execution and suspend promotion on changes.

1. The PM binds the completed candidate and its exact release artifact identity and digest to the authorized target environment and revision in a release work item. Record authorized actions, the time window and the prior verified recovery target. Include the approved runbook, trigger thresholds, rollback limits, responsible operator and evidence addresses. Deny deployment when any required decision is missing, stale or rejected.
2. Require PO product acceptance, SA technical acceptance against independently approved System Design, TA verification acceptance, EA technology conformance, Security Architect disposition and DevOps Architect readiness. Confirm the approved candidate, independent LSI evidence and no open blocking audit finding. The DevOps Architect checks observability, permissions, recovery evidence and data compatibility. Record a tested restoration alternative where rollback is unsafe.
3. The PM dispatches the DevOps Developer for the authorized target only. Recheck the current PM generation and live audit holds immediately before each external action. Before promotion, the protected harness independently reads and hashes the selected artifact and checks its identity, digest, completed candidate and observed destination revision against the release authorization. Promote the same verified immutable artifact. Repeat the check on every retry that performs the action. The operator records the actual deployment identity, artifact digest, environment and health results. The DevOps Architect independently verifies operational health before the PM records success. Stop promotion on failure or unknown state. The operator cannot approve the release or attest to its own recovery.
4. Follow [incident response](production-feedback.md) on failure. Preserve the original release outcome, remediation evidence and recovery decision separately. Reconcile earlier accepted work that lacks the artifact binding and obtain a current decision before completing it. A new build or changed target requires renewed release authorization.
