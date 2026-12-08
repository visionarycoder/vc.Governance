---
title: Build and Continuous Integration
address: standard/implementation/build-ci
type: implementation-standard
owner: agent/devops-architect
status: active
tags: [build-and-continuous-integration, implementation, standards]
aliases: [build-and-continuous-integration]
version: 1.3.2
last_updated: 2026-12-08
---

# Build and Continuous Integration

The DevOps Architect owns build and pipeline design. The assigned DevOps Developer implements it. The TA owns test requirements and test infrastructure. Preserve independent verification, security review and [release controls](../../software-delivery-governance/workflows/release.md).

## Build rules

The Infrastructure AA selects applicable development, integration, test, performance, staging and production environments. Document omitted stages and equivalent checks. Bind each environment to its provisioning revision, configuration owner, isolation boundary, approved dataset, reset procedure, health criteria and retirement owner. The Infrastructure Developer provisions and records actual revisions. The TA independently accepts test suitability. Promote the verified artifact by digest under release authority. Rehearse recovery before promotion and record data cleanup, access withdrawal and retention on retirement.

- Builds must be repeatable from source and declared dependencies.
- Pin SDK selection for governed repositories.
- Restore dependencies through approved sources.
- Treat configured warnings and analyzer violations as build failures.
- Run formatting verification, analyzers, unit tests, and required generated-code checks in CI.
- Publish test and coverage results.
- Do not require developer-machine state for a successful build.
- Save generated artifacts needed for diagnosis or release provenance.
- Produce versioned, traceable outputs.

## Merge gate

A change must not merge when required validation fails or the Change Set is not authorized.

## Post-merge branch cleanup

The agent responsible for the merge must delete the remote source branch after the repository host confirms that the approved source revision successfully merged into the intended target. For squash or rebase merges, use the host's merged pull request record and recorded source revision as evidence.

Before deleting, confirm the branch still points to the merged source revision, is not the default or a protected branch, and is not needed by an open pull request or subject to a retention requirement. Use an authorized deletion method that atomically checks the expected branch tip or provides equivalent protection against concurrent updates. If the repository host already deleted the branch, verify its absence. Record the merge reference and cleanup result. If safe deletion is unavailable, the branch advanced, or retention applies, leave it in place and report the reason to the PM or repository owner.
