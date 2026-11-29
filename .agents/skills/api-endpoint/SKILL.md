---
name: api-endpoint
description: Implement or modify HTTP API endpoints in BoostHub using Minimal APIs, following IEndpoint conventions, route structure, Wolverine dispatching, authorization, request binding, response mapping, pagination, and OpenAPI metadata. Use when creating or changing HTTP endpoints and their API contracts.
---

# API Endpoint Implementation

## Purpose

This Skill defines how to implement and modify HTTP API Endpoints in BoostHub.

The objective is to expose application use cases through consistent, predictable HTTP contracts while keeping Endpoints thin and preserving the separation between HTTP handling and application logic.

Endpoints are responsible for HTTP concerns. They must not become containers for business logic, persistence operations, or application orchestration.

Follow existing API conventions rather than introducing alternative endpoint architectures.

## 1. Context and Preparation

Before implementing an Endpoint:

1. Read `AGENTS.md`, `README.md`, and `architecture.md` if they have not already been reviewed or may have changed.
2. Read the relevant backend documentation:
   - `docs/backend/application-flow.md`
   - `docs/backend/validation.md`
   - `docs/backend/error-handling.md`
   - `docs/backend/persistence.md`
3. Read this Skill and other directly relevant Skills.
4. Inspect the existing Endpoint implementations in the affected Feature.
5. Inspect neighboring Endpoints to understand route, metadata, authorization, and response conventions.
6. Inspect the corresponding Command or Query and Handler.
7. Inspect the relevant Request, Projection, Validator, and pagination contracts.
8. Inspect the existing HTTP extensions and authorization infrastructure when needed.

Reuse existing endpoint patterns.

Do not introduce a new HTTP abstraction or response convention without a concrete reason and user approval.

If the requested API behavior is ambiguous, ask for clarification before choosing a contract.

## 2. HTTP Architecture

BoostHub uses ASP.NET Core Minimal APIs.

Controllers are not used.

Endpoints are located inside their corresponding Features in `Core.Features`.

Each Endpoint implements `IEndpoint`.

### 2.1. Endpoint Responsibilities

An Endpoint is responsible for:

- Defining the HTTP route and method.
- Binding HTTP request parameters.
- Applying authentication and authorization requirements.
- Dispatching a Command or Query through Wolverine.
- Mapping the operation result to an HTTP response.
- Defining OpenAPI metadata.

Keep Endpoint implementations focused on HTTP concerns.

Do not implement:

- Business rules.
- Domain state transitions.
- Database queries.
- Repository operations.
- Transaction management.
- Complex application orchestration.
- Manual FluentValidation execution.

These responsibilities belong to the appropriate application or persistence components.

### 2.2. HTTP Adapter Dependency Boundary

`Core.Features` has an intentional dependency on `Adapters.Inbound.Http` because Endpoint classes require shared HTTP contracts and extensions.

This dependency is restricted to Endpoint classes.

Rules:

- Endpoint classes may use types from `Adapters.Inbound.Http`.
- Handlers must not depend on HTTP adapter types.
- Commands and Queries must not depend on HTTP adapter types.
- Validators must not depend on HTTP adapter types.
- Projections and Services must not depend on HTTP adapter types.
- Other Feature components must remain independent of HTTP-specific implementations.

Application-level abstractions such as `IUserContext` may be used by Handlers through their owning Application contracts.

Do not spread HTTP dependencies throughout the Feature to simplify implementation.

## 3. Endpoint Structure

Each Endpoint must implement `IEndpoint`.

Follow the existing implementation and registration conventions.

Use the established endpoint mapping mechanism rather than introducing another registration approach.

An Endpoint should define its route and HTTP behavior in a clear, consistent way.

### 3.1. Naming and Location

Place the Endpoint inside the Feature that owns the corresponding use case.

Follow the existing naming conventions.

Do not create a centralized project-wide folder containing unrelated Feature Endpoints.

Do not move an Endpoint into the HTTP adapter project unless the architecture is explicitly changed.

### 3.2. HTTP Methods

Choose the HTTP method according to the operation's semantics.

Consider:

- `GET` for retrieving data.
- `POST` for creating resources or executing operations that require a request body.
- `PUT` for replacing a resource representation when that behavior is supported.
- `PATCH` for partial modifications when that behavior is supported.
- `DELETE` for deletion operations.

Do not choose a method merely because it is convenient for the implementation.

Do not introduce new HTTP method conventions that conflict with existing API behavior.

## 4. Route Conventions

