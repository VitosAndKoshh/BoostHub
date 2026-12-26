---
name: api-endpoint
description: Implement or modify BoostHub HTTP API endpoints using ASP.NET Core Minimal APIs, IEndpoint conventions, Wolverine dispatching, authorization, request binding, response mapping, pagination, and OpenAPI metadata. Use when creating or changing HTTP endpoints and their API contracts.
---

# API Endpoint

## Purpose

This Skill defines how to implement and modify HTTP API Endpoints in BoostHub.

The objective is to expose application use cases through consistent HTTP contracts while keeping Endpoints thin and preserving separation between HTTP handling and application logic.

Endpoints are responsible for HTTP concerns. They must not become containers for business logic, persistence operations, or application orchestration.

Follow existing API conventions rather than introducing alternative endpoint architectures.

## 1. Context and Preparation

Before implementing an Endpoint:

1. Read `AGENTS.md`.
2. Read `README.md` and `docs/architecture.md` when relevant or when their contents may have changed.
3. Read the relevant backend documentation:
   - `docs/backend/application-flow.md`
   - `docs/backend/validation.md`
   - `docs/backend/error-handling.md`
   - `docs/backend/persistence.md`
4. Read this Skill and other directly relevant Skills.
5. Inspect existing Endpoint implementations in the affected Feature.
6. Inspect neighboring Endpoints to understand route, metadata, authorization, and response conventions.
7. Inspect the corresponding Command or Query and Handler.
8. Inspect the relevant Request, Projection, Validator, and pagination contracts.
9. Inspect existing HTTP extensions and authorization infrastructure when needed.
10. Inspect relevant integration tests and their shared infrastructure.

Reuse existing endpoint patterns.

Do not introduce a new HTTP abstraction or response convention without a concrete reason and user approval.

If the requested API behavior is ambiguous, ask the user before choosing a contract.

Avoid unnecessary inspection. Reuse already inspected files and established patterns.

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
- Resource ownership checks that belong to application logic.

These responsibilities belong to the appropriate application, Domain, or persistence components.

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

Application abstractions such as `IUserContext` may be used by Handlers through their owning Application contracts.

Do not spread HTTP dependencies throughout the Feature to simplify implementation.

## 3. Endpoint Structure

Each Endpoint must implement `IEndpoint`.

Follow the existing implementation and registration conventions.

Use the established endpoint mapping mechanism rather than introducing another registration approach.

An Endpoint should define its route and HTTP behavior in a clear, consistent way.

### 3.1. Naming and Location

Place the Endpoint inside the Feature that owns the corresponding use case.

Follow existing naming conventions.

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
- Use existing resource naming conventions.
- Keep route structures predictable.
- Use route parameters for resource identifiers where appropriate.
- Avoid unnecessary route nesting.
- Avoid exposing internal implementation details in route names.

Before creating a new route, inspect existing routes in the same Feature and related Features.

Do not introduce a second versioning mechanism or a different route prefix without approval.

Do not silently rename existing routes.

## 5. Request Binding and Contracts

Endpoints bind HTTP input into the corresponding application Command or Query.

Use existing binding conventions and ASP.NET Core Minimal API capabilities.

### 5.1. Request Types

Create a dedicated Request type when it meaningfully represents an HTTP request contract.

Do not create unnecessary Request classes when direct binding into an existing appropriate contract follows established conventions.

HTTP-specific request models must remain at the HTTP boundary.

Do not introduce `HttpContext`, `HttpRequest`, `IFormFile`, or other HTTP-specific types into application Commands or Queries unless the existing architecture explicitly supports that use case.

When HTTP-specific input must be translated into an application contract, perform that translation in the Endpoint.

Do not introduce duplicate request models solely to rename properties without a meaningful boundary or contract requirement.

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

See `docs/backend/validation.md` for detailed validation rules.

## 6. Response Contracts

Endpoints must return established HTTP response contracts.

### 6.1. Successful Responses

Successful API responses generally use HTTP 200.

A successful response may contain:

- A Feature Projection.
- A `PagedResponse<T>`.
- No response body, when the existing operation contract requires it.

Do not introduce new success status code conventions without an explicit requirement.

Do not expose Domain Entities directly as HTTP responses.

When a new resource-creation contract requires a different status code, explain the deviation and follow the explicitly approved API contract.

### 6.2. Projection and Response Mapping

A Feature Projection serves as both the read model and response model.

Rules:

- Return the appropriate Projection for read operations.
- Do not introduce an additional DTO solely to duplicate the Projection.
- Do not introduce Mapster or another mapping library as a requirement.
- Do not expose persistence-specific objects.
- Do not return internal EF Core types.

For paginated operations, the application returns `PagedResult<T>` and the Endpoint maps it to the HTTP `PagedResponse<T>` contract through the established mechanism.

Do not move database projection construction into the Endpoint.

Do not map a Domain Entity into an HTTP response manually when an existing Feature Projection or established response contract should be used.

### 6.3. Empty Responses

When an operation does not require a response body, follow the existing Endpoint convention.

Do not invent a response object containing arbitrary success messages merely to provide a body.

Keep documented response behavior consistent with the actual implementation.

