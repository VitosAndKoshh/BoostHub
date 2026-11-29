---
name: feature-implementation
description: Implement or extend backend features in BoostHub Core.Features, following the established architecture, feature conventions, application flow, domain behavior, persistence abstractions, Wolverine dispatching, transaction ownership, validation, and error handling. Use when creating a new backend feature or modifying an existing feature's use case.
---

# Feature Implementation

## Purpose

This Skill defines how to implement new backend Features and extend existing Features in BoostHub.

The objective is to deliver complete, maintainable, production-minded implementations that follow the established architecture and project conventions.

A Feature must not be reduced to the smallest implementation that merely makes its primary operation work.

A successful happy path is necessary, but it is not sufficient. Implement the relevant validation, error handling, domain rules, persistence behavior, authorization, and edge cases required by the use case.

The goal is appropriate implementation quality, not maximum code volume or unnecessary abstraction.

## 1. Context and Preparation

Before implementing a Feature:

1. Read `AGENTS.md`, `README.md`, and `architecture.md` if they have not already been reviewed during the current task or may have changed.
2. Read the relevant backend documentation:
   - `docs/backend/validation.md`
   - `docs/backend/error-handling.md`
   - `docs/backend/domain-modeling.md`
   - `docs/backend/application-flow.md`
   - `docs/backend/persistence.md`
3. Read this Skill and other directly relevant Skills.
4. Inspect the existing implementation patterns in the affected Feature and neighboring Features.
5. Inspect relevant Domain Entities, Value Objects, Application ports, Repository contracts, Query contracts, Validators, Services, and persistence configurations.
6. Identify the complete execution flow and architectural boundaries involved.

### Avoiding Redundant Inspection

- Reuse information already obtained during the current task.
- Do not reread documents or reinspect files whose contents are already known and remain relevant.
- Do not repeat successful builds or verification commands when no relevant code has changed.
- Revisit previously inspected files only when a dependency, requirement, or implementation detail makes it necessary.
- Prefer targeted inspection over exploring unrelated parts of the repository.

Do not start implementation if a material architectural or business decision is unclear.

Ask the user for clarification rather than inventing requirements or silently choosing a design that changes established conventions.

## 2. Feature Design

Before writing code, understand the requested functionality as a complete application use case.

Identify:

- Its purpose and expected behavior.
- Whether it belongs to an existing Feature or requires a new one.
- Its entry point, such as an HTTP Endpoint or another established application entry point.
- Its Command or Query.
- Its Handler and required dependencies.
- Its input validation requirements.
- Its Domain operations and invariants.
- Its Application ports and persistence requirements.
- Its expected success result.
- Its possible failure scenarios.
- Its authorization requirements.
- Its transaction boundaries.
- Its logging requirements.
- Its interaction with other Features, if applicable.

Do not assume every Feature requires every component.

For example:
- A read-only Query does not require a transaction.
- A Command without externally supplied input may not require a dedicated Validator.
- A use case that does not expose an HTTP endpoint does not require an Endpoint.
- A simple operation does not require a Service if its logic belongs naturally in the Handler or Domain Entity.

Choose components according to their actual responsibilities.

Before implementation, ensure that the proposed design respects dependency boundaries and does not introduce unnecessary project references or circular dependencies.

## 3. Feature Structure

Features are located in `Core.Features`.

Each Feature owns the application use cases and related components required for its functionality.

Before creating a new Feature, inspect existing Features and determine whether the functionality can be implemented within an existing one.

### 3.1. Established Components

Depending on the use case, a Feature may contain:

- Endpoint
- Handler
- Command
- Query
- Validator
- Projection
- Mapper
- Request
- Response
- Service
- Query contract (`IQueries`)

These components are optional and must be created only when required.

Follow the actual directory and naming conventions of existing Features.

### 3.2. Structural Restrictions

Agents may create new Features when required.

Inside an existing or new Feature, agents may create only components consistent with the established Feature structure.

Do not introduce new structural elements outside the established Feature, Queries, or Repository areas without explicit user approval.

