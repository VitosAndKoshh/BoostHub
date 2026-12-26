---
name: feature-implementation
description: Implement or extend backend Features in BoostHub. Coordinates the implementation workflow and delegates HTTP API, Domain modeling, EF Core persistence, and testing details to the corresponding specialized Skills.
---

# Feature Implementation

## Purpose

This Skill defines the general workflow for implementing new backend Features and extending existing Features in BoostHub.

Its responsibility is to coordinate the complete application use case while preserving the established architecture, project conventions, and implementation quality.

This Skill is the primary entry point for Feature implementation.

It coordinates specialized Skills when their responsibilities are involved. It must not duplicate their detailed implementation rules.

A Feature must implement the requested use case completely within its intended scope.

A successful happy path alone is not sufficient. Consider relevant validation, Domain rules, authorization, error handling, persistence behavior, testing, and edge cases.

The objective is appropriate implementation quality, not maximum code volume or unnecessary abstraction.

## 1. Context and Preparation

Before implementing a Feature:

1. Read `AGENTS.md`.
2. Read `README.md` and `docs/architecture.md` when their contents are relevant or may have changed.
3. Read the relevant documentation under `docs/backend/`.
4. Read this Skill.
5. Identify which specialized Skills are relevant and read them before performing the corresponding work.
6. Inspect the existing implementation patterns in the affected Feature and neighboring Features.
7. Inspect the relevant Domain models, Application ports, Repository contracts, Query contracts, and persistence configurations.
8. Inspect existing tests related to the affected use case.
9. Identify the complete execution flow and architectural boundaries involved.

### 1.1. Avoiding Redundant Inspection

- Reuse information already obtained during the current task.
- Do not reread documents or reinspect files whose contents are already known and remain relevant.
- Do not repeat successful builds or verification commands when no relevant code has changed.
- Revisit previously inspected files only when a requirement or implementation detail makes it necessary.
- Prefer targeted inspection over exploring unrelated parts of the repository.

Do not start implementation if a material architectural or business decision is unclear.

Ask the user for clarification rather than inventing requirements or silently choosing a design that changes established conventions.

## 2. Development Modes

Feature implementation must follow the development mode explicitly selected by the user.

The available modes and their exact behavior are defined in:

`docs/development-modes.md`

The modes are:

- `template`
- `full-implementation`
- `guided-implementation`

Rules:

- Do not invent additional development modes.
- Do not treat task categories such as planning or documentation as development modes.
- Do not silently switch the selected mode.
- Do not perform work that the selected mode explicitly excludes.
- Follow the selected mode throughout the task.

If the user has not selected a mode and the current task requires one, ask which mode to use before implementation.

The selected mode controls the implementation workflow and autonomy. It does not replace the technical requirements defined in this Skill or the specialized Skills.

## 3. Specialized Skills Coordination

This Skill coordinates the following specialized Skills:

| Skill | Responsibility |
|---|---|
| `api-endpoint` | HTTP Endpoints, API contracts, routing, authorization metadata, request binding, and response mapping |
| `domain-modeling` | Domain Entities, Aggregate Roots, Value Objects, Domain Errors, invariants, and business behavior |
| `ef-core-persistence` | EF Core mappings, Repositories, Feature Queries, Projections, database access, and migrations |
| `test-writing` | Domain Unit Tests, Feature Integration Tests, test infrastructure, and testing workflow |

### 3.1. When to Use Each Skill

Use `api-endpoint` when the requested use case:

- Exposes functionality through an HTTP Endpoint.
- Changes an existing route or HTTP method.
- Changes request or response contracts.
- Changes Endpoint authentication or authorization requirements.
- Requires changes to HTTP response mapping or OpenAPI metadata.

Use `domain-modeling` when the requested use case:

- Creates or modifies Domain Entities.
- Creates or modifies Value Objects.
- Adds or changes business rules.
- Changes Entity state transitions.
- Adds or modifies Domain Errors.
- Changes Aggregate Root behavior or dependent Entity relationships.

