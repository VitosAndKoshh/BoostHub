# Backend Testing

## 1. Overview

This document describes the automated testing approach used in the BoostHub Backend.

It covers the testing levels, project structure, testing tools, infrastructure, database lifecycle, isolation, test data preparation, and conventions for writing and running tests.

The purpose of automated testing is to verify that:

- Domain entities and value objects enforce business rules correctly.
- Features behave correctly when executed through the application pipeline.
- HTTP endpoints return the expected responses.
- Database changes are persisted correctly.
- Existing functionality remains stable when new changes are introduced.

### 1.1. Testing Levels

The Backend currently uses two testing levels:

| Testing Level | Project | Purpose |
|---|---|---|
| Domain Unit Tests | `Domain.UnitTests` | Verify domain behavior and business rules in isolation. |
| Feature Integration Tests | `Features.IntegrationTests` | Verify complete Feature execution through the HTTP pipeline and a real PostgreSQL database. |

There is currently no separate Application Unit Tests project.

Do not introduce additional testing projects or testing levels without a concrete requirement and user approval.

## 2. Testing Stack

The testing infrastructure uses the following libraries and tools:

| Tool | Purpose |
|---|---|
| xUnit | Test framework used to define and execute tests. |
| Testcontainers | Starts a real PostgreSQL container for integration tests. |
| Respawn | Resets the database between integration tests. |
| ASP.NET Core `WebApplicationFactory` | Creates an in-memory test host for the application. |
| ASP.NET Core `TestServer` | Handles HTTP requests inside the test host without requiring a real network server. |
| NSubstitute | Creates substitutes for external dependencies when isolation is necessary. |
| Entity Framework Core | Applies migrations, prepares test data, and verifies persisted database state. |

### 2.1. xUnit

xUnit is the primary testing framework.

Tests are defined using `[Fact]` and grouped into test classes.

The current convention is to use a class named `Tests` inside each test scenario directory.

### 2.2. Testcontainers

Testcontainers provides a real PostgreSQL instance running in a Docker container.

Integration tests use this database instead of an in-memory database or mocked database provider.

This allows tests to verify actual EF Core and PostgreSQL behavior, including persistence, relationships, constraints, and migrations.

### 2.3. Respawn

Respawn resets the PostgreSQL database to a clean state before each integration test.

It removes data created by previous tests while preserving the database schema and EF Core migration history.

### 2.4. WebApplicationFactory and TestServer

`WebApplicationFactory<Program>` creates an instance of the actual ASP.NET Core application in a test environment.

The application runs through `TestServer`, allowing tests to send HTTP requests without starting Kestrel or requiring external network access.

This makes it possible to test the actual application pipeline, including:

- Middleware;
- Routing;
- Authentication and authorization;
- HTTP Endpoints;
- Dependency Injection;
- Wolverine dispatching;
- Feature Handlers;
- EF Core persistence.

The application uses the real registered services unless a specific dependency is replaced for testing.

### 2.5. NSubstitute

NSubstitute is used to create substitutes for dependencies that should not be executed during a test.

It is appropriate for external services or other dependencies that need to be isolated.

Do not use substitutes for EF Core `DbContext`, `DbSet`, or Repositories.

Integration tests must use the real PostgreSQL database and actual persistence implementation.

Domain unit tests should not require mocks or substitutes.

## 3. Project Structure

All Backend test projects and shared testing infrastructure are located under:

`backend/Monolith/tests/`

Current structure:

```text
tests/
├── Domain/
│   └── Domain.UnitTests/
│       ├── Domain.UnitTests.csproj
│       ├── Entities/
│       │   └── Account/
│       │       └── Tests.cs
│       └── ValueObjects/
│           ├── DiscordNickname/
│           │   └── Tests.cs
│           └── Nickname/
│               └── Tests.cs
├── Features/
│   └── Features.IntegrationTests/
│       ├── Booster/
│       │   └── Create/
│       │       └── Tests.cs
│       ├── Features.IntegrationTests.csproj
│       └── PostgresCollection.cs
└── Shared/
    └── Testing.Infrastructure/
        ├── appsettings.Testing.json
        ├── Data/
        │   └── TestData.cs
        ├── Database/
        │   └── PostgresFixture.cs
        ├── Testing.Infrastructure.csproj
        └── Web/
            ├── BoostHubApiFactory.cs
            └── TestAuthHandler.cs
```

