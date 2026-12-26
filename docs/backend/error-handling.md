# Error Handling

## 1. Purpose

This document defines error-handling conventions used in the BoostHub Backend.

It describes:

- Application Result abstractions;
- Domain Exceptions;
- Domain errors;
- Application-level failures;
- HTTP error mapping;
- Exception-handling middleware;
- Error-handling responsibilities across architectural layers.

The goal is to handle expected application failures consistently while preserving the distinction between business rules, application workflows, and unexpected technical errors.

## 2. Error Handling Overview

BoostHub uses two primary mechanisms for representing failures:

1. `ResultBase` for expected application outcomes.
2. `DomainException` for violations of Domain invariants.

The general flow is:

```text
                  Application Operation
                          |
              +-----------+-----------+
              |                       |
              v                       v
       Expected Failure        Domain Invariant
              |                       |
              v                       v
         ResultBase             DomainException
              |                       |
              v                       v
          Endpoint             Exception Middleware
              |                       |
              v                       v
        HTTP Response             HTTP Response
```

Unexpected technical exceptions are handled by the application's exception-handling infrastructure.

Do not use exceptions as a general replacement for ordinary application Result failures.

## 3. Result Abstractions

The application uses `ResultBase` to represent successful and unsuccessful application operations.

A Result communicates the outcome of a use case without requiring the caller to handle an exception for every expected failure.

Use the appropriate Result type depending on whether the operation returns data.

### 3.1. Result Without Data

Use a non-generic Result when the operation does not need to return a value.

Examples:

- Approving an application;
- Rejecting an application;
- Updating a status;
- Completing an operation.

### 3.2. Result With Data

Use a generic Result when the operation returns data.

Examples:

- Creating an Entity and returning its identifier;
- Retrieving an application resource;
- Returning the result of an operation.

Use the established Result factory methods and error representation already implemented in the project.

Do not introduce alternative Result abstractions for individual Features.

## 4. Expected Application Failures

Expected failures should be represented through the appropriate Result abstraction.

Examples include:

- Requested resource does not exist;
- Current user does not own the requested resource;
- User does not have permission to perform the operation;
- Operation is unavailable in the current application state;
- A requested business operation cannot be completed.

The appropriate layer should determine and return the failure.

### 4.1. Handler Responsibilities

Handlers are responsible for returning expected application failures when a use case cannot be completed.

For example, when a repository lookup returns no Entity, the Handler may return the corresponding application error.

Conceptually:

```csharp
var entity = await repository.GetByIdAsync(
    command.Id,
    cancellationToken);

if (entity is null)
    return ResultBase<Guid>.Failure(ExampleErrors.NotFound);
```

The example is illustrative. Use the actual Result factory methods and error types available in the project.

Handlers must not convert every failure into a generic error.

Return the most appropriate existing error for the situation.

### 4.2. Application Authorization Failures

Authorization failures may occur at different levels.

HTTP authentication and authorization requirements belong to the Endpoint and authorization infrastructure.

Application-level access checks may be required when a use case depends on resource ownership or other business context.

For example, an authenticated user may attempt to modify an Order that belongs to another Account.

The Handler must perform the necessary ownership check through the appropriate application abstractions.

Do not rely exclusively on route-level authorization for resource-specific ownership rules.

## 5. Domain Errors and Domain Exceptions

Domain errors belong to the Domain project.

They represent invalid Domain operations or violations of Domain invariants.

Domain Exceptions are used to report these violations.

Examples include:

- Creating an Entity with invalid required values;
- Constructing an invalid Value Object;
- Performing an illegal state transition;
- Violating an Aggregate invariant.

### 5.1. Error Ownership

Domain errors must be grouped by their owning Aggregate.

For example:

```text
Core.Domain/
├── Account/
│   ├── AccountEntity.cs
│   └── AccountErrors.cs
├── Booster/
│   ├── BoosterEntity.cs
│   └── BoosterErrors.cs
└── Order/
    ├── OrderEntity.cs
    └── OrderErrors.cs
```

Errors related to dependent Entities belong to the owning Aggregate's error definitions.

Do not create independent error groups for dependent Entities.

### 5.2. Throwing Domain Exceptions

Throw a Domain Exception when an operation would violate a Domain invariant.

Example:

```csharp
public void Activate()
{
    if (Status != AccountStatus.Pending)
        throw new DomainException(AccountErrors.InvalidStatusTransition);

    Status = AccountStatus.Active;
}
```

The example illustrates the intended behavior.

Do not throw Domain Exceptions for ordinary conditions that should be handled as expected application failures.

### 5.3. Domain Exceptions Must Not Be Silently Ignored

Do not catch Domain Exceptions merely to:

- Continue an invalid operation;
- Return an unrelated error;
- Hide a broken Domain invariant;
- Replace a meaningful Domain error with a generic failure.

If a Domain Exception is caught intentionally, there must be a clear architectural reason for doing so.

## 6. Error Responsibility Boundaries

