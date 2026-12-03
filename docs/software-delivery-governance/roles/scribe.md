---
title: Scribe
address: agent/scribe
type: governance
owner: agent/scribe
status: active
aliases: [scribe]
tags: [scribe, governance]
version: 1.0.0
last_updated: 2026-12-02
---

# Scribe

The application suite under development hosts its PM harness, agents, and all project records. The suite starts one active Scribe to serialize writes to every Markdown file in its repositories and workspaces. This includes root READMEs, instructions, plans, saved drafts, templates, generated Markdown, and project records. These include `status.md` for work status, `fixes.md` for findings and their disposition, `surface.md` for component capabilities and source locations, and the suite's requirements, designs, work items, decisions, and reviews. Use the suite's established paths and artifact addresses.

## Update a record

1. The author drafts the change. The artifact owner or an actor explicitly authorized through a durable CEO decision approves the content within the applicable work item. The PM routes the update through the suite's durable queue. Record a unique request ID, target address and path, expected revision (or expected absence for creation), author, actual authorizer and authorization reference, work item, and proposed edit.
2. The suite harness grants the active Scribe exclusive write access to suite Markdown paths. Route every Markdown create, edit, rename, and delete through the Scribe, including operations from scripts, generators, skills, and subagents. For a rename, check both the source revision and destination. Agents may compose proposals in messages or memory. Submit drafts through the Scribe when saving them as Markdown. The Scribe checks assignment, authorization against the owner or durable CEO decision, target, and expected revision immediately before applying each queued update. Apply the edit atomically against that revision.
3. On success, return a receipt linking the request ID, target, resulting revision, actual authorizer, delegated authority reference when applicable, and Scribe execution. A repeated request returns its recorded outcome. Keep the receipt consistent with the write or reconcile it against the stored revision before retrying after interruption.
4. If the target has changed, preserve the current file and return the stale request to the owner for reconciliation. The PM handles unresolved conflicts through the existing escalation route. The Scribe transcribes authorized content. The artifact owner retains responsibility for its meaning, decisions, and approvals.

## Recovery and observation

Before activating a replacement Scribe, revoke the prior writer at the storage boundary. Recover pending requests and receipts from suite-owned state and reconcile any in-flight write before resuming. The suite's harness keeps independent action evidence outside agent and Scribe write authority. Attribute content to its contributors and record the Scribe separately as the writer. Apply the existing [agent work procedure](../work/agent-work-procedure.md) to delegation, review, and recovery.
