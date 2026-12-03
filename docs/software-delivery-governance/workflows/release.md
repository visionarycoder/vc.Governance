---
title: Release
address: governance/workflows/release
type: governance
owner: agent/ceo
status: active
aliases: [release]
tags: [governance, release]
version: 1.1.0
last_updated: 2026-12-03
---

# Release

Reconcile the release artifact digest with the independently verified build at the [LSI release gate](../validation/logical-software-integrity.md#mandatory-development-gates). A different build or missing provenance blocks release.

A release candidate requires PO product acceptance, SA technical acceptance, and TA verification evidence. The PM orchestrates release and cannot override a failed acceptance authority.