Examples requiring approval:

- New top-level directories.
- New architectural layers.
- New shared infrastructure directories.
- New groups of cross-cutting components.
- New abstractions that change the existing project organization.

If a new structural element is necessary:

1. Stop before implementing it.
2. Explain why it is needed.
3. Describe the problem it solves.
4. Identify its proposed location.
5. Explain the dependencies it introduces.
6. Wait for user approval.

## 4. Implementation Quality

Implement complete use cases rather than minimal happy-path solutions.

### 4.1. Commands and Queries

Use the established separation:

- A Command represents an operation that changes application or Domain state.
- A Query represents an operation that retrieves data without changing application or Domain state.

Commands and Queries must contain the input required by their corresponding use case.

Do not introduce HTTP-specific types or dependencies into Commands or Queries.

Do not create unnecessary nested Commands or Queries when a direct Domain operation or existing Application abstraction is sufficient.

### 4.2. Handlers

Handlers coordinate individual application use cases.

A Handler must:

- Receive dependencies through constructor injection.
- Coordinate the operations required by its use case.
- Use Repository abstractions for Domain Entity access and modifications.
- Use Feature Query contracts for database read operations.
- Use Services for reusable application logic when necessary.
- Use `IUnitOfWork` when persistence changes must be saved or executed transactionally.
- Propagate failures correctly.
- Respect cancellation tokens.
- Return the appropriate result.

Keep each Handler focused on one meaningful application operation.

Do not place unrelated reusable business logic inside Handlers.

#### Handler-to-Handler Restrictions

Handlers must not invoke other Handlers, either directly or through Wolverine.

When a use case requires multiple operations, coordinate them within a single Handler.

If logic must be reused across multiple use cases, extract that logic into a Service.

Do not use Wolverine dispatching as a way to bypass this restriction.

This rule also applies when multiple operations must participate in the same transaction.

### 4.3. Services

Services contain reusable application logic shared across multiple use cases.

Create a Service when:
- The same application logic is required by multiple Handlers.
- Extracting reusable logic makes the Handler clearer.
- A specific application responsibility should be separated from use case orchestration.

Current Feature Services follow these conventions:

- Concrete classes without corresponding interfaces.
- Scoped lifetime.
- Reflection-based dependency injection registration.

Do not create a Service merely to move a small amount of code out of a Handler.

Do not use Services to hide or replace another complete Handler execution flow.

### 4.4. Validation

Use FluentValidation for appropriate application input validation.

Consider:

- Required values.
- Empty or whitespace-only strings.
- String length and format constraints.
- Numeric ranges.
- Allowed enum values.
- Collection constraints.
- Cross-field validation.
- Other constraints relevant to the use case.

Rules:

- Create Validators inside the corresponding Feature.
- Create a Validator only when meaningful validation is required.
- Do not duplicate Domain invariants unnecessarily.
- Do not rely exclusively on Domain factories to validate all incoming application input.
- Do not use Validators as a replacement for Domain integrity.
- Follow established validation conventions and error handling.

Wolverine automatically executes registered FluentValidation Validators through its validation pipeline.

Do not invoke FluentValidation manually from Handlers.

Domain Entities and Value Objects must independently enforce their own invariants.

See `validation.md` for detailed validation rules.

### 4.5. Domain Integrity

Business rules belong in the Domain model.

Rules:

- Use static `Create` factories to create Domain Entities and Value Objects.
- Use Domain behavior methods to perform Entity state changes.
- Preserve encapsulation.
- Enforce Domain invariants independently of Application validation.
- Keep Value Objects fully immutable.
- Avoid exposing mutable collections or unrestricted setters.
- Do not bypass Domain methods by directly manipulating Entity state from Handlers.
- Do not move business rules into Endpoints, Validators, or persistence configurations merely for convenience.

When an operation violates a Domain invariant, the corresponding Domain object must throw a `DomainException` containing the appropriate Domain Error.

Application Handlers coordinate use cases. They must not become containers for Domain logic.

