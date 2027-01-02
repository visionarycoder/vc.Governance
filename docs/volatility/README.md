---
title: Volatility reports
address: volatility/index
type: governance
owner: agent/pm
status: active
tags: [volatility, analysis]
aliases: [volatility]
version: 1.0.1
last_updated: 2027-01-02
---

# Volatility reports

Use the [report format](volatility-schema.md) to record change drivers and boundary violations identified during [volatility analysis](../the-method/system-design/volatility-analysis.md). The Governance Validator rejects a nonempty `BoundaryViolations` array in a `volatility-analysis-<gate>.json` report.