Each architectural layer has a specific responsibility.

| Layer | Responsibility |
|---|---|
| Endpoint | HTTP-specific errors and result-to-response translation |
| FluentValidation | Request and command/query validation |
| Handler | Expected application and use-case failures |
| Domain | Domain invariant violations |
| Repository | Persistence operations and persistence-specific failures |
| Middleware | Unhandled exceptions and centralized exception handling |

### 6.1. Endpoint

Endpoints translate application results into HTTP responses.

They must not implement business error handling independently for every Feature.

Use the established result-to-HTTP mapping extensions.

### 6.2. FluentValidation

Validators report invalid request or message input through the configured validation pipeline.

They must not replace Domain invariant enforcement.

Detailed rules are documented in `docs/backend/validation.md`.

### 6.3. Handler

Handlers determine whether an application use case can proceed.

They return expected failures through `ResultBase`.

They must not return HTTP-specific errors or response objects.

### 6.4. Domain

The Domain Model protects its invariants.

It reports invalid Domain operations through `DomainException`.

It must not depend on HTTP status codes or application response types.

### 6.5. Repository

Repositories are responsible for persistence operations.

They must not silently convert unexpected database failures into unrelated application errors.

A missing Entity may be represented by a nullable lookup result when that is the established repository contract.

Other persistence failures should be handled according to the actual infrastructure and error-handling configuration.

### 6.6. Middleware

The application's exception-handling middleware provides centralized handling for unhandled exceptions.

It is responsible for converting exceptions that reach the HTTP pipeline into appropriate HTTP error responses.

Do not duplicate global exception-handling logic inside individual Endpoints.

## 7. HTTP Error Mapping

Application Results are translated into HTTP responses through the established mapping extensions.

The mapping layer is responsible for converting application outcomes into the corresponding HTTP representation.

Handlers must not depend on HTTP status codes.

For example, a Handler should return an application error rather than constructing a `BadRequest`, `NotFound`, or `Forbid` HTTP result directly.

The Endpoint performs the translation.

### 7.1. Consistent Mapping

The same application error must produce consistent HTTP behavior wherever it is used.

Do not introduce custom error-to-status mappings in individual Endpoints without an established requirement.

When adding a new error:

1. Define it in the appropriate layer.
2. Ensure it has the correct ownership.
3. Verify that the existing HTTP mapping handles it correctly.
4. Add or update tests for the expected HTTP response.

Do not assume an HTTP status code for a new error without inspecting the existing mapping implementation.

## 8. Unexpected Exceptions

Unexpected exceptions represent failures that were not handled as ordinary application outcomes.

Examples may include:

- Database connectivity failures;
- Unexpected EF Core exceptions;
- Configuration errors;
- Programming errors;
- Unexpected external dependency failures.

Do not catch broad exceptions merely to return a generic successful or failed Result.

Unexpected failures should reach the appropriate centralized exception-handling infrastructure unless a specific recovery mechanism exists.

### 8.1. Logging

Unexpected exceptions should be logged through the established logging infrastructure.

Logging must preserve useful diagnostic information.

Do not expose:

- Internal exception details;
- Stack traces;
- Database implementation details;
- Sensitive information;
- Credentials or tokens.

These details must not be included in public HTTP error responses.

## 9. Error Handling Rules Summary

The following rules are mandatory:

1. Use `ResultBase` for expected application failures.
2. Use the appropriate generic Result when a use case returns data.
3. Use the non-generic Result when a use case does not return data.
4. Use `DomainException` for Domain invariant violations.
5. Domain errors belong to the owning Aggregate.
6. Errors related to dependent Entities belong to their Aggregate's error definitions.
7. Handlers return application failures through Result abstractions.
8. Domain Entities must not depend on HTTP response types.
9. Handlers must not return HTTP-specific response types.
10. Endpoints translate application Results into HTTP responses.
11. Resource ownership checks must be performed at the appropriate application boundary.
12. Validators handle input validation, not all Domain invariants.
13. Repositories must not hide unexpected persistence failures.
14. Unhandled exceptions must be processed by centralized exception-handling infrastructure.
15. Public HTTP responses must not expose internal exception details.
16. Do not introduce duplicate error-handling mechanisms for individual Features.

## 10. Related Documentation

| Document | Responsibility |
|---|---|
| `docs/architecture.md` | Overall Backend architecture and project boundaries |
| `docs/backend/application-flow.md` | Endpoint, Wolverine, Handler, and application execution flow |
| `docs/backend/domain-modeling.md` | Aggregate Roots, Entities, Value Objects, and Domain rules |
| `docs/backend/persistence.md` | EF Core, repositories, queries, and persistence |
| `docs/backend/validation.md` | FluentValidation and Domain validation boundaries |
| `docs/backend/testing.md` | Backend testing infrastructure and conventions |

Related Skills:

- `feature-implementation`;
- `domain-modeling`;
- `api-endpoint`;
- `test-writing`.