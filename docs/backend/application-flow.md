# Application Flow

## 1. Purpose

This document describes how application requests are processed in the BoostHub Backend.

It covers:

- HTTP Endpoint responsibilities;
- Wolverine message dispatching;
- Command and Query processing;
- FluentValidation integration;
- Handler responsibilities;
- Dependency Injection;
- Interaction with Domain and persistence;
- Result handling;
- Persistence pipeline;
- Transaction boundaries.

The document describes the established application flow and must remain consistent with the actual Backend implementation.

## 2. Application Flow Overview

The Backend uses ASP.NET Core Minimal APIs and Wolverine to process application requests.

The general request flow is:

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
Validation Pipeline
     |
     v
Handler
     |
     +------> Domain
     |
     +------> Repositories
     |
     +------> Queries
     |
     +------> Application Services
     |
     v
Handler Result
     |
     v
Endpoint
     |
     v
HTTP Response
```

The Endpoint is responsible for receiving HTTP input and dispatching the corresponding Command or Query.

Wolverine resolves and invokes the appropriate Handler through its message processing pipeline.

The Handler executes one application use case and coordinates the required operations.

The Endpoint translates the application result into an HTTP response.

## 3. Endpoint Responsibilities

Endpoints are implemented using ASP.NET Core Minimal APIs.

Each Endpoint belongs to its corresponding Feature.

An Endpoint is responsible for:

- Defining the HTTP route;
- Declaring the HTTP method;
- Defining authentication and authorization requirements;
- Receiving HTTP input;
- Performing HTTP-specific binding;
- Dispatching a Command or Query through Wolverine;
- Translating the application result into an HTTP response.

Endpoints must remain thin.

They must not contain:

- Business use-case logic;
- Domain state transitions;
- Repository coordination;
- Database access;
- Application workflows that belong in Handlers.

An Endpoint should primarily translate between HTTP and the application layer.

### 3.1. Command Dispatching

Commands represent operations that change application state.

An Endpoint dispatches a Command through Wolverine.

Example:

```csharp
public sealed class CreateExampleEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/example", Handle)
            .RequireAuthorization();
    }

    private static async Task<IResult> Handle(
        CreateExampleRequest request,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        var command = new CreateExampleCommand(request.Name);

        var result = await bus.InvokeAsync<ResultBase>(
            command,
            cancellationToken);

        return result.ToHttpResult();
    }
}
```

The example illustrates the general responsibility boundary. Actual return types, extension methods, and Endpoint conventions must follow the existing implementation.

### 3.2. Query Dispatching

Queries represent read-only operations.

An Endpoint dispatches a Query through Wolverine and returns its result.

Queries must not modify application state.

The Endpoint should not perform database queries directly.

## 4. Wolverine Pipeline

Wolverine is responsible for dispatching Commands and Queries to their corresponding Handlers.

The application uses Wolverine as the application message dispatching mechanism.

Its responsibilities include:

- Handler resolution;
- Dependency Injection;
- Message dispatching;
- Validation middleware integration;
- Configured persistence pipeline behavior.

### 4.1. Handler Resolution

Handlers are resolved through the application's Dependency Injection configuration.

The application uses the established Handler registration and discovery mechanism.

Handlers must not be manually instantiated.

Dependencies must be provided through constructor injection.

### 4.2. Validation Pipeline

FluentValidation is integrated into Wolverine.

Registered Validators are executed automatically as part of the message processing pipeline before the corresponding Handler executes.

The expected flow is:

```text
Command / Query
      |
      v
Wolverine
      |
      v
Registered Validators
      |
      v
Validation Result
      |
      +---- Invalid ----> Validation Failure
      |
      v
Handler
```

Handlers must not manually invoke their registered Validators.

Validation rules must be implemented in the appropriate Validator.

Domain invariants must remain enforced by the Domain Model regardless of application-level validation.

Detailed validation responsibilities are described in `docs/backend/validation.md`.

### 4.3. Command Persistence Policy

Wolverine is configured with a `SaveChangesPolicy`.

For successful Command processing, the policy adds a `SaveChangesAction` to the Wolverine pipeline.

This action persists pending EF Core changes after successful Command execution, according to the configured pipeline behavior.

Consequently, ordinary Command Handlers must not manually call:

```csharp
await unitOfWork.SaveChangesAsync(cancellationToken);
```

The Handler performs the required state changes through the appropriate application and Domain abstractions.

The configured Wolverine pipeline is responsible for saving those changes.

Do not introduce additional manual persistence calls into ordinary Command Handlers.

The persistence mechanism and its configuration are described in `docs/backend/persistence.md`.

## 5. Handler Responsibilities

A Handler represents one application use case.

It coordinates the operations required to execute that use case.

A Handler may:

- Receive a Command or Query;
- Use repositories;
- Use query abstractions;
- Coordinate Aggregate Roots;
- Invoke application services;
- Perform application-level authorization checks where appropriate;
- Return an application result.

A Handler must not become a general-purpose service containing unrelated use cases.

### 5.1. One Handler per Use Case

Each Command or Query must have a corresponding Handler responsible for its execution.

A Handler should implement one cohesive application operation.

For example:

- `CreateBoosterHandler`;
- `ApproveBoosterApplicationHandler`;
- `CreateBoostRequestHandler`;
- `AcceptOfferHandler`;
- `GetOrderByIdHandler`.

Do not combine unrelated use cases into one Handler.

### 5.2. No Handler-to-Handler Calls

A Handler must not invoke another Handler directly.

A Handler must also not dispatch another Handler through Wolverine merely to reuse its implementation.

This rule applies to both direct method calls and indirect message dispatching.

For example, avoid:

```csharp
await bus.InvokeAsync<SomeResult>(
    new AnotherCommand(...),
    cancellationToken);
```

when the intention is simply to reuse another Handler's business logic.

If multiple use cases require shared behavior, extract the genuinely reusable operation into an appropriate Domain method, application service, or other established abstraction.

The resulting abstraction must represent a meaningful responsibility rather than merely wrapping another Handler.

### 5.3. Domain Interaction

Handlers coordinate Domain operations.

They must not duplicate business rules that belong to Aggregate Roots or other Domain objects.

State changes must be performed through the appropriate Domain methods.

Changes to dependent Entities must be performed through their owning Aggregate Root.

The Handler is responsible for coordinating the use case, not bypassing Domain invariants.

### 5.4. Cross-Aggregate Operations

A use case may involve multiple Aggregates.

The Handler coordinates such operations through the appropriate application abstractions.

One Aggregate must not directly modify another Aggregate's internal state.

Each Aggregate remains responsible for preserving its own invariants.

### 5.5. Application Services

Application services may be used for reusable application-level operations.

They should be introduced when a responsibility:

- Is shared by multiple use cases;
- Requires coordination that does not belong to a single Aggregate;
- Represents a meaningful application-level operation;
- Cannot be expressed clearly through existing application abstractions.

Do not introduce services solely to move a few lines of code out of a Handler.

Do not use an application service as a wrapper around another Handler.

## 6. Command and Query Responsibilities

### 6.1. Commands

Commands represent requests to perform an operation that may change application state.

Examples:

- Creating an Account;
- Creating a Booster;
- Approving a Booster Application;
- Creating a Boost Request;
- Accepting an Offer;
- Creating an Order.

Commands are processed by Handlers.

A successful Command may result in persistence through the configured Wolverine `SaveChangesPolicy`.

Commands should contain the input required to execute the corresponding use case.

They should not contain application execution logic.

### 6.2. Queries

Queries represent read-only requests for application data.

Examples:

- Retrieving the current user's profile;
- Listing Boost Requests;
- Retrieving an Order;
- Listing Booster Applications.

Queries are processed by Handlers.

Query Handlers use the appropriate query abstractions to retrieve data.

Queries must not modify persistent state.

Read operations should return data shaped for their intended use case rather than exposing persistence implementation details.

### 6.3. Command and Query Separation

Commands and Queries have different responsibilities.

Commands coordinate state changes.

Queries retrieve application data.

Do not combine unrelated write and read operations into one message merely to reduce the number of files.

Use the appropriate message type for the intended operation.

## 7. Dependency Injection

Dependencies are provided through constructor injection.

A Handler declares the dependencies required for its use case.

Example:

```csharp
public sealed class CreateExampleHandler(
    IExampleRepository repository)
{
    public async Task<ResultBase<Guid>> Handle(
        CreateExampleCommand command,
        CancellationToken cancellationToken)
    {
        // Application use-case logic
    }
}
```

The example illustrates constructor injection only. Actual dependencies must reflect the current application design.

Ordinary Command Handlers must not inject `IUnitOfWork` solely to call `SaveChangesAsync`. Persistence is handled by the configured Wolverine `SaveChangesPolicy`.

Do not introduce service locators or resolve dependencies manually inside Handlers.

Do not inject dependencies that are not used.

Do not introduce abstractions for dependencies that are already represented by appropriate existing interfaces.

### 7.1. Dependency Registration

Application dependencies are registered through the established Bootstrap and adapter registration mechanisms.

New services, repositories, and other application components must follow the existing registration conventions.

Do not introduce alternative registration mechanisms without a concrete architectural reason and approval.

## 8. Result Handling

The application uses Result abstractions to represent expected application outcomes.

Handlers should return the appropriate `ResultBase` type.

The exact generic or non-generic result type depends on whether the use case returns data.

### 8.1. Successful Results

When a use case succeeds, the Handler returns a successful result.

For example:

```csharp
return ResultBase<Guid>.Success(entity.Id);
```

The example is illustrative; use the actual factory methods and result conventions present in the project.

### 8.2. Expected Failures

Expected application failures should be represented through the appropriate error result.

Examples include:

- Entity not found;
- Operation not permitted;
- Invalid application state;
- Business operation rejected by an application-level rule.

Do not use exceptions as a replacement for ordinary expected application failures.

### 8.3. Domain Exceptions

Domain invariant violations are represented through Domain Exceptions.

The Domain Model is responsible for enforcing its own invariants.

Domain Exceptions propagate to the application's exception-handling infrastructure.

Do not catch Domain Exceptions merely to convert them into arbitrary application errors.

### 8.4. HTTP Translation

The Endpoint layer translates application results into HTTP responses through the established result-to-HTTP mapping extensions.

Handlers must not return ASP.NET Core `IResult` or other HTTP-specific response types.

Application use cases must remain independent of HTTP response construction.

Detailed error handling is documented in `docs/backend/error-handling.md`.

## 9. Persistence and Transactions

### 9.1. Ordinary Persistence

For ordinary Command processing:

1. The Handler executes the use case.
2. The Handler performs the required Domain state changes.
3. The Handler returns its result.
4. Wolverine evaluates the configured persistence policy.
5. The configured `SaveChangesAction` persists pending changes for successful Command processing.

Handlers must not manually call `SaveChangesAsync` for ordinary Command operations.

The application must use the existing persistence abstractions and Wolverine configuration rather than introducing a second persistence lifecycle.

### 9.2. Transaction Boundaries

Transactions must protect operations that require atomic persistence.

The transaction boundary must correspond to the actual use case requirements.

When a use case requires multiple related persistence operations to succeed or fail together, the transaction must encompass those operations.

Do not assume that every operation requires an explicitly created transaction.

Do not assume that a transaction is automatically created merely because a Handler uses multiple repositories.

The actual transaction behavior depends on the configured infrastructure and persistence pipeline.

Before introducing explicit transaction handling:

1. Inspect the current Wolverine configuration.
2. Inspect the existing transaction-related abstractions.
3. Identify the atomicity requirements of the use case.
4. Follow the established transaction mechanism.
5. Avoid introducing unsupported Unit of Work methods or transaction abstractions.

The current `IUnitOfWork` abstraction exposes `SaveChangesAsync`. Do not assume that it provides an `ExecuteInTransactionAsync` method.

Detailed persistence rules are documented in `docs/backend/persistence.md`.

## 10. Cancellation

Handlers and asynchronous application operations should accept and propagate `CancellationToken`.

Pass the token to asynchronous dependencies whenever supported.

Do not ignore cancellation without a valid reason.

Example:

```csharp
public async Task<ResultBase<Guid>> Handle(
    CreateExampleCommand command,
    CancellationToken cancellationToken)
{
    var entity = await repository.GetByIdAsync(
        command.Id,
        cancellationToken);

    // Remaining application logic
}
```

Use the cancellation token provided by Wolverine or the calling application pipeline.

## 11. Application Flow Rules Summary

The following rules are mandatory:

1. Endpoints handle HTTP concerns and dispatch Commands or Queries.
2. Wolverine dispatches messages to their corresponding Handlers.
3. Registered FluentValidation Validators run through the Wolverine validation pipeline.
4. Each Handler represents one cohesive application use case.
5. Handlers must not invoke other Handlers directly or through Wolverine.
6. Handlers coordinate Domain operations through the appropriate abstractions.
7. Changes to dependent Entities must go through their owning Aggregate Root.
8. Handlers must not duplicate Domain business rules.
9. Queries must remain read-only.
10. Expected application failures must use the established Result abstractions.
11. Domain invariant violations must remain represented by Domain Exceptions.
12. HTTP-specific response construction belongs to Endpoints.
13. Ordinary successful Command persistence is handled by the configured Wolverine `SaveChangesPolicy`.
14. Handlers must not manually call `SaveChangesAsync` for ordinary Command operations.
15. Transaction handling must follow the actual infrastructure configuration and use case requirements.
16. Dependencies must be provided through constructor injection.
17. Asynchronous operations must propagate cancellation tokens where supported.

## 12. Related Documentation

| Document | Responsibility |
|---|---|
| `docs/architecture.md` | Overall Backend architecture and project boundaries |
| `docs/backend/domain-modeling.md` | Aggregate Roots, Entities, Value Objects, and Domain rules |
| `docs/backend/persistence.md` | EF Core, repositories, queries, and persistence |
| `docs/backend/error-handling.md` | Result abstractions, Domain Exceptions, and HTTP error mapping |
| `docs/backend/validation.md` | FluentValidation and Domain validation boundaries |
| `docs/backend/testing.md` | Backend testing infrastructure and conventions |

Related Skills:

- `api-endpoint`;
- `feature-implementation`;
- `domain-modeling`;
- `ef-core-persistence`;
- `test-writing`.