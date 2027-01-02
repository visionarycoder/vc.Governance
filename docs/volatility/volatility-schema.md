---
title: Volatility Schema
address: volatility/schema
owner: agent/pm
version: 1.0.1
last_updated: 2027-01-02
---

# Volatility Schema

Use this structure for a volatility report.
```json
{
  "type": "object",
  "required": ["gate", "changeDrivers", "affectedArtifacts", "rationale"],
  "properties": {
    "gate": {"type": "string"},
    "changeDrivers": {"type": "array", "items": {"type": "string"}},
    "affectedArtifacts": {"type": "array", "items": {"type": "string"}},
    "rationale": {"type": "string"},
    "BoundaryViolations": {
      "type": "array",
      "items": {"type": "object", "required": ["gate", "reason"], "properties": {"gate": {"type": "string"}, "reason": {"type": "string"}}}
    }
  }
}
```
> [!note] Validation scope
> The Governance Validator checks JSON syntax and rejects a nonempty `BoundaryViolations` array. The property name is case sensitive. Review the other fields against this schema separately.

## Usage
- Place each gate’s report in `docs/volatility/volatility-analysis-<gate>.json`.
- The validator scans the supplied root recursively for `volatility-analysis-*.json`.

## References
- [Volatility analysis](../the-method/system-design/volatility-analysis.md)
