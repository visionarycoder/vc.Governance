---
title: Release
address: governance/workflows/release
type: governance
owner: agent/ceo
status: active
aliases: [release]
tags: [governance, release]
version: 1.2.0
last_updated: 2026-12-03
---

# Release

Reconcile the release artifact digest with the independently verified build at the [LSI release gate](../validation/logical-software-integrity.md#mandatory-development-gates). A different build or missing provenance blocks release.

A release candidate requires PO product acceptance, SA technical acceptance, and TA verification evidence. The PM orchestrates release and cannot override a failed acceptance authority.

## Authorization and execution

1. The PM binds the exact release digest, target environment, authorized actions, time window and prior verified recovery target to a release work item. Include the approved runbook, trigger thresholds, rollback limits, responsible operator and evidence addresses. Deny deployment when any required decision is missing, stale or rejected.
2. Require PO product acceptance, SA technical acceptance against independently approved System Design, TA verification acceptance, EA technology conformance, Security Architect disposition and DevOps Architect readiness. Confirm the approved candidate, independent LSI evidence and no open blocking audit finding. The DevOps Architect checks observability, permissions, recovery evidence and data compatibility. Record a tested restoration alternative where rollback is unsafe.
3. The PM dispatches the DevOps Developer for the authorized target only. Recheck the current PM generation, live audit holds, approved digest and target immediately before each external action. The operator records actual deployment identity, artifact digest, environment and health results. The DevOps Architect independently verifies operational health before the PM records success. Stop promotion on failure or unknown state. The operator cannot approve the release or attest to its own recovery.
4. Follow [incident response](production-feedback.md) on failure. Preserve the original release outcome, remediation evidence and recovery decision separately. A new build or changed target requires renewed authorization.