Follow the `domain-modeling` Skill for detailed Entity, Value Object, and Domain Error rules.

### 4.6. Error Handling

Use the established Result and error abstractions.

Rules:

- Represent expected Application-level failures through `ResultBase` or `ResultBase<T>`.
- Use established Domain Errors for Domain invariant violations.
- Preserve established error codes and response conventions.
- Propagate failed Results correctly.
- Do not silently ignore failed Results.
- Do not convert meaningful errors into generic failures.
- Do not use exceptions for ordinary Application control flow.
- Do not catch exceptions unless the current layer can meaningfully handle, translate, or enrich them.
- Do not swallow unexpected exceptions.
- Avoid redundant error handling when existing middleware or infrastructure already handles the situation.

Consider relevant failure scenarios:

- Missing entities.
- Duplicate records.
- Invalid relationships.
- Invalid state transitions.
- Unauthorized operations.
- Conflicting operations.
- Failed persistence operations.

Do not invent new error abstractions or HTTP response formats when established conventions already cover the scenario.

See `error-handling.md` for detailed error handling rules.

### 4.7. Logging and Observability

Use the standard `ILogger<T>` abstraction when logging provides meaningful operational value.

Consider logging:

- Important application operations.
- Significant state transitions.
- Unexpected failures.
- Missing or inconsistent application state.
- Important persistence or integration failures.

Logging should:

- Include useful contextual identifiers when available, such as `UserId`, `OrderId`, or other relevant Entity identifiers.
- Use structured message templates rather than string interpolation.
- Use appropriate log levels.
- Avoid logging the same failure repeatedly at multiple layers.
- Avoid logging expected business outcomes as errors.
- Never expose passwords, password hashes, access tokens, refresh tokens, secrets, or other sensitive information.

Do not add meaningless logs merely to increase the number of log statements.

The current project uses standard `ILogger<T>`. Do not introduce Serilog or another logging framework without explicit approval.

## 5. Persistence and Transactions

Follow the established persistence architecture.

### 5.1. Persistence Abstractions

Rules:

- Use Application ports and abstractions rather than depending directly on EF Core or PostgreSQL from application Features.
- Use existing Repository contracts for Domain Entity access and modifications.
- Use Feature-owned Query contracts for database read operations.
- Do not introduce generic CRUD repositories.
- Do not introduce universal persistence abstractions without a concrete need.
- Do not use `AppDbContext` directly inside Handlers.
- Do not implement database queries inside Handlers.

Each Entity has its own Repository contract and implementation.

Query contracts and Projections belong to their respective Features. Their implementations belong in `Adapters.Outbound.Postgres`.

### 5.2. Query Implementation

When a use case requires database reads:

1. Define the Query contract inside the corresponding Feature.
2. Define a Feature-specific Projection when required.
3. Implement the Query contract in `Adapters.Outbound.Postgres`.
4. Use EF Core and LINQ Query Syntax.
5. Apply filtering and sorting before pagination.
6. Return the Projection or `PagedResult<T>` as appropriate.

Rules:

- Use LINQ Query Syntax.
- Do not use LINQ Method Syntax for database query construction.
- Keep filtering, sorting, and pagination inside the persistence query.
- Use `AsNoTracking` for read operations where appropriate.
- Follow existing pagination conventions.

A Projection is both the read model and response model. Do not introduce another DTO mapping layer without a concrete requirement.

### 5.3. Transaction Ownership

Transaction management is performed manually by the Handler through `IUnitOfWork`.

For a single database save operation, use:

```csharp
await unitOfWork.SaveChangesAsync(cancellationToken);
```

For multiple operations that must be executed atomically, use:

```csharp
await unitOfWork.ExecuteInTransactionAsync(
    async ct =>
    {
        // Database operations
    },
    cancellationToken);
```

`ExecuteInTransactionAsync` automatically calls `SaveChangesAsync` after the delegate completes successfully.

Do not call `SaveChangesAsync` separately inside the transaction delegate.

The transaction is committed on success and rolled back when an exception occurs.