All API routes follow the established route prefix:

`/api/v1/`

This is a route segment convention, not a separate API versioning framework.

Rules:

- Include the `/api/v1/` prefix.
- Use the existing resource naming conventions.
- Keep route structures predictable.
- Use route parameters for resource identifiers where appropriate.
- Avoid unnecessary route nesting.
- Avoid exposing internal implementation details in route names.

Before creating a new route, inspect existing routes in the same Feature and related Features.

Do not introduce a second versioning mechanism or a different route prefix without approval.

## 5. Request Binding and Contracts

Endpoints bind HTTP input into the corresponding application Command or Query.

Use the existing binding conventions and ASP.NET Core Minimal API capabilities.

### 5.1. Request Types

Create a dedicated Request type when it meaningfully represents an HTTP request contract.

Do not create unnecessary Request classes when direct binding into an existing appropriate contract follows established conventions.

HTTP-specific request models must remain at the HTTP boundary.

Do not introduce `HttpContext`, `HttpRequest`, `IFormFile`, or other HTTP-specific types into application Commands or Queries unless the existing architecture explicitly supports that use case.

When an HTTP-specific input must be translated into an application contract, perform that translation in the Endpoint.

### 5.2. Command and Query Dispatch

Use Wolverine to dispatch Commands and Queries.

The Endpoint must not manually instantiate or invoke Handlers.

Do not call another Handler directly or through Wolverine.

Follow the established dispatching and result handling patterns.

Pass the cancellation token provided by the HTTP request through the application dispatch flow.

### 5.3. Input Validation

Use FluentValidation through the existing Wolverine validation pipeline.

Rules:

- Do not manually invoke Validators from Endpoints.
- Do not duplicate Command or Query validation inside the Endpoint.
- Do not rely exclusively on HTTP binding to enforce application validation.
- Preserve the distinction between HTTP binding and application input validation.

FluentValidation automatically validates registered Commands and Queries through the configured pipeline.

Domain invariants remain the responsibility of Domain Entities and Value Objects.

See `validation.md` for detailed validation rules.

## 6. Response Contracts

Endpoints must return the established HTTP response contracts.

### 6.1. Successful Responses

Successful API responses generally use HTTP 200.

A successful response may contain:

- A Feature Projection.
- A `PagedResponse<T>`.
- No response body, when the existing operation contract requires it.

Do not introduce new success status code conventions without an explicit requirement.

Do not expose Domain Entities directly as HTTP responses.

### 6.2. Projection and Response Mapping

A Feature Projection serves as both the read model and response model.

Rules:

- Return the appropriate Projection for read operations.
- Do not introduce an additional DTO solely to duplicate the Projection.
- Do not introduce Mapster or another mapping library as a requirement.
- Do not expose persistence-specific objects.
- Do not return internal EF Core types.

For paginated operations, the application returns `PagedResult<T>` and the Endpoint maps it to the HTTP `PagedResponse<T>` contract through the established mechanism.

### 6.3. Empty Responses

When an operation does not require a response body, follow the existing endpoint convention.

Do not invent a response object containing arbitrary success messages merely to provide a body.

Keep the documented response behavior consistent with the actual implementation.

## 7. Result and Error Mapping

Use the existing `ResultExtensions` to convert Application Results into HTTP responses.

Do not manually duplicate Result-to-HTTP mapping inside individual Endpoints.

### 7.1. Application Results

Handlers return the established `ResultBase` or `ResultBase<T>` abstractions for Application-level failures.

The Endpoint must:

- Dispatch the operation.
- Receive the result.
- Use the established HTTP mapping extension.
- Return the mapped response.

Do not silently ignore unsuccessful Results.

Do not convert every failure into HTTP 500.

Do not introduce custom error response formats for individual Endpoints.

### 7.2. Domain Exceptions

`DomainException` is not converted into `ResultBase` by the Endpoint.

Domain exceptions propagate to the existing `ExceptionHandlingMiddleware`.

Do not catch Domain exceptions in individual Endpoints merely to duplicate middleware behavior.

### 7.3. Validation Exceptions

FluentValidation exceptions are handled by the existing exception middleware.

Do not manually catch `ValidationException` inside Endpoints.

### 7.4. Authentication Errors

JWT authentication challenge and expiration responses are handled through the configured JWT Bearer events.

The current responses include:

- Expired token: HTTP 401 with code `token-expired`.
- Authentication challenge: HTTP 401 with code `unauthorized`.

Do not duplicate these responses inside individual Endpoints.