### 3.1. Domain.UnitTests

Contains unit tests for the Domain Model.

Tests are organized by domain component:

- `Entities/` — entity behavior and business rules.
- `ValueObjects/` — value object creation, validation, and behavior.

Each component has its own directory containing a `Tests.cs` class.

### 3.2. Features.IntegrationTests

Contains integration tests for application Features.

Tests are organized by Feature and use case:

```text
Features.IntegrationTests/
└── Booster/
    └── Create/
        └── Tests.cs
```

Each use case has its own `Tests.cs` class containing multiple `[Fact]` test cases.

For example, `Booster/Create/Tests.cs` contains tests related to the Booster creation use case.

### 3.3. Testing.Infrastructure

Contains shared infrastructure used by integration tests.

Its responsibilities include:

- Starting and managing the PostgreSQL test container;
- Applying database migrations;
- Resetting the database;
- Creating the application test host;
- Providing test authentication;
- Preparing test data.

Do not place Feature-specific assertions or business scenarios in this project.

Shared infrastructure should contain reusable testing utilities, not test cases.

### 3.4. PostgresCollection

`PostgresCollection.cs` is located directly in `Features.IntegrationTests`.

It defines the xUnit collection used to share the PostgreSQL fixture between integration test classes.

This location is intentional because the collection definition must be discoverable in the test assembly.

## 4. Domain Unit Tests

Domain unit tests verify the behavior of the Domain Model independently of the application infrastructure.

They should focus on:

- Entity creation;
- Value Object creation and validation;
- Business rules;
- State transitions;
- Domain invariants;
- Expected domain errors.

Domain unit tests must not depend on:

- HTTP;
- ASP.NET Core;
- Dependency Injection;
- EF Core;
- PostgreSQL;
- `WebApplicationFactory`;
- External services.

### 4.1. Testing Domain Entities

Test entity factories and domain methods to ensure that entities are created and modified according to their business rules.

For example, an Account creation test can verify:

- The creation timestamp is initialized;
- The initial status is correct;
- The status change timestamp is initialized.

Example:

```csharp
[Fact]
public void Create_ShouldInitializeAccount()
{
    // Arrange & Act
    var account = AccountEntity.Create();

    // Assert
    Assert.NotEqual(default, account.CreatedAt);
    Assert.Equal(AccountStatus.Active, account.Status);
    Assert.NotEqual(default, account.StatusChangedAt);
}
```

### 4.2. Testing Value Objects

Test Value Object factories with both valid and invalid input.

Verify that:

- Valid input produces the expected Value Object;
- Invalid input causes the expected domain exception;
- The exception contains the expected error code.

Example:

```csharp
[Fact]
public void Create_WithEmptyValue_ShouldThrowDomainException()
{
    // Arrange & Act
    var exception = Assert.Throws<DomainException>(
        () => Nickname.Create(""));

    // Assert
    Assert.Equal(
        AccountErrors.InvalidNickname,
        exception.Error);
}
```

Use the actual exception and error properties defined in the project.

### 4.3. Test Organization

Use one `Tests.cs` class per domain component directory.

Multiple `[Fact]` methods can be placed in the same class.

Do not split tests into multiple classes without a practical reason. If a test class becomes difficult to maintain, it can be reorganized separately.

## 5. Feature Integration Tests

Feature integration tests verify the behavior of a Feature through the actual application pipeline.

They use:

- The real ASP.NET Core application;
- The actual HTTP Endpoints;
- The real Dependency Injection container;
- The actual Feature Handlers;
- The real EF Core implementation;
- A real PostgreSQL database.

### 5.1. Request Execution Flow

A typical integration test executes the following flow:

```text
Test
  |
  v
HttpClient
  |
  v
TestServer
  |
  v
ASP.NET Core Pipeline
  |
  v
Middleware
  |
  v
HTTP Endpoint
  |
  v
Wolverine Dispatcher
  |
  v
Feature Handler
  |
  v
Repository / EF Core
  |
  v
PostgreSQL
```

The test sends an HTTP request to the application and verifies the resulting HTTP response and, when relevant, the database state.