Use `ef-core-persistence` when the requested use case:

- Requires new or modified Repository operations.
- Requires new or modified Feature Query implementations.
- Changes Projections used by persistence queries.
- Changes EF Core configurations.
- Changes database relationships or schema.
- Requires database migrations.
- Changes persistence behavior.

Use `test-writing` when the requested use case:

- Requires new tests.
- Requires modifying existing tests.
- Changes behavior covered by existing tests.
- Requires additional test scenarios.
- Requires investigation or correction of failing tests.

### 3.2. Skill Coordination Rules

A Feature may require several specialized Skills.

For example, a new HTTP Command that changes Domain state and persists the result may require all four specialized Skills.

Rules:

- Identify all relevant Skills before implementation.
- Read only the Skills relevant to the requested work.
- Apply their instructions together.
- Do not assume that using one Skill makes the others unnecessary.
- Do not duplicate detailed procedures from specialized Skills in this Skill.
- If two Skills appear to contradict each other, stop and resolve the conflict using `AGENTS.md`, the authoritative backend documentation, and the established implementation.
- Do not silently choose between conflicting architectural rules.

The specialized Skills define how to implement their respective technical responsibilities.

This Skill defines how those responsibilities fit together into one application use case.

## 4. Feature Design

Before writing code, understand the requested functionality as a complete application use case.

Identify:

- Its purpose and expected behavior.
- Whether it belongs to an existing Feature or requires a new one.
- Its application entry point.
- Its Command or Query.
- Its Handler and required dependencies.
- Its input validation requirements.
- Its Domain operations and invariants.
- Its Application ports and persistence requirements.
- Its expected success result.
- Its possible failure scenarios.
- Its authorization requirements.
- Its persistence and transaction requirements.
- Its logging requirements.
- Its interaction with other Features, if applicable.
- The test scenarios required to verify the behavior.

Do not assume every Feature requires every component.

Examples:

- A read-only Query does not require a transaction.
- A Command without externally supplied input may not require a dedicated Validator.
- A use case that does not expose an HTTP Endpoint does not require one.
- A simple operation does not require a Service if its logic belongs naturally in the Handler or Domain Entity.
- A use case that does not modify persistent state does not require a Repository operation.

Choose components according to their actual responsibilities.

Before implementation, ensure that the proposed design respects dependency boundaries and does not introduce unnecessary project references or circular dependencies.

## 5. Feature Structure

Features are located in `Core.Features`.

Each Feature owns the application use cases and related components required for its functionality.

Before creating a new Feature:

1. Inspect existing Features.
2. Determine whether the functionality belongs to an existing Feature.
3. Follow the established directory and naming conventions.
4. Create a new Feature only when the functionality represents a distinct application responsibility.

Depending on the use case, a Feature may contain:

- `Endpoint`
- `Handler`
- `Command`
- `Query`
- `Validator`
- `Projection`
- `Mapper`
- `Request`
- `Response`
- `Service`
- Query contract (`IQueries`)

These components are optional.

Create only the components required by the use case.

### 5.1. Structural Restrictions

Agents may create new Features when required.

Inside an existing or new Feature, create only components consistent with the established Feature structure.

Do not introduce new structural elements outside the established Feature, Queries, or Repository areas without explicit user approval.

Examples requiring approval:

- New top-level directories.
- New architectural layers.
- New shared infrastructure directories.
- New groups of cross-cutting components.
- New abstractions that change the existing project organization.
- New projects or changes to project references.

If a new structural element is necessary:

1. Stop before implementing it.
2. Explain why it is needed.
3. Describe the problem it solves.
4. Identify its proposed location.
5. Explain the dependencies it introduces.
6. Wait for user approval.

## 6. Commands, Queries, and Handlers

Use the established separation:

- A Command represents an operation that changes application or Domain state.
- A Query represents an operation that retrieves data without changing application or Domain state.