See `error-handling.md` for the complete error handling behavior.

## 8. Authentication and Authorization

Apply authentication and authorization at the Endpoint level using the established mechanisms.

### 8.1. Authentication

Use `RequireAuthorization` when an Endpoint requires an authenticated user.

Do not manually validate JWT tokens inside Endpoints.

JWT validation is handled by the configured authentication infrastructure.

### 8.2. Role-Based Authorization

Use the established `RequireRoles` extension when an Endpoint requires specific roles.

The current implementation supports the configured dynamic role-based policy mechanism.

Rules:

- Use existing role definitions.
- Do not hardcode role names as arbitrary strings when established enum values exist.
- Do not introduce a separate role authorization mechanism.
- Do not bypass the configured authorization policy provider.

The current authorization implementation retrieves user roles from the database through the authorization handler rather than relying solely on potentially stale JWT role claims.

Do not assume that JWT role claims are the source of truth for current authorization.

### 8.3. Resource-Level Authorization

Endpoint-level authentication and role authorization do not replace resource-level access checks.

When an operation depends on ownership or another resource-specific permission, enforce that rule inside the appropriate Handler or application logic.

Examples include:

- A user modifying their own resource.
- A user accessing their own account.
- A user performing an operation on an Order they own.

Do not rely only on the fact that the user is authenticated.

### 8.4. Public Endpoints

Do not add authentication requirements to public Endpoints unless the business requirement demands it.

Do not remove existing authorization requirements merely to make an Endpoint easier to test or consume.

## 9. Pagination, Filtering, and Sorting

Follow the existing HTTP pagination and query conventions.

### 9.1. Pagination Parameters

The HTTP API uses:

- `Page`, default `1`.
- `Size`, default `20`.

`PaginationOptions` normalizes these values:

- Page is at least `1`.
- Size is clamped to `1..100`.

Invalid pagination values are normalized rather than rejected through FluentValidation.

Do not introduce a different pagination validation policy for individual Endpoints.

### 9.2. Pagination Response

The HTTP response uses `PagedResponse<T>`.

It includes:

- `Items`.
- `TotalCount`.
- `Page`.
- `Size`.
- `TotalPages`.
- `HasNext`.
- `HasPrevious`.

The application-level `PagedResult<T>` does not need to expose all HTTP-specific pagination metadata.

Use the established conversion mechanism.

### 9.3. Filtering and Sorting

Filtering and sorting parameters must be bound into the corresponding Feature Query.

The Query is forwarded to the Feature's Query implementation.

The persistence layer performs the actual filtering and sorting before pagination.

Do not:

- Filter paginated results inside the Endpoint.
- Sort results inside the Endpoint.
- Retrieve all records and filter them in memory.
- Implement database query logic inside the Endpoint.

Only expose filters and sort options that belong to the actual use case.

## 10. OpenAPI Metadata

Every HTTP Endpoint must provide accurate OpenAPI metadata.

Use the existing Minimal API metadata conventions.

Include relevant:

- Summary.
- Description.
- Response types.
- Authorization requirements.
- Other metadata necessary to describe the HTTP contract.

### 10.1. Summary and Description

The summary should clearly describe the operation.

The description should explain relevant behavior, constraints, or important details that are not obvious from the route.

Avoid:

- Vague summaries.
- Repeating the route as the entire description.
- Describing internal implementation details unnecessarily.
- Documenting behavior that does not exist.

### 10.2. Response Metadata

Document the actual success and failure responses.

Ensure response metadata matches:

- The actual returned response type.
- The status code used by the implementation.
- The authorization behavior.
- The established error mapping.

Do not document hypothetical status codes or response models.

### 10.3. Swagger

Swagger UI is generated from the existing Minimal API OpenAPI metadata.

Do not introduce a separate manually maintained Swagger contract for individual Endpoints.

A separate OpenAPI JSON contract for frontend consumption is planned but is not currently implemented.

Do not claim that an automatically generated frontend contract or export workflow already exists.

## 11. Endpoint Completeness Review

Before considering an Endpoint complete, review the applicable items:

- [ ] The Endpoint belongs to the correct Feature.
- [ ] It implements `IEndpoint`.
- [ ] The route includes `/api/v1/`.
- [ ] The HTTP method matches the operation semantics.
- [ ] Request binding follows established conventions.
- [ ] The correct Command or Query is dispatched through Wolverine.
- [ ] The cancellation token is propagated.
- [ ] The Endpoint contains no business logic.
- [ ] No persistence operations are performed directly.
- [ ] Application validation is handled by the existing pipeline.
- [ ] Result mapping uses existing extensions.
- [ ] Domain exceptions are allowed to reach the middleware.
- [ ] Authentication requirements are correct.
- [ ] Role requirements are correct.
- [ ] Resource-level authorization is enforced where necessary.
- [ ] Response contracts follow established conventions.
- [ ] Pagination, filtering, and sorting are forwarded correctly.
- [ ] OpenAPI metadata accurately describes the operation.
- [ ] No HTTP adapter dependencies leaked into other Feature components.
- [ ] No new response or authorization abstractions were introduced unnecessarily.

Apply only the items relevant to the Endpoint.

## 12. Scope Control

HTTP API changes can affect frontend integrations and existing clients.

Rules:

- Implement only the requested API behavior.
- Do not silently rename existing routes.
- Do not change request or response contracts without a clear requirement.
- Do not change authorization behavior without approval.
- Do not introduce new HTTP status code conventions.
- Do not add a new API versioning framework.
- Do not introduce Controllers.
- Do not introduce additional mapping libraries.
- Do not modify unrelated Endpoints.
- Do not create a separate OpenAPI export pipeline unless explicitly requested.

If a change breaks an existing API contract, explain the compatibility impact before proceeding.

## 13. Verification

After implementing Endpoint changes:

1. Review the complete diff.
2. Verify route and HTTP method correctness.
3. Verify Command or Query dispatch.
4. Verify authorization behavior.
5. Verify response mapping.
6. Verify pagination and request binding where applicable.
7. Review OpenAPI metadata.
8. Verify that HTTP dependencies remain restricted to Endpoint classes.
9. Run `dotnet build`.
10. Resolve build errors before considering the task complete.
11. Review compiler warnings introduced by the changes.

Do not run Docker, Docker Compose, database migrations, or external infrastructure operations without explicit user approval.

Tests are currently absent from the project. Do not introduce testing infrastructure or tests unless explicitly requested or approved.

## 14. Documentation

Do not silently modify API documentation or project documentation as part of Endpoint implementation.

If an Endpoint change affects documented API behavior:

1. Identify the affected documentation.
2. Explain what is outdated.
3. Report the required changes.
4. Wait for appropriate user approval before modifying documentation.

OpenAPI metadata must always reflect actual implementation behavior.

Do not describe planned functionality as implemented.

## 15. Completion Report

After implementation, provide a concise report containing:

1. Endpoint created or modified.
2. HTTP method and route.
3. Request and response contracts.
4. Command or Query dispatched.
5. Authentication and authorization behavior.
6. Validation and error handling behavior.
7. OpenAPI metadata added or updated.
8. Build result.
9. Breaking changes or remaining decisions.
10. Documentation updates required, if any.

Do not claim that an Endpoint was tested or verified if it was not.

# BoostHub

BoostHub is a game boosting marketplace that connects customers looking for boosting services with boosters who provide them.

Customers can create boosting requests, receive offers from boosters, select a suitable offer, and track order progress. The platform is designed to support order management and secure payment handling throughout the service lifecycle.

## Tech Stack

- **Backend:** C#, .NET 10, ASP.NET Core Minimal APIs
- **Frontend:** Not yet defined
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Authentication:** JWT-based authentication with password hashing (current implementation)
- **Handler Dispatching:** Wolverine
- **Validation:** FluentValidation
- **Mapping:** Mapster
- **Infrastructure:** Docker, Docker Compose
- **Identity Provider:** Keycloak (planned)
- **Reverse Proxy:** Nginx (planned)

## Architecture

The backend is implemented as a monolith using a hybrid architecture influenced by Clean Architecture, Onion Architecture, Hexagonal Architecture, and feature-oriented design.

The application follows Domain-Driven Design (DDD) principles and uses lightweight Command Query Responsibility Segregation (CQRS). Write operations use a rich domain model, while read operations use dedicated projections optimized for individual queries.

The solution separates domain logic, application abstractions, feature implementation, inbound HTTP infrastructure, outbound infrastructure, and application composition.

For more details, see [Architecture Documentation](architecture.md).

## Project Status

The backend is under active development. Its architectural foundation, authentication flow, persistence infrastructure, and core application components are being implemented incrementally.

The MVP is being developed as a monolith. Additional infrastructure and integrations, including Keycloak, Nginx, and broker-based messaging, are planned for later stages.

The frontend technology stack and architecture have not yet been defined.
