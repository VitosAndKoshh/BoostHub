# Validation

## 1. Purpose

This document defines validation conventions used in the BoostHub Backend.

It describes:

- FluentValidation integration;
- Command and Query validation;
- Validator responsibilities;
- Validation boundaries between application and Domain layers;
- Validation execution through Wolverine;
- Handling validation failures;
- Validation rules and implementation conventions.

The goal is to validate incoming application messages consistently while ensuring that Domain invariants remain protected independently of application-level validation.

## 2. Validation Architecture

BoostHub uses FluentValidation for application-level validation.

FluentValidation is integrated into the Wolverine message processing pipeline.

Registered Validators are executed automatically before the corresponding Handler.

The general validation flow is:

```text
HTTP Request
     |
     v
Endpoint
     |
     v
Wolverine
     |
     v
FluentValidation Pipeline
     |
     +------> Validation Failed
     |              |
     |              v
     |       Validation Failure
     |
     v
Handler
     |
     v
Application Result
```

Validators are responsible for checking whether an incoming Command or Query satisfies its application-level input requirements.

The Domain Model remains responsible for enforcing business invariants.

## 3. Validator Responsibilities

A Validator is responsible for validating the input of a specific Command or Query.

It may validate:

- Required values;
- Empty strings;
- String length;
- Numeric ranges;
- Collection constraints;
- Input formats;
- Relationships between input properties;
- Other request-level constraints.

A Validator must not contain application use-case execution logic.

It must not:

- Modify Domain Entities;
- Perform persistence operations;
- Execute application workflows;
- Invoke another Handler;
- Construct HTTP responses;
- Replace Domain invariant enforcement.

Validators should remain focused on input validation.

## 4. Validator Organization

Validators belong to the Feature containing the corresponding Command or Query.

A typical Feature structure may look like:

```text
Features/
└── Account/
    └── Create/
        ├── Endpoint.cs
        ├── Handler.cs
        ├── Command.cs
        └── Validator.cs
```

The exact files depend on the requirements of the Feature.

Do not create a separate global validation project or move Feature-specific Validators into unrelated locations.

Each Validator should be named according to the message it validates.

For example:

- `CreateAccountValidator`;
- `CreateBoostRequestValidator`;
- `AcceptOfferValidator`;
- `GetOrderByIdValidator`.

Follow existing naming conventions when modifying an established Feature.

## 5. Command Validation

Commands represent operations that may change application state.

Their Validators should verify that the supplied input satisfies the requirements for executing the corresponding use case.

Examples:

- Required identifiers are valid;
- Required strings are not empty;
- Numeric values are within acceptable input ranges;
- Collections satisfy required size constraints;
- Mutually dependent input properties are consistent.

Example:

```csharp
public sealed class CreateExampleValidator
    : AbstractValidator<CreateExampleCommand>
{
    public CreateExampleValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
```

The example illustrates the general FluentValidation pattern.

Actual rules must be based on the requirements of the corresponding use case and Domain Model.

A Command Validator must not assume that passing validation guarantees that the operation will succeed.

The Handler and Domain Model must still enforce their respective responsibilities.

## 6. Query Validation

Queries represent read-only operations.

Their Validators may verify input required to execute a read operation.

Examples:

- Identifiers are valid;
- Pagination values are within supported limits;
- Sorting parameters are supported;
- Search parameters satisfy input constraints;
- Required filter values are valid.

Query validation must not modify application state.

Do not introduce Validators for Queries that have no meaningful validation requirements.

## 7. Validation Boundaries

Validation is performed at different architectural boundaries.

Each boundary protects a different responsibility.

| Layer | Responsibility |
|---|---|
| Endpoint | HTTP binding and transport-specific input handling |
| FluentValidation | Command and Query input validation |
| Handler | Application workflow and use-case conditions |
| Domain Model | Business invariants and valid state transitions |
| Persistence | Database constraints and persistence integrity |

### 7.1. Endpoint Validation

Endpoints are responsible for HTTP-specific concerns.

They should rely on the established application validation pipeline rather than duplicating Command or Query validation logic.

Do not manually invoke FluentValidation Validators inside Endpoints.

