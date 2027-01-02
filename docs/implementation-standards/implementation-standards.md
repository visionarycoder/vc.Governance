---
title: Implementation Standards
address: standard/implementation
type: implementation-standard
owner: agent/sa
status: active
tags: [implementation, implementation-standards, standards]
aliases: [implementation-standards]
version: 1.2.1
last_updated: 2027-01-02
---

# Implementation Standards

> [!abstract] Purpose
> These standards constrain implementation after the approved System Design and Detailed Design exist. They do not replace software-delivery-governance or the-method.

## Standards hierarchy

```text
Governance
    ↓
The Method
    ↓
Implementation Standards
    ↓
Approved implementation
```

## Core rules

1. Follow the approved System Design and Detailed Design.
2. Respect component ownership and VBD boundaries.
3. Follow the [minimum implementation rules](../software-delivery-governance/workflows/implementation.md) for production, tests, infrastructure and generated code.
4. Do not introduce cross-component access outside approved contracts.
5. Coordinate with the TA and assigned Test Developer for unit tests covering changed behavior.
6. Treat warnings, analyzer findings and failed tests as implementation defects unless explicitly approved. Route potential duplicates for [architectural evaluation](../software-delivery-governance/workflows/clone-detection.md) before classifying them.
7. Record exceptions as decision records.

## Index

### Architecture and organization
- [Architecture and VBD Boundaries](architecture/architecture-and-vbd-boundaries.md)
- [Solution and Project Organization](architecture/solution-and-project-organization.md)
- [Contracts and Public Surface](architecture/contracts-and-public-surface.md)
- [Dependency Injection and Lifetimes](architecture/dependency-injection-and-lifetimes.md)
- [Manager Creation Rule](architecture/manager-creation.md)
- [Manager Status Tracker](architecture/manager-status.md)
- [Util Components](architecture/util-components.md)

### Code quality
- [CSharp Coding Standard](code-quality/csharp-coding-standard.md)
- [API and Library Design](code-quality/api-and-library-design.md)
- [Error Handling and Diagnostics](code-quality/error-handling-and-diagnostics.md)
- [Asynchronous Programming](code-quality/asynchronous-programming.md)
- [Nullability and Type Safety](code-quality/nullability-and-type-safety.md)
- [Performance and Resource Management](code-quality/performance-and-resource-management.md)

### Data, security, and operations
- [Data Access Standards](data-and-security/data-access-standards.md)
- [Security Standards](data-and-security/security-standards.md)
- [Configuration and Secrets](data-and-security/configuration-and-secrets.md)
- [Observability Standards](data-and-security/observability-standards.md)
- [Serialization and Compatibility](data-and-security/serialization-and-compatibility.md)

### Verification and delivery
- [Unit Testing Standards](verification-and-delivery/unit-testing-standards.md)
- [Integration and Black Box Test Support](verification-and-delivery/integration-and-black-box-test-support.md)
- [Build and Continuous Integration](verification-and-delivery/build-and-continuous-integration.md)
- [Package and Dependency Management](verification-and-delivery/package-and-dependency-management.md)
- [Documentation Standards](verification-and-delivery/documentation-standards.md)
- [Definition of Done](verification-and-delivery/definition-of-done.md)

### Framework guidance
- [Modern .NET Guidance](framework-guidance/modern-dotnet-guidance.md)
- [.NET Framework Guidance](framework-guidance/dotnet-framework-guidance.md)
- [ASP.NET Core Guidance](framework-guidance/aspdotnet-core-guidance.md)

### Operational aids
- [Developer Implementation Checklist](checklists/developer-implementation-checklist.md)
- [Application Architect Review Checklist](checklists/application-architect-review-checklist.md)
- [Implementation Exception Record](templates/implementation-exception-record.md)
- [Sources](sources.md)
