---
title: release-acceptance-criteria
address: template/acceptance-criteria/release
type: template
owner: agent/pm
aliases: [release-acceptance-criteria]
tags: [acceptance, criteria, release-acceptance-criteria]
version: 1.1.1
last_updated: 2026-12-04
---

# Release Acceptance Criteria

## Identity

- Release: `release/...`
- Change Set(s):
- PM: `agent/pm`

## Product Acceptance

- [ ] Product Owner confirms the delivered capability satisfies the applicable requirements.
- Evidence:

## Technical Acceptance

- [ ] Solution Architect confirms technical acceptance.
- [ ] Required architecture and design approvals are complete.
- Evidence:

## Verification Acceptance

- [ ] Test Architect confirms required verification evidence is complete.
- [ ] Required black-box tests pass.
- [ ] Required integration tests pass.
- [ ] Required regression tests pass.
- Evidence:

## Delivery Readiness

- [ ] EA technology conformance and Security Architect impact and conformance decisions are current.
- [ ] Infrastructure AA accepted the managed target revision and observed provisioning matches it.
- [ ] Database Architect reviewed applicable migration digests, compatibility, reconciliation and recovery evidence.
- [ ] PO accepted all required journeys on the candidate. TA accepted independent integration evidence.
- [ ] DevOps Architect approved deployment readiness for that target, runbook, health checks and safe recovery plan. Record applicability and rationale for omitted checks under the [release workflow](../../../software-delivery-governance/workflows/release.md).
- [ ] PM confirmed the artifact digest, independent LSI evidence, operator assignment and absence of blocking audit findings.

- [ ] Required work items are accepted and complete.
- [ ] Required Change Sets are valid and complete.
- [ ] No unresolved blocking governance failure exists.
- [ ] Release artifacts and references resolve to approved revisions.

## Release Decision

> [!important]
> The PM orchestrates the release. The PM does not replace PO product acceptance, SA technical acceptance, or TA verification acceptance.

- Status: `pending | accepted | rejected`
- PO Acceptance:
- SA Acceptance:
- TA Acceptance:
- EA and Security Architect decisions:
- DevOps Architect readiness and independent post-deployment review:
- DevOps Developer execution, target, digest, outcome and recovery evidence:
- PM Release Action:
- Decision Record:
