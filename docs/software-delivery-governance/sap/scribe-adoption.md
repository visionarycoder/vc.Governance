---
title: SAP v1 adoption for Scribe
address: governance/sap/scribe-adoption
owner: agent/pm
version: 1.0.0
last_updated: 2026-12-13
---

# SAP v1 adoption for Scribe

The four existing vc.Agentic dictionaries are a versioned notification format. They encode what happened in a committed delivery transition and use the original receipt for identity, revision, recipient, and evidence. SAP.v1 is a separate wire language with category-specific symbols. For example, notification `core/1 REQ` reports that work was requested, while SAP `REQ` asks a recipient to perform an operation. Decode each using its own versioned definition.

| Existing notification | Meaning the adapter must preserve |
| --- | --- |
| `core/1` | Exact committed delivery transition, including Assigned, Ready for Review, Accepted, Completed, and Blocked |
| `architecture/1` | Exact transition with architecture design context |
| `verification/1` | Exact transition with verification design or execution context |
| `application/1` | Exact transition with application integration context |

Resolve the suite's canonical receipt first. Derive the SAP meaning from the committed facts and the receiving agent's registered address. Preserve the receipt address, revision, and digest as pinned evidence. Use the original Scribe path if the peer supports only legacy notifications, the recipient cannot be resolved, or SAP.v1 has no exact concept for the fact. Preserve group routing through the existing authorized PM or Scribe workflow.

Governance's delivery lifecycle controls assignment, independent review, acceptance, completion, and invalidation. The SAP Task and Attempt model describes execution. A delivery item can wait for review after an Attempt has finished. Treat its review or acceptance as a separate fact from Attempt completion. Use a reviewed ontology extension if an agent must express a delivery-specific fact that SAP.v1 does not already represent. An inbound symbolic request supplies no approval or actuation rights.

1. Keep existing notification and canonical journal readers during adoption. Use the canonical journal for historical records, unknown legacy symbols, or missing messages.
2. Deploy a compatible SAP reader with pinned protocol and registries. Verify symbol meaning and evidence against the same committed receipt before selecting SAP for a recipient.
3. Pilot read-only notifications derived from committed receipts. Compare both readers on exact meaning, revision, and recipient. Validate retries, duplicate suppression, and recovery without reinterpreting earlier deliveries.
4. Enable structured requests through the protected dispatch path only after compatibility and qualification for the consuming runtime. Continue to render operational logs, audit descriptions, and human documents in English.

Keep the journal receipt and existing shorthand bytes available to legacy readers. Pin versions and index immutable messages instead of rewriting documents. Keep competing writes behind the existing protected writer and use receipt identity for deduplication.
