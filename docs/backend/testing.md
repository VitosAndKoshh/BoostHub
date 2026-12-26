# Testing

## 1. Purpose

This document defines testing conventions used in the BoostHub Backend.

It describes:

- Testing project structure;
- Domain Unit Tests;
- Feature Integration Tests;
- xUnit conventions;
- PostgreSQL Testcontainers;
- WebApplicationFactory;
- Authentication in integration tests;
- Database isolation and cleanup;
- Test data creation;
- Assertions and test naming;
- Test execution requirements.

The goal is to verify Domain behavior and application use cases while testing the actual Backend execution pipeline.

## 2. Testing Architecture

The Backend uses two primary test categories:

1. Domain Unit Tests;
2. Feature Integration Tests.

Their responsibilities are different.

| Test category | Responsibility |
|---|---|
| Domain Unit Tests | Verify Domain behavior and invariants independently of infrastructure |
| Feature Integration Tests | Verify application use cases through the actual HTTP and persistence pipeline |

The current testing projects are:

```text
tests/
├── Domain/
│   └── Domain.UnitTests/
└── Features/
    └── Features.IntegrationTests/
```

Do not introduce additional test projects or testing layers without approval.

## 3. Technology Stack

The established testing stack includes:

- xUnit;
- ASP.NET Core WebApplicationFactory;
- Testcontainers;
- PostgreSQL;
- Respawn;
- Entity Framework Core.

Use the existing testing infrastructure instead of introducing alternative frameworks or custom infrastructure without a concrete reason.

## 4. Domain Unit Tests

Domain Unit Tests verify Domain behavior independently of the application and infrastructure layers.

They should test:

- Entity factory methods;
- Value Object factory methods;
- Domain invariants;
- State transitions;
- Aggregate Root behavior;
- Domain error conditions;
- Invalid operation handling.

Domain Unit Tests must not require:

- PostgreSQL;
- Docker;
- WebApplicationFactory;
- HTTP requests;
- Wolverine;
- External services.

### 4.1. Test Organization

The test folder structure must follow the Domain structure.

Example:

```text
Domain.UnitTests/
├── Entities/
│   ├── Account/
│   │   └── Tests.cs
│   ├── Booster/
│   │   └── Tests.cs
│   └── Order/
│       └── Tests.cs
└── ValueObjects/
    ├── Money/
    │   └── Tests.cs
    └── RatingRange/
        └── Tests.cs
```

Use one `Tests.cs` class per corresponding Entity or Value Object folder.

Do not split a single Entity's tests into multiple classes without a concrete reason.

### 4.2. Factory Tests

Factory methods should be tested first when introducing or modifying a Domain Entity or Value Object.

Verify:

- Valid input creates a valid object;
- Required properties are initialized correctly;
- Default values are correct;
- Invalid input is rejected;
- The appropriate Domain error is reported.

### 4.3. State Transition Tests

After factory behavior is covered, test state-changing methods.

Verify:

- Valid transitions succeed;
- Invalid transitions are rejected;
- The resulting state is correct;
- Related properties are updated consistently;
- Aggregate invariants remain satisfied.

When a dependent Entity is involved, verify its behavior through the owning Aggregate Root.

### 4.4. Unit Test Independence

Domain Unit Tests must remain isolated.

Do not introduce database fixtures, integration infrastructure, or application service dependencies into Domain Unit Tests.

Use simple test data and direct Domain object creation.

## 5. Feature Integration Tests

Feature Integration Tests verify application use cases through the actual Backend pipeline.

They should cover:

- HTTP Endpoint routing;
- Authentication and authorization;
- Wolverine dispatching;
- FluentValidation;
- Handler execution;
- Domain behavior integration;
- Repository implementations;
- EF Core persistence;
- HTTP response mapping.

Integration Tests must use the actual application pipeline rather than directly invoking Handlers.

### 5.1. Test Organization

The Integration Test folder structure must mirror the Feature structure.

Example:

```text
Features.IntegrationTests/
├── Account/
│   ├── Create/
│   │   └── Tests.cs
│   └── GetMe/
│       └── Tests.cs
├── Booster/
│   └── Create/
│       └── Tests.cs
└── Order/
    └── GetById/
        └── Tests.cs
```

Use one `Tests.cs` class per use case.

Do not group unrelated use cases into a single test class.

Do not place test classes outside the corresponding Feature structure.

### 5.2. HTTP-Based Testing

Integration Tests must execute requests through `HttpClient`.

Use the existing `IntegrationTestBase` and `BoostHubApiFactory` infrastructure.