This verifies more than an isolated Handler test because it exercises the actual application pipeline.

### 5.2. What to Verify

Integration tests should verify both successful and unsuccessful scenarios.

For successful scenarios, verify:

- The expected HTTP status code;
- The response body and its important fields;
- The expected database changes;
- Relevant relationships and entity states;
- Other observable side effects when applicable.

For unsuccessful scenarios, verify:

- The expected HTTP status code;
- The response body and error code;
- That the operation did not produce unintended database changes.

Not every test needs to inspect the entire database. Verify the state relevant to the behavior being tested.

### 5.3. Test Naming and Organization

Follow the existing Feature and use case directory structure.

Example:

```text
Features.IntegrationTests/
└── Booster/
    └── Create/
        └── Tests.cs
```

Use descriptive test method names that communicate the scenario and expected result.

For example:

```csharp
[Fact]
public async Task CreateBooster_WithValidRequest_ShouldCreateBoosterAndApplication()
{
    // Arrange

    // Act

    // Assert
}
```

Use the `Scenario_ExpectedResult` naming convention.

Multiple scenarios for the same use case belong in the same `Tests.cs` class.

## 6. Test Infrastructure

### 6.1. PostgresFixture

`PostgresFixture` manages the lifecycle of the PostgreSQL test database.

Its responsibilities are:

1. Start the PostgreSQL container.
2. Provide the container connection string.
3. Apply EF Core migrations.
4. Open a database connection for Respawn.
5. Create and configure the Respawner.
6. Expose a method for resetting the database.
7. Dispose of the connection and container after the collection finishes.

The fixture uses a PostgreSQL Docker image and creates the test database.

Migrations are applied once during fixture initialization, not before every test.

The fixture does not prepare Feature-specific test data.

### 6.2. PostgresCollection

`PostgresCollection` defines a shared xUnit collection for integration tests.

Test classes using this collection share the same `PostgresFixture` instance.

This means:

- One PostgreSQL container is used for the collection;
- The database is shared between test classes in that collection;
- The fixture is initialized once for the collection;
- The fixture is disposed of after the collection finishes.

Tests within the same xUnit collection are not executed in parallel.

Separate collections may execute in parallel, so they must not share database state or resources in an unsafe way.

### 6.3. BoostHubApiFactory

`BoostHubApiFactory` is based on `WebApplicationFactory<Program>`.

It creates the application test host and configures it to use the test environment.

Its responsibilities include:

- Loading `appsettings.Testing.json`;
- Configuring the Testing environment;
- Replacing the PostgreSQL connection string with the test container connection string;
- Replacing the default authentication scheme with the test authentication scheme.

The factory allows integration tests to execute requests against the actual application without starting a production server.

### 6.4. TestAuthHandler

`TestAuthHandler` provides authentication specifically for integration tests.

It uses a custom HTTP request header:

```text
X-Test-UserId
```

The test sends a user ID through this header.

The handler validates the GUID and creates an authenticated principal containing the corresponding `sub` claim.

This allows the application to use the same `IUserContext` implementation as in production while avoiding JWT generation and validation in integration tests.

Behavior:

- Missing header — authentication returns `NoResult`;
- Invalid GUID — authentication fails;
- Valid GUID — an authenticated principal is created with the subject claim.

Example:

```csharp
client.DefaultRequestHeaders.Add(
    TestAuthHandler.UserIdHeader,
    userId.ToString());
```

The test authentication scheme must only be registered in the testing environment. It must never be enabled in production.

Endpoints that require additional claims or roles must receive the corresponding test authentication context.

### 6.5. TestData

`TestData` is a helper class for preparing common test entities.

It receives an `AppDbContext` instance and provides methods for creating and adding entities to the database context.

Examples include:

- Creating Accounts;
- Creating Customers;
- Creating Boosters;
- Seeding required Roles.

`TestData` is an ordinary helper class.

Do not introduce Builders, Object Mothers, or other test data creation patterns unless there is a concrete need and user approval.

The helper must not call `SaveChangesAsync`.

The test is responsible for saving all arranged data explicitly.

Example:

```csharp
var testData = new TestData(dbContext);

var customer = await testData.CreateCustomerAsync();
var booster = await testData.CreateBoosterAsync();

await dbContext.SaveChangesAsync();
```

This keeps database persistence under the control of the test.

## 7. Database Lifecycle and Test Isolation

### 7.1. PostgreSQL Container Lifecycle

The PostgreSQL container is started once per xUnit collection through `PostgresFixture`.

During initialization:

1. The container starts.
2. EF Core migrations are applied.
3. A database connection is opened.
4. Respawn is configured for the `public` schema.
5. The EF Core migration history table is excluded from resets.

The database schema remains available for all tests in the collection.

### 7.2. Respawn and Database Reset

Respawn resets the database before each integration test.

The test class implements `IAsyncLifetime` and invokes `ResetDatabaseAsync` in `InitializeAsync`.

Example:

```csharp
public sealed class Tests(PostgresFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync()
        => fixture.ResetDatabaseAsync();

    public Task DisposeAsync()
        => Task.CompletedTask;
}
```

xUnit calls `InitializeAsync` before each `[Fact]` execution for that test class instance.

The reset removes data from previous tests while preserving the schema and migration history.

`WebApplicationFactory`, `HttpClient`, and `DbContext` do not reset the database automatically.

### 7.3. Test Isolation Rules

Every integration test must be independent.

Follow these rules:

- Reset the database before each test;
- Arrange all required data inside the test;
- Do not rely on data created by another test;
- Do not rely on shared seeded business data;
- Save arranged data explicitly;
- Dispose of clients, scopes, and other resources;
- Await all database operations before the test finishes.

Do not reset the database while an API request, DbContext operation, or other database operation from the previous test is still running.

The database is shared within the collection, so test isolation depends on the reset lifecycle being respected.

### 7.4. Test Lifecycle

The lifecycle of a typical integration test is:

```text
PostgresFixture.InitializeAsync()
    |
    |-- Start PostgreSQL container
    |-- Apply migrations
    |-- Open connection
    |-- Configure Respawn
    |
    v
Test class instance created
    |
    v
Tests.InitializeAsync()
    |
    |-- Reset database
    |
    v
Test execution
    |
    |-- Arrange
    |-- Act
    |-- Assert
    |
    v
Tests.DisposeAsync()
    |
    v
Next test
    |
    v
PostgresFixture.DisposeAsync()
    |
    |-- Dispose connection
    |-- Dispose PostgreSQL container
```

The fixture lifecycle is managed by xUnit through the collection fixture mechanism.

## 8. Mocking and Test Doubles

Use real dependencies whenever practical, especially in integration tests.

### 8.1. Domain Unit Tests

Domain unit tests must not use mocks or substitutes.

Domain behavior should be tested directly through entities, value objects, and domain methods.

### 8.2. Feature Integration Tests

Integration tests must use:

- Real PostgreSQL;
- Real EF Core;
- Real repositories;
- Real application services;
- The actual HTTP pipeline.

Do not mock:

- `DbContext`;
- `DbSet`;
- Repositories;
- EF Core persistence behavior.

Mocking these components would bypass the actual persistence implementation and could hide problems that integration tests are intended to detect.

### 8.3. External Dependencies

External services may be replaced with substitutes or fakes when executing the real service is unnecessary, unavailable, expensive, or unreliable.

Use NSubstitute when a dependency needs to be substituted.

Keep substitutions limited to the dependencies that actually require isolation.

Do not introduce unnecessary mocking into tests.

## 9. Test Data Preparation

### 9.1. Arrange Data Explicitly

Each test must prepare its own required data.

Use `TestData` for common entity creation where appropriate.

For scenarios requiring specific states or relationships, create the necessary entities directly in the test.

The test should make its required initial state clear.

### 9.2. Saving Changes

`TestData` methods only add entities to the provided DbContext.

They must not save changes automatically.

The test controls when arranged data is persisted:

```csharp
await dbContext.SaveChangesAsync();
```

This allows multiple entities to be arranged together and saved in one operation.

### 9.3. No Shared Business Seeds

Do not rely on data from previous tests or a shared database seed.

If a test requires Roles, Accounts, Users, or other entities, arrange them explicitly.

A helper such as `SeedRolesAsync` may be used to prepare common reference data, but the test must still save the changes itself.

