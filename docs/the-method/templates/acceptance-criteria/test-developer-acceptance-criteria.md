---
title: test-developer-acceptance-criteria
address: template/acceptance-criteria/test-developer
type: template
owner: agent/ta
authority: agent/ta
aliases: [test-developer-acceptance-criteria]
tags: [acceptance, criteria, test-developer-acceptance-criteria]
version: 1.2.0
last_updated: 2026-12-03
---

# Test Developer Acceptance Criteria

## Identity

- Work: `work/...`
- Test Developer: `agent/test-dev/...`
- Test Architect: `agent/ta`
- Requirement(s):
- TA-owned verification design and SA-approved revision:

## Test Implementation

- [ ] Tests implement the TA-owned verification design revision approved at the SA conformance gate.
- [ ] The TA approved the implementation plan revision before test writes.
- [ ] Assigned test infrastructure, data and fixtures implement the approved design.
- [ ] Required unit tests and TA-defined coverage targets are satisfied.
- [ ] Required black-box tests are implemented.
- [ ] Required integration tests are implemented.
- [ ] Required regression tests are implemented.
- [ ] Expected behavior comes from authoritative requirements, contracts, design, and TA verification definitions rather than production implementation internals.
- [ ] Test implementation does not change production ownership boundaries.
- [ ] Test results are reproducible and recorded.

## Evidence

- Test implementation:
- Test results:
- Verification artifacts:
- Related decisions:

## Acceptance

- The Test Architect accepts the resulting test evidence.
- Status: `pending | accepted | rejected`
- Accepted By: `agent/ta`