Tests should exercise the same routing, middleware, authentication, validation, and application dispatching mechanisms used by the running API.

Do not bypass the HTTP pipeline by directly invoking a Handler.

### 5.3. Real Database

Integration Tests use PostgreSQL through Testcontainers.

Do not replace the real database with:

- EF Core InMemory;
- SQLite;
- Mocked repositories;
- Mocked DbContext instances.

These alternatives do not verify the actual PostgreSQL persistence behavior used by the application.

## 6. Integration Test Infrastructure

The existing integration testing infrastructure provides shared functionality through:

- `IntegrationTestBase`;
- `BoostHubApiFactory`;
- `PostgresFixture`;
- `PostgresCollection`.

Use the existing infrastructure instead of creating a separate test host or database fixture for individual Features.

### 6.1. IntegrationTestBase

`IntegrationTestBase` provides common integration testing functionality.

It implements `IAsyncLifetime` and participates in the established test lifecycle.

It is responsible for using the shared test infrastructure, including:

- Creating HTTP clients;
- Preparing the database state;
- Resetting the database between tests;
- Providing authenticated and anonymous clients;
- Providing access to shared test utilities.

Before introducing new setup or cleanup logic, inspect the existing base class.

Do not duplicate functionality already provided by it.

### 6.2. BoostHubApiFactory

`BoostHubApiFactory` creates the application test host using `WebApplicationFactory`.

Integration Tests must use the established factory so that they execute against the actual application configuration with only the intended testing substitutions.

Do not create a separate authentication bypass or replace the application's application pipeline with a simplified test-only implementation.

### 6.3. PostgreSQL Testcontainers

PostgreSQL runs in a Testcontainers-managed container.

The test database must use the actual PostgreSQL provider.

The database schema must be initialized through the established migration mechanism.

Do not replace migrations with manually created tables or an alternative schema initialization strategy.

### 6.4. Database Cleanup

Respawn is used to reset the database between tests.

Each test must start from a predictable database state.

Do not rely on the execution order of tests.

Do not allow one test's persisted data to affect another test.

Inspect the existing Respawn configuration before changing cleanup behavior.

## 7. Authentication in Integration Tests

Integration Tests must use the application's actual JWT authentication mechanism.

Authenticated clients are created through the existing testing helpers.

The established `CreateClient(TestUser)` mechanism creates a valid JWT using `IJwtProvider` and attaches it as a Bearer token.

Anonymous requests must use the corresponding anonymous client helper.

### 7.1. Authenticated Requests

Use the test user model and established account roles when creating authenticated clients.

For example:

```csharp
using var client = CreateClient(
    await CreateUserAsync(CommonAccountRole.Admin));
```

The example illustrates the existing testing convention.

Use the actual roles and test data helpers available in the project.

### 7.2. Anonymous Requests

Use the anonymous client helper for endpoints that do not require authentication or for testing unauthorized access.

Do not manually construct an authenticated identity through a custom test-only authentication scheme.

### 7.3. No Authentication Bypasses

Do not introduce:

- Custom `TestAuthHandler` authentication schemes;
- `X-Test-UserId` authentication headers;
- Direct claims injection that bypasses JWT validation;
- Test-only authorization shortcuts.

Authentication and authorization tests must exercise the actual application mechanisms.

## 8. Test Data

Test data must be created through the established testing helpers.

Use existing helpers before introducing new ones.

Examples of reusable test data operations include:

- Creating an Account;
- Creating a User;
- Assigning an Account role;
- Creating a Booster;
- Creating related business records.

### 8.1. Test Data Helpers

Test data helpers should simplify setup without hiding the behavior being tested.

They must not replace the actual application use case when the test is intended to verify that use case.

For example, when testing an Endpoint that creates an Order, do not create the Order through a direct database insert and then claim that the creation flow was tested.

Direct database seeding is appropriate for preparing prerequisite state that is not part of the use case under test.

### 8.2. Saving Seeded Data

When test setup directly adds data through EF Core, persist it explicitly using the established test setup mechanism.

Do not assume that Wolverine's Command persistence policy applies to direct database seeding performed outside the application pipeline.

### 8.3. Unique Test Data

Use unique values when required to avoid collisions between tests.

For example, email addresses can be generated using a unique identifier.

Avoid relying on fixed records that may remain in the database between tests.

## 9. Test Assertions

Integration Tests must verify more than the HTTP status code.

Where applicable, assert:

- HTTP status code;
- Response body;
- Returned identifiers;
- Error codes or messages;
- Persisted database state;
- Updated Entity state;
- Related records;
- Authorization behavior.

