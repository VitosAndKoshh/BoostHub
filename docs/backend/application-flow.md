# Application Flow

## 1. General Overview

BoostHub uses a feature-oriented Application flow where each use case is organized within its corresponding Feature.

The application flow is responsible for coordinating the execution of use cases, interacting with persistence abstractions, and returning results to the HTTP layer.

The general request flow is:

1. HTTP request reaches an Endpoint.
2. Endpoint creates or receives the corresponding Command or Query.
3. Endpoint dispatches it through Wolverine.
4. Wolverine executes the validation pipeline, if a Validator is registered.
5. The corresponding Handler processes the use case.
6. Handler interacts with Services, Repositories, Queries, or other Application dependencies.
7. Handler returns a Result or the requested data.
8. Endpoint converts the result into an HTTP response.

## 2. Endpoints

### 2.1. Responsibilities

Endpoints are the entry points for HTTP requests.

They are located inside their respective Features and implement the `IEndpoint` interface.

Each Endpoint is responsible for:
- Defining the HTTP route and method.
- Receiving and binding HTTP request parameters.
- Applying authorization requirements.
- Creating or receiving the corresponding Command or Query.
- Dispatching the request through Wolverine.
- Converting the result into an HTTP response.

Endpoints must not contain business logic or directly implement use case behavior.

### 2.2. HTTP Dependencies

HTTP-specific types and functionality must remain inside Endpoint classes.

Although `Core.Features` references `Adapters.Inbound.Http`, this dependency is restricted to Endpoints.

Handlers, Commands, Queries, Validators, Projections, and other Feature components must not depend on types from `Adapters.Inbound.Http`.

## 3. Commands and Queries

### 3.1. Commands

Commands represent requests to perform operations that may change application or domain state.

Each Command belongs to a specific Feature and is handled by its corresponding Handler.

Commands contain the input data required to execute the operation.

### 3.2. Queries

Queries represent requests to retrieve data without modifying application or domain state.

Each Query belongs to a specific Feature and is handled by its corresponding Handler.

Queries may contain filtering, sorting, and pagination parameters when required.

### 3.3. Validation

Commands and Queries may have corresponding Validators.

FluentValidation is integrated into the Wolverine pipeline, so registered Validators are executed automatically before the Handler.

Detailed validation rules are described in `validation.md`.

## 4. Handlers

### 4.1. Responsibilities

Handlers implement the application logic of individual use cases.

Each Handler is responsible for coordinating the operations required to complete its use case.

Depending on the operation, a Handler may interact with:
- Repositories.
- Queries.
- Services.
- Unit of Work.
- Other Application dependencies.

Handlers should coordinate operations rather than contain unrelated reusable business logic.

### 4.2. Handler-to-Handler Calls

Handlers must not invoke other Handlers, either directly or through Wolverine.

A use case that requires multiple operations must be coordinated within a single Handler.

If some logic needs to be reused across multiple use cases, it should be extracted into a Service.

This restriction helps keep transaction management and use case execution under the control of a single Handler.

### 4.3. Return Values and Errors

Handlers return the result required by their corresponding use case.

For expected application-level errors, Handlers use `ResultBase` or `ResultBase<T>`.

Unexpected exceptions and Domain Exceptions are not converted into Application Results automatically. They propagate to the appropriate exception handling mechanism.

## 5. Services

Services contain reusable application logic shared across multiple use cases.

They are used when functionality should not be duplicated across Handlers.

Current Feature Services:
- Are concrete classes without corresponding interfaces.
- Are registered with Scoped lifetime.
- Are discovered and registered through reflection-based dependency injection.

Services must not be used to hide or replace another complete Handler execution flow.

A Service should represent reusable functionality, not another use case entry point.

## 6. Data Access

Application logic accesses persistence through abstractions rather than directly depending on the database implementation.

Two approaches are used depending on the operation.

### 6.1. Repositories

Repositories are used for operations that modify persisted domain entities.

Repository interfaces are defined in `Core.Application/Ports/Persistence/Repositories`.

Their implementations are located in `Adapters.Outbound.Postgres`.

Each Entity has its own Repository contract and implementation. Generic CRUD repositories are not used.

Handlers use Repositories to retrieve or modify domain entities as part of a use case.

### 6.2. Queries

Queries are used to retrieve data for read operations.

Query interfaces and their corresponding Projections are owned by their respective Features.

Their implementations are located in `Adapters.Outbound.Postgres`.

The Feature owns the query contract and the data shape, while the persistence adapter defines how the data is retrieved.

Query implementations use EF Core and LINQ Query Syntax.

Filtering, sorting, and pagination are applied at the database query level before the results are returned.

Detailed persistence rules are described in `persistence.md`.

## 7. Transactions and Unit of Work

Transaction management is performed manually by Handlers through `IUnitOfWork`.

### 7.1. Single Save Operation

When a use case requires a single database save operation, the Handler uses:

```csharp
await unitOfWork.SaveChangesAsync(cancellationToken);
```

### 7.2. Multiple Operations Within a Transaction

When a use case requires multiple database operations to be executed atomically, the Handler uses:

```csharp
await unitOfWork.ExecuteInTransactionAsync(
    async ct =>
    {
        // Database operations
    },
    cancellationToken);
```

`ExecuteInTransactionAsync` automatically calls `SaveChangesAsync` when the operation completes successfully.

Handlers must not call `SaveChangesAsync` again inside this transaction delegate.

If an exception occurs, the transaction is rolled back. Otherwise, it is committed.

The transaction implementation may use EF Core execution strategies to retry transient failures. Therefore, the transaction delegate may execute more than once and must account for this behavior.

## 8. Wolverine

Wolverine is used as an internal message dispatcher between Endpoints and Handlers.

Its current responsibilities include:
- Dispatching Commands and Queries to their corresponding Handlers.
- Executing registered middleware, including FluentValidation.

Wolverine is not currently used for external message broker communication.

RabbitMQ integration is not part of the current implementation.

## 9. Dependency Injection

Application dependencies are registered through the project's dependency injection configuration.

Feature Handlers and Services are registered with Scoped lifetime through reflection-based registration.

Persistence and other outbound adapter implementations are registered through their respective adapter registration extensions.

Handlers receive their dependencies through constructor injection.

## 10. Architectural Boundaries

The Application flow follows these boundaries:

- Endpoints handle HTTP concerns and dispatch requests.
- Commands and Queries represent use case inputs.
- Handlers coordinate individual use cases.
- Services contain reusable application logic.
- Repositories provide access to domain entities for modification.
- Queries provide read access and return Feature Projections.
- Unit of Work controls persistence and transaction boundaries.
- Outbound adapters implement the persistence and infrastructure abstractions.

These boundaries keep HTTP, application orchestration, domain behavior, and persistence implementation separated according to their responsibilities.