## 7. Result and Error Mapping

Use existing `ResultExtensions` to convert Application Results into HTTP responses.

Do not manually duplicate Result-to-HTTP mapping inside individual Endpoints.

### 7.1. Application Results

Handlers return established `ResultBase` or `ResultBase<T>` abstractions for Application-level failures.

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

See `docs/backend/error-handling.md` for complete error handling behavior.

## 8. Authentication and Authorization

Apply authentication and authorization at the Endpoint level using established mechanisms.

### 8.1. Authentication

Use `RequireAuthorization` when an Endpoint requires an authenticated user.

Do not manually validate JWT tokens inside Endpoints.

JWT validation is handled by the configured authentication infrastructure.

Do not add authentication requirements to public Endpoints unless the business requirement demands it.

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

Do not place resource ownership checks in the Endpoint merely because the required route parameter is available there.

### 8.4. Public Endpoints

Public Endpoints must not require authentication unless the business requirement demands it.

Do not remove existing authorization requirements merely to make an Endpoint easier to test or consume.

## 9. Pagination, Filtering, and Sorting

Follow existing HTTP pagination and query conventions.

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

Do not add arbitrary filter or sort parameters without a concrete use case requirement.

## 10. OpenAPI Metadata

Every HTTP Endpoint must provide accurate OpenAPI metadata.

Use existing Minimal API metadata conventions.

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

Document actual success and failure responses.

Ensure response metadata matches:

- The actual returned response type.
- The status code used by the implementation.
- The authorization behavior.
- The established error mapping.

Do not document hypothetical status codes or response models.

### 10.3. Swagger and OpenAPI

Swagger UI is generated from existing Minimal API OpenAPI metadata.

Do not introduce a separate manually maintained Swagger contract for individual Endpoints.

A separate OpenAPI JSON contract for frontend consumption is not part of this Skill's assumed current workflow.

Do not claim that an automatically generated frontend contract or export workflow exists unless it has been implemented.

## 11. Endpoint Integration Tests

Endpoint changes must be covered by Feature Integration Tests when they affect observable HTTP behavior.

Use the `test-writing` Skill for test structure, naming, authentication, database lifecycle, assertions, and execution procedures.

Project:

`Features.IntegrationTests`

Rules:

- Keep integration test structure aligned with the corresponding Feature and use case.
- Exercise HTTP Endpoints through the actual application pipeline.
- Use the established `IntegrationTestBase` and `BoostHubApiFactory`.
- Use actual JWT authentication when authentication is part of the scenario.
- Verify HTTP status and response body where relevant.
- Verify database state when the use case changes persistent data.
- Cover relevant authorization and resource ownership scenarios.
- Do not mock Endpoint dispatching or replace the actual application pipeline for ordinary HTTP integration tests.

Do not duplicate the detailed test infrastructure rules defined in `test-writing`.

If an Endpoint change does not alter observable behavior, do not add redundant tests merely to increase test count.

## 12. Endpoint Completeness Review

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
- [ ] HTTP adapter dependencies remain restricted to Endpoint classes.
- [ ] Relevant integration tests are added or updated.
- [ ] No new response or authorization abstractions were introduced unnecessarily.

Apply only the items relevant to the Endpoint.

## 13. Scope Control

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

If the requested behavior requires an architectural change, explain the options and obtain approval before implementing it.

## 14. Documentation

When an Endpoint change affects documented API behavior, identify and update the relevant documentation according to `AGENTS.md`.

Examples include:

- Route changes.
- Request or response contract changes.
- Authentication or authorization changes.
- Pagination behavior changes.
- Error response changes.

Do not create duplicate documentation for behavior already described accurately elsewhere.

Do not describe planned functionality as implemented.

OpenAPI metadata must always reflect actual implementation behavior.

If documentation changes are outside the approved task scope, report the required updates instead of silently expanding the task.

## 15. Verification

After implementing Endpoint changes:

1. Review the complete diff.
2. Verify route and HTTP method correctness.
3. Verify Command or Query dispatch.
4. Verify authorization behavior.
5. Verify response mapping.
6. Verify pagination and request binding where applicable.
7. Review OpenAPI metadata.
8. Verify that HTTP dependencies remain restricted to Endpoint classes.
9. Add or update relevant Feature Integration Tests.
10. Run relevant integration tests when permitted.
11. Run `dotnet build`.
12. Resolve build errors before considering the task complete.
13. Review compiler warnings introduced by the changes.

Do not run Docker, Docker Compose, database migrations, or external infrastructure operations without explicit user approval.

Do not claim tests passed if they were not executed successfully.

If verification is blocked by an environmental issue, report the exact limitation.

## 16. Completion Report

After implementation, provide a concise report containing:

1. Endpoint created or modified.
2. HTTP method and route.
3. Request and response contracts.
4. Command or Query dispatched.
5. Authentication and authorization behavior.
6. Validation and error handling behavior.
7. OpenAPI metadata added or updated.
8. Integration tests added or modified.
9. Build and test results.
10. Breaking changes or remaining decisions.
11. Documentation updates made or still required.

Do not claim that an Endpoint was tested or verified if it was not.