A test that verifies only `200 OK` or `201 Created` is insufficient when the use case is expected to create or modify persistent data.

### 9.1. Successful Scenarios

Successful tests should verify that:

1. The request is accepted.
2. The expected HTTP response is returned.
3. The response contains the expected data.
4. The intended database changes are persisted.
5. Related Domain state is correct.

### 9.2. Failure Scenarios

Failure tests should verify that:

- The expected HTTP status is returned;
- The correct error response is produced;
- No unintended state changes are persisted;
- Existing data remains consistent.

When testing authorization failures, verify that the user cannot access or modify resources outside the allowed scope.

### 9.3. Database Assertions

Use the established database access helpers or DbContext scope for inspecting persisted state.

Database assertions must verify the actual persisted result, not only the in-memory state of an Entity before the request completes.

## 10. Test Naming

Test names must describe the scenario and expected behavior.

Use descriptive method names.

Examples:

```csharp
[Fact]
public async Task Create_WithValidRequest_ShouldCreateAccount()
{
}

[Fact]
public async Task Create_WithInvalidRequest_ShouldReturnBadRequest()
{
}

[Fact]
public async Task GetById_WhenResourceDoesNotExist_ShouldReturnNotFound()
{
}
```

These names illustrate the naming style.

Use the actual HTTP and error behavior of the corresponding Feature.

Avoid vague names such as:

- `Test1`;
- `Works`;
- `ShouldPass`;
- `ValidTest`.

## 11. Test Coverage

Tests should cover meaningful behavior rather than maximize the number of test cases.

For each use case, consider the relevant scenarios:

- Successful execution;
- Invalid input;
- Missing resources;
- Unauthorized access;
- Forbidden access;
- Invalid application state;
- Domain invariant violations;
- Persistence behavior;
- Relevant boundary conditions.

Not every use case requires every scenario.

Choose scenarios based on the actual behavior and risks of the Feature.

When fixing a bug, add a regression test that reproduces the original problem whenever practical.

## 12. Running Tests

Build and test commands must follow the repository's existing development workflow.

Domain Unit Tests can be executed independently of Docker and external infrastructure.

Feature Integration Tests require Docker because they use Testcontainers to run PostgreSQL.

Before running tests that start Docker containers or other external infrastructure, obtain the required user approval according to `AGENTS.md`.

Do not start, stop, or modify shared Docker or Compose infrastructure without approval.

After making changes, run the relevant tests and verify the final build according to the task requirements.

If integration tests cannot be executed because the required infrastructure is unavailable or approval was not provided, report that limitation explicitly.

Never report tests as passed if they were not executed.

## 13. Testing Rules Summary

The following rules are mandatory:

1. Use xUnit for Backend tests.
2. Keep Domain Unit Tests and Feature Integration Tests separate.
3. Domain Unit Tests must not depend on infrastructure.
4. Integration Tests must use the actual HTTP pipeline.
5. Integration Tests must use PostgreSQL through Testcontainers.
6. Do not replace PostgreSQL with EF Core InMemory or SQLite.
7. Integration Test structure must mirror Feature structure.
8. Use one `Tests.cs` class per use case.
9. Use the existing `IntegrationTestBase` and `BoostHubApiFactory`.
10. Use the actual JWT authentication mechanism.
11. Do not introduce test-only authentication bypasses.
12. Reset the database between tests through the established Respawn mechanism.
13. Use existing test data helpers where possible.
14. Seed prerequisite data directly only when appropriate.
15. Verify HTTP responses and persisted database state.
16. Add regression tests for bug fixes where practical.
17. Do not rely on test execution order.
18. Obtain approval before running tests that start Docker containers or external infrastructure.
19. Never report unexecuted tests as passed.

## 14. Related Documentation

| Document | Responsibility |
|---|---|
| `docs/architecture.md` | Overall Backend architecture and project boundaries |
| `docs/backend/application-flow.md` | Endpoint, Wolverine, Handler, and application execution flow |
| `docs/backend/domain-modeling.md` | Aggregate Roots, Entities, Value Objects, and Domain rules |
| `docs/backend/persistence.md` | EF Core, repositories, queries, and persistence |
| `docs/backend/error-handling.md` | Result abstractions, Domain Exceptions, and HTTP error mapping |
| `docs/backend/validation.md` | FluentValidation and Domain validation boundaries |

Related Skills:

- `test-writing`;
- `feature-implementation`;
- `domain-modeling`;
- `ef-core-persistence`;
- `api-endpoint`.