Commands and Queries must contain the input required by their corresponding use case.

Do not introduce HTTP-specific types or dependencies into Commands or Queries.

Do not create unnecessary nested Commands or Queries when a direct Domain operation or existing Application abstraction is sufficient.

### 6.1. Handler Responsibilities

Handlers coordinate individual application use cases.

A Handler must:

- Receive dependencies through constructor injection.
- Coordinate the operations required by its use case.
- Use Repository abstractions for Domain Entity access and modifications.
- Use Feature Query contracts for database read operations.
- Use Services for reusable application logic when necessary.
- Propagate failures correctly.
- Respect cancellation tokens.
- Return the appropriate result.

Keep each Handler focused on one meaningful application operation.

Do not place unrelated reusable business logic inside Handlers.

### 6.2. Handler-to-Handler Restrictions

Handlers must not invoke other Handlers, either directly or through Wolverine.

When a use case requires multiple operations, coordinate them within one Handler.

If logic must be reused across multiple use cases, extract that logic into an appropriate Service.

Do not use Wolverine dispatching as a way to bypass this restriction.

This rule also applies when multiple operations must participate in the same application operation or transaction.

### 6.3. Services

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

## 7. Application Flow and Validation

Wolverine is used as the internal dispatcher between application entry points and Handlers.

Follow the established dispatching mechanism.

Rules:

- Dispatch Commands and Queries through Wolverine from their established entry points.
- Keep Handlers focused on individual use cases.
- Respect cancellation tokens.
- Allow the configured validation pipeline to execute automatically.
- Do not introduce a second dispatcher abstraction.
- Do not manually invoke Handlers when the established architecture expects Wolverine dispatch.
- Do not manually invoke FluentValidation from Handlers.
- Do not call another Handler through Wolverine.

Wolverine is not currently used for RabbitMQ or external message broker communication. Do not assume that broker integration exists.

Use FluentValidation for appropriate application input validation.

Domain Entities and Value Objects must independently enforce their own invariants.

Do not use Validators as a replacement for Domain integrity.

Do not duplicate Domain invariants unnecessarily in application validation.

Follow `docs/backend/application-flow.md` and `docs/backend/validation.md` for detailed rules.

## 8. Domain Integrity

Business rules belong in the Domain model.

The following Aggregate Root conventions are mandatory:

- Each Domain folder represents an Aggregate.
- The Entity named `<FolderName>Entity` is the Aggregate Root of that folder.
- Aggregate Roots inherit from `AggregateRootBase<Guid>`.
- Dependent Entities inherit from `EntityBase<Guid>`.
- All modifications to dependent Entities must be performed through their owning Aggregate Root.

Handlers and Services must not bypass the Aggregate Root to modify dependent Entities directly.

When a use case changes dependent Entity state:

1. Retrieve the owning Aggregate Root through the appropriate Repository.
2. Invoke the corresponding Aggregate Root behavior method.
3. Let the Aggregate Root enforce the required rules and coordinate dependent Entity changes.

Rules:

- Use static `Create` factories to create Domain Entities and Value Objects.
- Use Domain behavior methods to perform state changes.
- Preserve encapsulation.
- Enforce Domain invariants independently of Application validation.
- Keep Value Objects immutable.
- Avoid exposing mutable collections or unrestricted setters.
- Do not bypass Domain methods by directly manipulating Entity state from Handlers.
- Do not move business rules into Endpoints, Validators, or persistence configurations merely for convenience.

When an operation violates a Domain invariant, the corresponding Domain object must throw a `DomainException` containing the appropriate Domain Error.

Application Handlers coordinate use cases. They must not become containers for Domain logic.

Use the `domain-modeling` Skill for detailed Entity, Aggregate Root, Value Object, and Domain Error rules.

## 9. Error Handling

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

Follow `docs/backend/error-handling.md` for detailed rules.

## 10. Persistence and Transaction Behavior

Follow the established persistence architecture.

Rules:

- Use Application ports and abstractions rather than depending directly on EF Core or PostgreSQL from application Features.
- Use Repository contracts for Domain Entity access and modifications.
- Use Feature-owned Query contracts for database read operations.
- Do not use `AppDbContext` directly inside Handlers.
- Do not implement database queries inside Handlers.
- Do not introduce generic CRUD repositories.
- Do not introduce universal persistence abstractions without a concrete need.

Query contracts and Projections belong to their respective Features. Their implementations belong in `Adapters.Outbound.Postgres`.

### 10.1. Persistence Saving

The current application uses Wolverine's configured `SaveChangesPolicy`.

For successful Command processing, the configured policy adds the `SaveChangesAction` that persists the changes made through the shared scoped persistence context.

Therefore:

- Do not inject `IUnitOfWork` into an ordinary Command Handler merely to call `SaveChangesAsync`.
- Do not call `SaveChangesAsync` manually for ordinary successful Command processing.
- Do not call `AppDbContext.SaveChangesAsync` from a Handler.
- Do not add redundant persistence operations that conflict with the configured Wolverine pipeline.

`IUnitOfWork` currently exposes `SaveChangesAsync` only.

Do not assume that it provides transaction execution methods that are not present in the actual implementation.

### 10.2. Transactions

Do not introduce manual transaction orchestration without inspecting the current persistence and Wolverine configuration.

When a use case requires atomic operations:

1. Inspect the current transaction configuration.
2. Determine whether the existing application pipeline already provides the required transaction boundary.
3. Identify whether the requested operation can be implemented using the existing infrastructure.
4. Explain any missing capability or required architectural change.
5. Obtain user approval before introducing a new transaction abstraction or changing transaction infrastructure.

Do not invent methods such as `ExecuteInTransactionAsync`.

Do not move transaction ownership into individual Repository methods.

Do not invoke another Handler to perform part of a transaction.

Do not introduce unnecessary transactions for operations that do not require them.

Use the `ef-core-persistence` Skill and `docs/backend/persistence.md` for detailed persistence rules.

## 11. HTTP Endpoints and API Contracts

When a Feature exposes functionality through HTTP, follow the established Minimal API architecture.

Each Endpoint:

- Implements `IEndpoint`.
- Is located inside its corresponding Feature.
- Defines the HTTP route and method.
- Binds HTTP request parameters.
- Applies authentication and authorization requirements.
- Dispatches Commands or Queries through Wolverine.
- Converts results into HTTP responses.
- Provides accurate OpenAPI metadata.

Keep Endpoints thin.

Do not implement business logic, persistence operations, or application orchestration inside Endpoints.

HTTP-specific types from `Adapters.Inbound.Http` may be used only inside Endpoint classes within `Core.Features`.

Handlers, Commands, Queries, Validators, Projections, Services, and other Feature components must not depend on HTTP adapter types.

Follow the established API route convention:

`/api/v1/`

Use the existing Result-to-HTTP mapping through `ResultExtensions`.

Do not expose Domain Entities directly as HTTP response models.

Do not introduce additional DTO mapping when a Feature Projection already represents the required response.

Apply authorization at the Endpoint level using the established authorization conventions.

When resource ownership or another resource-specific access check is required, enforce it inside the appropriate Handler or application logic.

Follow the `api-endpoint` Skill for detailed Endpoint rules.

## 12. Dependency Injection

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

## 13. Testing

Feature implementation must include the relevant tests required by the selected development mode and the requested behavior.

Use the established test levels:

- `Domain.UnitTests` for isolated Domain behavior.
- `Features.IntegrationTests` for application use cases and their interactions with infrastructure.

For HTTP Features, integration tests must exercise the actual application pipeline.

Tests should verify observable behavior, including:

- HTTP status and response body when applicable.
- Relevant persisted database state.
- Expected failures.
- Absence of unintended state changes when relevant.

Do not automatically create unit tests for every Handler.

