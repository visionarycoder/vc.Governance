---
title: SAP v1 wire examples
address: governance/sap/examples
owner: agent/pm
version: 1.0.0
last_updated: 2026-12-13
---

# SAP v1 wire examples

Each line is a complete wire record. Identifiers are illustrative and the receiving suite resolves them in its authenticated context. The first line asks Validator to validate Specification auth. Complete is the expected state. In the operation report, Complete is the observed state.

## Request validation

```text
SAP.v1 @validator<<scribe#m42:REQ VAL SPEC#auth -> CMP
```

## Constrained generation

```text
SAP.v1 @coder<<manager#m43:REQ GEN COMP#auth [ARCHR=VBD,FRMW=".NET",LANG="C#"]
```

## Managed task request

```text
SAP.v1 @coder<<manager#m44:REQ WKFL#auth/TASK#build
```

## Comparison in the action slot

```text
SAP.v1 @validator<<scribe#m45:REQ CMP SPEC#a SPEC#b
```

## Task definition

```text
SAP.v1 @manager<<architect#m46:DECL TASK#validate := VAL SPEC#auth
```

## Implementation relation

```text
SAP.v1 @manager<<architect#m47:DECL PROJ#agentic/CLAS#validator IMPL ITYP#validator
```

## Attempt state

```text
SAP.v1 @manager<<coder#m48:DECL WKFL#auth/TASK#build/ATMP#1 -> ACT
```

## Observed result

```text
SAP.v1 @manager<<validator#m49:REP VAL SPEC#auth -> CMP {source:REQM#r17}
```

## Error

```text
SAP.v1 @scribe<<validator#m50:ERR SPEC#auth E401
```

## Fix correlation

```text
SAP.v1 @validator<<scribe#m51:FIX SPEC#auth !m50 -> RDY
```

## Delta

```text
SAP.v1 @manager<<coder#m52:DLT SPEC#auth v1 => v1.1
```

## Negotiation offer

```text
SAP.v1 @validator<<scribe#m53:NEG OFFER SAP.v2,SAP.v1
```

## Negotiation acceptance

```text
SAP.v1 @scribe<<validator#m54:NEG ACCEPT SAP.v1
```

## Acknowledgement

```text
SAP.v1 @scribe<<validator#m55:ACK #m42
```

## Rejection

```text
SAP.v1 @scribe<<validator#m56:NAK #m42 E702
```

## Extension proposal

```text
SAP.v1 @manager<<architect#m57:EXT ONTO software-terms
```