## 10. Writing Tests

### 10.1. Arrange / Act / Assert

Organize test methods using three logical sections:

- **Arrange** — prepare the required state and dependencies;
- **Act** — execute the behavior being tested;
- **Assert** — verify the expected result.

Example:

```csharp
[Fact]
public async Task CreateBooster_WithValidRequest_ShouldCreateBoosterAndApplication()
{
    // Arrange

    // Act

    // Assert
}
```

Keep each section focused on its responsibility.

### 10.2. Test One Scenario at a Time

Each `[Fact]` should verify one scenario and its expected outcome.

A test may contain multiple assertions when they all verify the same scenario.

For example, a successful Booster creation test may verify:

- The HTTP response;
- The created Booster;
- The initial Booster Application;
- The assigned Booster Role.

These assertions describe the outcome of one use case.

### 10.3. Test Success and Failure Cases

Do not test only successful execution.

For each use case, identify relevant failure scenarios based on its business rules and application behavior.

Examples may include:

- Missing or invalid input;
- Unauthorized requests;
- Forbidden operations;
- Invalid entity state;
- Conflicting existing data;
- Missing required resources.

Test only scenarios that are relevant to the actual use case.

### 10.4. Assertions

Use xUnit assertions.

For Domain Unit Tests, verify the expected exception type and domain error code when testing invalid behavior.

For Feature Integration Tests, verify the HTTP status code and response body. Also verify database state when the operation is expected to change it.

Prefer assertions that verify observable behavior instead of implementation details.

### 10.5. Avoid Test Dependencies

Tests must not depend on:

- Execution order;
- Data created by other tests;
- Shared mutable state;
- A specific test having run previously.

Every test must be independently executable.

## 11. Running Tests

Run commands from the Backend Solution root directory.

### 11.1. Run All Tests

```bash
dotnet test
```

This runs all test projects included in the Backend Solution.

### 11.2. Run Specific Tests

Use the standard xUnit filtering mechanism through `--filter`.

For example:

```bash
dotnet test --filter "FullyQualifiedName~Booster.Create"
```

This runs tests whose fully qualified names contain `Booster.Create`.

You can use filters to run an individual test, a test class, or a group of related tests.

### 11.3. When to Run Tests

During development:

- Run relevant tests after making changes;
- Use filters to shorten feedback cycles;
- Run the full test suite before committing.

A successful full test run is mandatory before creating a commit for Backend changes.

## 12. TDD Workflow

When implementing new functionality, follow a Test-Driven Development workflow.

The purpose is to define expected behavior before implementation and verify that the implementation satisfies it.

### 12.1. Workflow

1. **Inspect the requirements and existing implementation.**

   Understand the use case, architecture, existing conventions, and relevant business rules.

2. **Identify test scenarios.**

   Define successful scenarios, expected failures, and relevant side effects.

3. **Write tests first.**

   Implement tests that describe the expected behavior before implementing the new functionality.

4. **Verify that the tests fail.**

   Run the tests and confirm that they fail because the required functionality is missing or behaves incorrectly.

   A compilation error or unrelated infrastructure failure does not count as the expected TDD failure.

5. **Implement the functionality.**

   Write the minimum implementation necessary to satisfy the tests while following the existing architecture.

6. **Run the relevant tests again.**

   Verify that the new tests pass.

7. **Run the full test suite.**

   Confirm that the changes do not break existing functionality.

8. **Build the Backend.**

   Run `dotnet build` and verify that the solution builds successfully.

### 12.2. Testing Scope

Do not automatically create unit tests for every Handler.

Choose the testing level based on the behavior being verified.

- Domain rules belong in Domain Unit Tests.
- Complete application use cases belong in Feature Integration Tests.
- External dependencies may be substituted when necessary.

Do not introduce separate Application Unit Tests without a concrete requirement and user approval.

## 13. Mandatory Verification Before Commit

Before creating a commit for Backend changes, the agent must:

1. Run `dotnet build` successfully.
2. Run the full test suite using `dotnet test`.
3. Verify that all tests pass.
4. Review the resulting Git Diff.
5. Ensure that no unrelated changes are included.

If the build or tests fail, the agent must report the failure accurately and must not claim that the task is complete.