Do not introduce an Application Unit Tests project without explicit user approval.

Do not introduce alternative test infrastructure, frameworks, or libraries without approval.

Use the `test-writing` Skill for all detailed testing procedures, test structure, authentication, database lifecycle, assertions, and execution conventions.

## 14. Logging and Observability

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

## 15. Implementation Workflow

Follow this general workflow, respecting the selected development mode.

### Step 1. Understand the Request

- Identify the expected application behavior.
- Identify the affected Feature or Features.
- Identify the relevant Domain and persistence components.
- Identify API and authorization requirements.
- Identify relevant failure scenarios.
- Identify the required tests.
- Identify any unresolved business or architectural decisions.

### Step 2. Define the Implementation

- Determine whether an existing Feature should be extended or a new Feature created.
- Identify the required Commands, Queries, and Handlers.
- Identify required Domain operations.
- Identify required Repository and Query contracts.
- Identify the required HTTP Endpoint, if applicable.
- Identify validation and error handling requirements.
- Identify test scenarios.
- Identify the specialized Skills required.

Do not create components merely because they appear in a typical Feature template.

### Step 3. Implement the Required Components

Implement the use case while respecting:

- The selected development mode.
- This Skill.
- The relevant specialized Skills.
- `AGENTS.md`.
- The established project architecture.

Keep changes within the approved scope.

### Step 4. Verify the Implementation

- Review the complete diff.
- Verify dependency boundaries.
- Verify Aggregate Root usage.
- Verify Handler responsibilities.
- Verify validation and error handling.
- Verify persistence behavior.
- Verify authorization requirements.
- Verify relevant tests.
- Run the required build and tests according to the selected mode and `AGENTS.md`.

### Step 5. Report the Result

Provide a concise but informative report containing:

1. Feature purpose and implemented use cases.
2. Created and modified files.
3. Important implementation decisions.
4. Specialized Skills used.
5. Validation and error handling behavior.
6. Authorization behavior, when applicable.
7. Persistence and transaction behavior, when applicable.
8. Tests added or modified and the scenarios they cover.
9. Build and test execution results.
10. Remaining issues or decisions requiring user input.
11. Documentation updates required, if any.

Do not claim that something was verified if it was not.

Do not describe planned functionality as implemented.

## 16. Scope Control

Implementation quality does not mean implementing unrelated functionality.

Rules:

- Implement the requested use case completely within its intended scope.
- Do not silently expand the task into adjacent Features.
- Do not introduce speculative future requirements.
- Do not refactor unrelated code.
- Do not add abstractions for hypothetical future use cases.
- Reuse existing infrastructure and conventions where appropriate.
- Do not silently change the architecture or project structure.

If a necessary architectural change exceeds the requested scope:

1. Explain why it is necessary.
2. Describe its impact.
3. Identify the affected components.
4. Wait for user approval before proceeding.

A smaller implementation is acceptable when it is genuinely sufficient. A deliberately incomplete implementation is not.

## 17. Documentation

Documentation must describe actual implementation behavior.

Do not silently modify project documentation as part of Feature implementation.

If implementation changes documented behavior, architecture, or conventions:

1. Identify the affected documentation files.
2. Explain what information is outdated.
3. Report the required documentation changes.
4. Wait for the appropriate user approval before changing documentation.

Do not describe planned functionality as implemented.

The authoritative backend documentation is located under `docs/backend/`.

Do not duplicate entire documentation procedures inside Feature-specific documentation or this Skill.

## 18. Verification Restrictions

Do not run Docker, Docker Compose, database migrations, or external infrastructure operations without explicit user approval.

Do not add or update NuGet packages without explicit user approval.

Do not create or switch Git branches, stage changes, commit, push, create Pull Requests, merge, rebase, cherry-pick, revert, reset, delete branches, or force-push without explicit user approval.

Follow the `git-workflow` Skill for Git operations.

Do not claim that tests, builds, or other verification steps succeeded if they were not executed successfully.