### 7.2. FluentValidation

FluentValidation verifies that an incoming message satisfies its application-level input requirements.

It is executed automatically through Wolverine.

Validators should not duplicate complex Domain behavior.

### 7.3. Handler Validation

Handlers are responsible for conditions that depend on application state or the execution context.

Examples:

- The requested Entity exists;
- The current user owns the requested resource;
- The operation is available in the current application state;
- A required related resource can be accessed.

These checks generally require application abstractions such as repositories, queries, or security services.

They must not be moved into FluentValidation merely because they are conditions that can cause an operation to fail.

### 7.4. Domain Validation

The Domain Model must enforce its own invariants.

For example, an Account factory must reject an invalid nickname even if a FluentValidation Validator already checks that the incoming nickname is not empty.

Domain validation must remain effective regardless of how the Domain operation is invoked.

Do not rely exclusively on FluentValidation to protect Domain state.

## 8. Avoiding Duplicate Validation

Some validation conditions may appear in multiple layers.

This is acceptable when each layer protects a different boundary.

For example:

- FluentValidation rejects an empty nickname before Handler execution.
- `AccountEntity.Create()` rejects an empty nickname to protect the Domain invariant.

These checks serve different purposes.

However, avoid duplicating the same application-level validation logic across multiple Validators or Handlers without a reason.

When a rule belongs to a Value Object or Entity, keep the authoritative rule in the Domain Model.

When a rule belongs to a specific use case, keep it in the corresponding application layer.

## 9. Validation Failure Handling

Validators execute through the configured Wolverine validation pipeline.

When validation fails, the corresponding Handler must not execute.

Do not manually catch validation failures inside every Handler.

Do not manually invoke Validators before dispatching a Command or Query.

Validation failure handling must follow the existing Wolverine and HTTP exception-handling configuration.

When modifying validation infrastructure, inspect the actual pipeline configuration and existing error-handling behavior before changing it.

Do not introduce a separate validation response format for individual Features.

Detailed application error handling is described in `docs/backend/error-handling.md`.

## 10. Asynchronous Validation

FluentValidation supports asynchronous validation rules.

Use asynchronous rules only when validation genuinely requires asynchronous operations.

For example, checking the existence of a value through an external dependency may require asynchronous execution.

However, application-state checks should generally remain in the Handler when they represent use-case conditions rather than input validation.

Do not use asynchronous Validators as a way to move entire application workflows out of Handlers.

When using asynchronous validation, follow the existing Wolverine integration and ensure cancellation is propagated where supported.

## 11. Validation Rules Summary

The following rules are mandatory:

1. Use FluentValidation for application-level Command and Query validation.
2. Validators belong to their corresponding Features.
3. Validators must validate their own Command or Query.
4. Validators must not execute application workflows.
5. Validators must not modify Domain Entities.
6. Validators must not invoke other Handlers.
7. Validators must not construct HTTP responses.
8. Registered Validators execute automatically through the Wolverine pipeline.
9. Handlers must not manually invoke registered Validators.
10. Endpoints must not duplicate application validation logic.
11. Application-state and resource-ownership checks belong in the appropriate application use case.
12. Domain invariants must be enforced by the Domain Model.
13. FluentValidation must not replace Domain invariant enforcement.
14. Avoid unnecessary duplication of validation logic.
15. Validation failures must follow the established pipeline and error-handling configuration.
16. Asynchronous validation must be used only when genuinely required.

## 12. Related Documentation

| Document | Responsibility |
|---|---|
| `docs/architecture.md` | Overall Backend architecture and project boundaries |
| `docs/backend/application-flow.md` | Endpoint, Wolverine, Handler, and application execution flow |
| `docs/backend/domain-modeling.md` | Aggregate Roots, Entities, Value Objects, and Domain rules |
| `docs/backend/persistence.md` | EF Core, repositories, queries, and persistence |
| `docs/backend/error-handling.md` | Result abstractions, Domain Exceptions, and HTTP error mapping |
| `docs/backend/testing.md` | Backend testing infrastructure and conventions |

Related Skills:

- `feature-implementation`;
- `api-endpoint`;
- `domain-modeling`;
- `test-writing`.