The implementation may use EF Core execution strategies to retry transient failures. Therefore, the transaction delegate may execute more than once.

Do not perform non-idempotent external side effects inside retryable transaction callbacks.

Do not introduce unnecessary transactions for operations that do not require them.

See `persistence.md` for detailed persistence and transaction conventions.

## 6. Wolverine and Application Flow

Wolverine is used as the internal dispatcher between HTTP Endpoints and Handlers.

Follow the existing dispatching mechanism.

Rules:

- Dispatch Commands and Queries through Wolverine from their established entry points.
- Keep Handlers focused on individual use cases.
- Respect cancellation tokens.
- Allow the configured validation pipeline to execute automatically.
- Do not introduce a second dispatcher abstraction.
- Do not manually invoke Handlers when the established architecture expects Wolverine dispatch.
- Do not call another Handler through Wolverine.
- Do not split a use case into multiple Handlers merely to increase the number of classes.

A multi-step use case must be coordinated within one Handler.

Reusable logic should be extracted into Services rather than implemented through Handler-to-Handler calls.

Wolverine is not currently used for RabbitMQ or external message broker communication. Do not assume that broker integration exists.

## 7. HTTP Endpoints and API Contracts

When a Feature exposes functionality through HTTP, follow the established Minimal API conventions.

### 7.1. Endpoint Responsibilities

Each Endpoint must implement `IEndpoint` and be located inside its corresponding Feature.

Endpoints are responsible for:

- Defining HTTP routes and methods.
- Binding HTTP request parameters.
- Applying authentication and authorization requirements.
- Dispatching Commands or Queries through Wolverine.
- Converting results into HTTP responses.
- Providing accurate OpenAPI metadata.

Keep Endpoints thin.

Do not implement business logic or persistence operations inside Endpoints.

### 7.2. HTTP Dependencies

HTTP-specific types from `Adapters.Inbound.Http` may be used only inside Endpoint classes within `Core.Features`.

Handlers, Commands, Queries, Validators, Projections, Services, and other Feature components must not depend on HTTP adapter types.

Do not introduce HTTP dependencies into application use case contracts.

### 7.3. Routes and Responses

Follow the established API route convention:

`/api/v1/`

This is a route segment convention, not a separate API versioning framework.

Use the existing response conventions:

- Successful responses generally use HTTP 200.
- Responses with data return a Projection or `PagedResponse<T>`, as appropriate.
- Do not introduce new response wrappers or status code conventions without a concrete requirement.

Use existing Result-to-HTTP mapping through `ResultExtensions`.

Do not expose Domain Entities directly as HTTP response models.

Do not introduce additional DTO mapping when a Feature Projection already represents the required response.

### 7.4. Authorization

Apply authorization at the Endpoint level using the established authorization conventions.

These include:

- `RequireAuthorization` for authenticated access.
- `RequireRoles` for role-based access.

When the use case requires resource ownership or other application-specific access checks, enforce them within the appropriate Handler or application logic.

Do not assume that Endpoint authorization alone is sufficient for resource-level access control.

Do not invent authorization policies or bypass the existing authorization implementation.

### 7.5. OpenAPI Metadata

Provide accurate OpenAPI metadata for each HTTP Endpoint.

Include relevant:

- Summary.
- Description.
- Response types.
- Authorization requirements.
- Other metadata required by the established conventions.

Do not document behavior that the implementation does not actually provide.

Follow the `api-endpoint` Skill for detailed Endpoint rules.

## 8. Dependency Injection

Register new dependencies through the established dependency injection mechanisms.

Current conventions:

- Feature Handlers are registered with Scoped lifetime through reflection.
- Feature Services are registered with Scoped lifetime through reflection.
- Query implementations are registered by the PostgreSQL adapter through reflection.
- Repository implementations are registered by the PostgreSQL adapter through reflection.
- Application ports are defined in their owning Application abstractions.
- Infrastructure implementations are registered by their respective adapters.

Rules:

- Respect project ownership and dependency boundaries.
- Use appropriate service lifetimes.
- Avoid duplicate registrations.
- Do not register implementations in unrelated projects merely for convenience.
- Follow established naming conventions so reflection-based registration can discover implementations.
- Do not introduce service locators or manual service resolution as a substitute for dependency injection.

Adding, removing, or updating NuGet packages requires explicit user approval.

## 9. Feature Completeness Review

Before considering implementation complete, review the entire use case.

Use this checklist as a review guide. Apply only items relevant to the Feature.

- [ ] The Feature belongs in the selected location.
- [ ] The implementation follows the established Feature structure.
- [ ] The application flow is complete, not limited to the happy path.
- [ ] Commands and Queries represent the correct operation type.
- [ ] Handlers coordinate use cases without invoking other Handlers.
- [ ] Appropriate input validation exists.
- [ ] Domain invariants are enforced by the Domain model.
- [ ] Expected failures use established Result and Domain Error conventions.
- [ ] Failed operations are propagated correctly.
- [ ] Meaningful structured logging is present where necessary.
- [ ] Sensitive information is not logged.
- [ ] Persistence abstractions are used correctly.
- [ ] Query filtering, sorting, and pagination are implemented at the database level.
- [ ] Transaction ownership and persistence saving are correct.
- [ ] Resource-level authorization is enforced where required.
- [ ] Cancellation tokens are propagated.
- [ ] Required dependencies are registered correctly.
- [ ] HTTP contracts and OpenAPI metadata follow existing conventions, when applicable.
- [ ] No unnecessary abstractions, duplicated logic, or speculative functionality were introduced.

Do not mark an applicable requirement as complete merely because the happy path works.

If an item is not applicable, do not add code solely to satisfy the checklist.

## 10. Verification

After implementation:

1. Review the complete diff.
2. Check for accidental changes outside the requested scope.
3. Verify that project dependency boundaries are respected.
4. Verify that no Handler invokes another Handler.
5. Verify that validation and error handling follow established conventions.
6. Verify persistence and transaction behavior.
7. Run `dotnet build`.
8. Resolve build errors before considering the task complete.
9. Review compiler warnings introduced by the changes.

Running `dotnet build` is mandatory after backend changes and before committing.

Tests are currently absent from the project. Do not introduce a testing strategy or add tests unless explicitly requested or approved.

Do not run Docker, Docker Compose, database migrations, or external infrastructure operations without explicit user approval.

Avoid repeating successful verification when no relevant code has changed.

## 11. Scope Control

Implementation quality does not mean implementing unrelated functionality.

Rules:

- Implement the requested use case completely within its intended scope.
- Do not silently expand the task into adjacent Features.
- Do not introduce speculative future requirements.
- Do not refactor unrelated code.
- Do not add abstractions for hypothetical future use cases.
- Reuse existing infrastructure and conventions where appropriate.
- Do not silently change the architecture or project structure.

If a necessary architectural change exceeds the requested scope, explain why and ask for approval before proceeding.

A smaller implementation is acceptable when it is genuinely sufficient. A deliberately incomplete implementation is not.

## 12. Documentation

Documentation must describe actual implementation behavior.

Do not silently modify project documentation as part of Feature implementation.

If implementation changes documented behavior, architecture, or conventions:

1. Identify the affected documentation files.
2. Explain what information is outdated.
3. Report the required documentation changes.
4. Wait for the appropriate user approval before changing documentation.

Do not describe planned functionality as implemented.

## 13. Completion Report

After implementation, provide a concise but informative report containing:

1. Feature purpose and implemented use cases.
2. Created and modified files.
3. Important implementation decisions.
4. How validation and error handling are handled.
5. How authorization is enforced, when applicable.
6. How persistence and transaction ownership work, when applicable.
7. Build result.
8. Branch name and commit information, if applicable.
9. Pull Request link, if created.
10. Remaining issues or decisions requiring user input.
11. Documentation updates required, if any.

Do not claim that something was verified if it was not.

Do not describe planned functionality as implemented.