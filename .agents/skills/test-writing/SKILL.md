---
name: test-writing
description: Create and maintain BoostHub backend tests using xUnit, Domain Unit Tests, Feature Integration Tests, PostgreSQL Testcontainers, Respawn, WebApplicationFactory, real JWT authentication, and the established Testing.Infrastructure conventions.
---

# Test Writing

## Purpose

This Skill defines how to create, modify, and maintain automated tests for the BoostHub backend.

Tests must verify actual application and Domain behavior, detect regressions, and remain maintainable as the application evolves.

Follow the existing testing architecture and conventions.

Do not introduce alternative testing approaches, additional frameworks, or new test infrastructure without explicit user approval.

Detailed testing architecture, project structure, infrastructure configuration, and lifecycle rules are documented in:

`docs/backend/testing.md`

This Skill defines the practical workflow and implementation rules for writing tests.

## 1. Preparation

Before writing tests:

1. Read `AGENTS.md` and relevant project documentation.
2. Read `docs/backend/testing.md`.
3. Read this Skill.
4. Inspect the existing test projects and their structure.
5. Inspect tests for the same or neighboring Domain components and Features.
6. Inspect the production implementation being tested.
7. Identify the expected behavior and relevant edge cases.
8. Determine which test level is appropriate.
9. Inspect the existing testing infrastructure before introducing or modifying test setup.

Do not assume that the existing implementation is correct simply because it already exists.

Do not invent business rules or expected behavior.

If the requirements are ambiguous, ask the user before writing tests that would establish uncertain behavior as an application contract.

Avoid unnecessary inspection. Reuse already inspected files and established patterns.

## 2. Test Levels

BoostHub currently uses two test levels:

- Domain Unit Tests.
- Feature Integration Tests.

Do not introduce another test project or test level without explicit user approval.

### 2.1. Domain Unit Tests

Project:

`Domain.UnitTests`

Use Domain Unit Tests to verify isolated Domain behavior.

Appropriate subjects include:

- Entity creation.
- Aggregate Root behavior.
- Dependent Entity behavior through the owning Aggregate Root.
- Value Object creation.
- Value Object validation.
- Domain invariants.
- Business rules.
- State transitions.
- Domain exceptions and error codes.

Domain Unit Tests must not depend on:

- PostgreSQL.
- EF Core.
- `AppDbContext`.
- HTTP.
- `WebApplicationFactory`.
- Dependency Injection.
- Application startup.
- External services.

Test Domain components directly through their public behavior.

Do not mock Domain Entities or Value Objects.

### 2.2. Feature Integration Tests

Project:

`Features.IntegrationTests`

Use Feature Integration Tests to verify application use cases and their interactions with infrastructure.

Appropriate subjects include:

- HTTP Endpoint behavior.
- Handler execution through Wolverine.
- Application validation.
- Authentication and authorization.
- Repository and Query interactions with PostgreSQL.
- Persistence changes.
- Result-to-HTTP error mapping.
- Complete application use cases.

For HTTP Features, execute requests through `HttpClient` created by the established `BoostHubApiFactory`.

Use the actual application pipeline and PostgreSQL Testcontainer.

The intended execution flow is:

```text
HTTP Request
    |
    v
Test Server
    |
    v
Endpoint
    |
    v
Wolverine
    |
    v
Handler
    |
    v
PostgreSQL
    |
    v
HTTP Response
```

Do not invoke a Handler directly when the purpose of the test is to verify the complete HTTP application flow.

### 2.3. Avoiding Redundant Tests

Do not create multiple tests that verify the same behavior at different levels without a meaningful reason.

Examples:

- A Value Object invariant should normally be tested through a Domain Unit Test.
- An HTTP Endpoint should be tested through a Feature Integration Test.
- A Handler's persistence behavior should be verified through an integration test when it is part of the use case.
- Do not create a Domain Unit Test merely to verify that a Handler calls a Repository method.

Do not automatically create unit tests for every Handler.

Do not introduce an Application Unit Tests project without a concrete need and explicit user approval.

## 3. Test Project Structure

Follow the established directory structure.

### 3.1. Domain Unit Tests

```text
Domain.UnitTests/
├── Entities/
│   └── Account/
│       └── Tests.cs
└── ValueObjects/
    ├── DiscordNickname/
    │   └── Tests.cs
    └── Nickname/
        └── Tests.cs
```

Rules:

- Organize tests by Domain component.
- Use the component name as the directory name.
- Use `Tests.cs` as the test class name.
- Keep tests for one component in the same class initially.
- Split classes only when doing so improves readability or maintainability.

### 3.2. Feature Integration Tests

```text
Features.IntegrationTests/
├── Booster/
│   └── Create/
│       └── Tests.cs
└── ...
```

Rules:

- Organize tests by Feature.
- Inside each Feature, organize tests by use case.
- Use `Tests.cs` as the test class name.
- Keep scenarios for the same use case in one class initially.
- Do not place unrelated use cases in the same test class.
- The test directory structure must mirror the corresponding Feature structure.

### 3.3. Shared Testing Infrastructure

Shared infrastructure is located in:

`tests/Shared/Testing.Infrastructure`

Existing components include:

- `PostgresFixture`
- `BoostHubApiFactory`
- `IntegrationTestBase`
- `TestData`
- `TestUser`
- `appsettings.Testing.json`

Reuse these components.

Do not duplicate shared infrastructure inside individual test projects.

`PostgresCollection.cs` must remain in the consuming integration test assembly because the xUnit collection definition belongs to that assembly.

Do not move it into `Testing.Infrastructure`.

Before using a helper or fixture method, inspect its actual implementation and signature. Do not assume methods exist based only on their names.

## 4. Writing Domain Unit Tests

### 4.1. General Rules

A Domain Unit Test must verify a specific Domain behavior.

Use the public factory methods and behavior methods exposed by the Domain component.

Follow these principles:

- Test one meaningful behavior per test.
- Use realistic input values.
- Verify returned values and resulting state.
- Verify Domain exceptions for invalid operations.
- Verify the corresponding Domain Error when applicable.
- Do not depend on infrastructure.
- Do not test private methods or internal implementation details.

### 4.2. Entity Creation

When testing Entity creation, verify all relevant initial state.

For example, an Account creation test may verify:

- The Entity was created.
- `CreatedAt` is initialized.
- The initial status is correct.
- `StatusChangedAt` is initialized.

Do not assert every property mechanically. Assert the properties that define the expected creation behavior.

### 4.3. Aggregate Root Behavior

Aggregate Root tests must verify the behavior exposed by the Aggregate Root.

When an operation changes dependent Entities:

- Invoke the Aggregate Root behavior method.
- Verify the resulting Aggregate state.
- Verify the affected dependent Entity state through the Aggregate Root's exposed read-only collection or other public access.
- Verify relevant Aggregate-wide invariants.
- Verify that invalid operations are rejected.

Do not modify dependent Entity state directly in tests to simulate an Aggregate operation.

Do not test an Aggregate operation by bypassing its Aggregate Root.

### 4.4. Value Objects

For Value Objects, consider:

- Valid input.
- Empty input.
- Whitespace-only input.
- Invalid format.
- Minimum and maximum lengths.
- Boundary values.
- Equality behavior, when relevant.

Only test constraints that actually belong to the Value Object.

Do not duplicate application-level validation tests here.

### 4.5. Domain Exceptions

When an operation violates a Domain invariant, verify the expected `DomainException` and its Domain Error.

Example:

```csharp
var exception = Assert.Throws<DomainException>(
    () => Nickname.Create(string.Empty));

Assert.Equal(AccountErrors.InvalidNickname, exception.Error);
```

Use the actual exception and error properties exposed by the project.

Do not assert only that an exception occurred when the specific Domain Error is part of the expected behavior.

### 4.6. State Transitions

When testing state changes:

1. Create the Entity or Aggregate in a valid initial state.
2. Execute the public behavior method.
3. Verify the resulting state.
4. Verify related properties that must change together.
5. Test invalid transitions when the Domain defines restrictions.

Do not modify Entity state directly in tests to simulate a transition.

Use the actual Domain behavior methods.

## 5. Writing Feature Integration Tests

### 5.1. General Rules

Integration tests must verify the complete relevant application behavior.

For HTTP Features:

- Use the established `IntegrationTestBase`.
- Create an `HttpClient` through the base class.
- Prepare the required database state.
- Send an HTTP request.
- Assert the HTTP response.
- Verify persisted state when relevant.

Do not replace the actual application pipeline with manually constructed Handlers or mocked Repositories.

### 5.2. Test Class Structure

Follow the established class structure:

```csharp
[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture)
    : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Example_Scenario_ExpectedResult()
    {
        // Arrange

        // Act

        // Assert
    }
}
```

Use the actual constructors and lifecycle methods from the current `IntegrationTestBase`.

Do not independently implement database initialization or reset logic when the base class already provides it.

Do not add redundant `IAsyncLifetime` implementations when lifecycle management is already handled by the base class.

### 5.3. Arrange

Prepare all required test data before executing the request.

Use the existing `TestData` helpers for reusable Entity creation.

Use the test infrastructure's database access when preparing initial state is necessary.

Example:

```csharp
var user = await CreateUserAsync(CommonAccountRole.Customer);

using var client = CreateClient(user);
```

This example illustrates the general setup flow. Inspect the actual helper signatures and available roles before using them.

Rules:

- Create only the data required by the scenario.
- Use unique values when uniqueness constraints apply.
- Do not depend on records from previous tests.
- Do not use production database data.
- Do not put test-specific setup logic into production code.
- Do not hide complex business scenarios inside generic helper methods.
- Persist arranged test data explicitly when required by the helper or test setup.

### 5.4. Authentication

Integration tests must use the actual JWT authentication pipeline.

The established testing infrastructure uses `IJwtProvider` to generate valid JWT tokens for test users.

Use `CreateUserAsync` and `CreateClient` from `IntegrationTestBase` where appropriate.

Example:

```csharp
var user = await CreateUserAsync(CommonAccountRole.Customer);

using var client = CreateClient(user);
```

The actual helper arguments and available role definitions must be inspected before use.

Rules:

- Use real user records from the test database when the use case requires them.
- Use actual JWT tokens generated through `IJwtProvider`.
- Send authentication through the normal Bearer token mechanism implemented by `CreateClient`.
- Do not manually construct JWT tokens for ordinary integration tests.
- Do not bypass authentication when authentication is part of the behavior being tested.
- Do not introduce `X-Test-UserId` or another custom identity header.
- Do not introduce a test authentication handler as a replacement for the production JWT authentication scheme.
- Do not modify production authentication configuration to accommodate tests.

For authorization tests, verify both permitted and rejected access where relevant.

Test the actual authorization behavior, including role and resource ownership requirements.

### 5.5. Act

Execute the actual application operation.

For HTTP Features, use the appropriate `HttpClient` method:

- `GetAsync`
- `PostAsJsonAsync`
- `PutAsJsonAsync`
- `PatchAsJsonAsync`
- `DeleteAsync`

Use the actual API route and request contract.

Do not call the Handler directly as a substitute for the HTTP request.

Await all asynchronous operations.

### 5.6. Assert HTTP Responses

Verify the expected HTTP status code.

Examples:

- Successful request.
- Invalid request.
- Unauthorized request.
- Forbidden request.
- Missing resource.
- Conflict.

Use the status code defined by the actual API contract.

When the response body is meaningful, deserialize and assert the relevant fields.

Do not assert arbitrary implementation details or the entire serialized response when only a small part of the contract matters.

### 5.7. Assert Database State

When a use case modifies persistent state, verify the resulting database state.

Examples:

- An Entity was created.
- Related Entities were created.
- A status was updated.
- A relationship was persisted.
- A role assignment was created.
- No unintended records were added.

Use a separate `DbContext` scope for assertions after the HTTP request.

Example:

```csharp
await using var scope = Factory.Services.CreateAsyncScope();

var dbContext = scope.ServiceProvider
    .GetRequiredService<AppDbContext>();

var entity = await dbContext.Entities
    .SingleOrDefaultAsync(x => x.Id == entityId);

Assert.NotNull(entity);
```

Adapt the example to the actual `IntegrationTestBase` property names and available DbSets.

Rules:

- Verify persisted state rather than relying only on the HTTP response.
- Use a fresh context for assertions when necessary to avoid relying on tracked state from setup.
- Assert all important related records when the use case creates or modifies multiple Entities.
- Verify that failed operations do not persist unintended changes when relevant.

### 5.8. Testing Failure Scenarios

Integration tests must cover relevant failure scenarios.

Depending on the use case, consider:

- Missing required data.
- Invalid request values.
- Missing related Entities.
- Duplicate operations.
- Invalid Entity state.
- Unauthorized access.
- Forbidden access.
- Resource ownership violations.
- Conflicting operations.

For each scenario, verify:

1. The request reaches the expected application behavior.
2. The response matches the API contract.
3. The database does not contain unintended changes.
4. Existing data remains in the expected state.

Do not create artificial failure scenarios that have no corresponding requirement or business rule.

## 6. Database Lifecycle and Isolation

Use the existing `PostgresFixture`, `PostgresCollection`, and `IntegrationTestBase`.

### 6.1. Fixture Responsibilities

The existing infrastructure uses:

- PostgreSQL Testcontainers.
- EF Core migrations.
- Respawn.
- `PostgresFixture`.
- `BoostHubApiFactory`.
- `IntegrationTestBase`.

The fixture is responsible for the shared PostgreSQL container and database lifecycle.

`IntegrationTestBase` provides the common test lifecycle and application setup.

The database is reset before each test through the established infrastructure.

Do not manually create another PostgreSQL container for individual tests.

Do not independently duplicate the database reset mechanism.

### 6.2. Test Isolation

Every integration test must be independent.

Rules:

- Reset the database before each test through the established base class and fixture.
- Prepare all required records within the test.
- Do not rely on another test having executed first.
- Do not share mutable Entity instances between tests.
- Await database operations before disposing their scopes.
- Dispose clients and scopes appropriately.
- Do not run concurrent operations against the shared database within a test unless concurrency is the explicit subject of the test.

Tests in the same xUnit collection are not executed in parallel.

Different collections may execute in parallel. Account for this when introducing additional collections or shared database resources.

Do not change xUnit parallelization settings without a concrete reason.

### 6.3. Migrations and Schema

Use the migrations applied by `PostgresFixture`.

Do not create or modify production migrations merely to prepare test data.

Do not manually manipulate migration history.

When a test requires new schema behavior, implement the appropriate production migration through the established migration workflow and obtain the required approval for infrastructure operations.

## 7. Test Data

Use the existing `TestData` and `IntegrationTestBase` helpers for common setup operations.

Rules:

- Inspect available helper methods before using them.
- Keep helpers simple.
- Return created Entities or test users when the test needs their identifiers or properties.
- Allow tests to customize values through parameters when useful.
- Do not hide complex business scenarios inside generic helper methods.
- Do not put assertions inside `TestData`.
- Do not create Builders, Object Mothers, or elaborate fixture abstractions.
- Do not introduce a new shared helper for a single trivial operation.

Test setup owns the persistence of arranged data.

Do not assume that a helper persists changes automatically. Inspect its implementation and explicitly call `SaveChangesAsync` through the test setup when required.

Do not add persistence calls inside helpers merely to hide their side effects.

If a scenario requires special relationships or unusual state, arrange that state explicitly in the test rather than introducing a generic abstraction prematurely.

## 8. Mocking and Test Doubles

Use real application components whenever practical.

### 8.1. Domain Unit Tests

Do not use mocks in Domain Unit Tests.

Domain behavior must be tested directly.

### 8.2. Feature Integration Tests

Use the real:

- ASP.NET Core application pipeline.
- JWT authentication.
- Wolverine dispatcher.
- EF Core.
- PostgreSQL.
- Repository implementations.
- Query implementations.

Do not mock:

- `AppDbContext`.
- `DbSet`.
- Repository implementations.
- PostgreSQL persistence behavior.
- Authentication behavior that is part of the scenario.

### 8.3. NSubstitute

NSubstitute is the established library for substituting external dependencies when a test genuinely requires it.

Use it for dependencies that are outside the scope of the test and cannot reasonably be exercised through real infrastructure.

Rules:

- Substitute only the required dependency.
- Configure only the behavior relevant to the scenario.
- Verify interactions only when the interaction itself is part of the expected behavior.
- Avoid excessive call verification.
- Do not use substitutes to recreate the behavior of real application components.

Do not introduce another mocking library.

Do not add NuGet packages without explicit user approval.

## 9. Test Naming and Structure

Use descriptive test names.

Follow the existing naming pattern:

`Method_Scenario_ExpectedResult`

Examples:

```csharp
[Fact]
public async Task CreateBooster_WithValidRequest_ShouldCreateBoosterAndApplication()
{
}

[Fact]
public async Task CreateBooster_WithInactiveAccount_ShouldReturnForbidden()
{
}
```

Names must describe:

- The operation being tested.
- The relevant scenario.
- The expected outcome.

Avoid vague names such as:

- `Test1`
- `ShouldWork`
- `ValidRequest`
- `CreateTest`

Use `[Fact]` for individual test scenarios.

Do not introduce `[Theory]` and `[InlineData]` merely to reduce the number of methods. Use them when multiple input cases genuinely represent the same behavior and the resulting test remains readable.

## 10. Test Method Structure

Use Arrange / Act / Assert.

### Arrange

Prepare the minimum required state and dependencies.

### Act

Execute the operation being tested.

### Assert

Verify the expected observable behavior.

Example:

```csharp
[Fact]
public void Create_WithInvalidValue_ShouldThrowDomainException()
{
    // Arrange
    var value = string.Empty;

    // Act
    var exception = Assert.Throws<DomainException>(
        () => Nickname.Create(value));

    // Assert
    Assert.Equal(AccountErrors.InvalidNickname, exception.Error);
}
```

For asynchronous tests:

- Return `Task`.
- Use `async` and `await`.
- Do not use `.Result` or `.Wait()`.
- Await all relevant operations.

Keep each test focused.

Do not introduce unnecessary helper methods for a test that is already straightforward.

Extract repeated setup only when it improves readability and reduces meaningful duplication.

## 11. Assertions

Use xUnit's built-in `Assert` methods.

Do not introduce FluentAssertions or another assertion library without explicit user approval.

Prefer assertions that clearly describe the expected behavior.

Examples:

```csharp
Assert.NotNull(entity);
Assert.Equal(expected, actual);
Assert.True(condition);
Assert.False(condition);
Assert.Empty(collection);
Assert.Single(collection);
```

For exceptions:

```csharp
var exception = Assert.Throws<DomainException>(
    () => operation());

Assert.Equal(expectedError, exception.Error);
```

For asynchronous exceptions, use the corresponding asynchronous assertion.

Avoid assertions that:

- Verify irrelevant implementation details.
- Depend on internal execution order.
- Assert the same behavior multiple times.
- Make tests brittle when unrelated implementation details change.

Prefer a small number of meaningful assertions over many redundant assertions.

## 12. Writing Tests for Existing Features

When extending or fixing an existing Feature:

1. Inspect the current implementation.
2. Inspect existing tests for the use case.
3. Identify which behaviors are affected by the change.
4. Identify missing test scenarios.
5. Add or update the relevant tests.
6. Verify that existing behavior remains correct.
7. Run the targeted tests.
8. Run the full suite after completing the changes.

Do not rewrite unrelated tests.

Do not change test expectations merely to make an incorrect implementation pass.

When an existing test conflicts with a changed requirement:

- Determine whether the requirement or implementation changed.
- Update the test only when the expected behavior has legitimately changed.
- Preserve tests that still represent valid requirements.

## 13. Test-First Workflow

For new behavior, follow the test-first workflow when required by the selected development mode and task.

The general workflow is:

1. Understand the requested behavior.
2. Define the relevant test scenarios.
3. Choose the appropriate test level.
4. Write the tests before the production implementation when the selected mode requires it.
5. Run the tests and verify that they fail for the expected reason.
6. Implement the required behavior.
7. Run the targeted tests.
8. Fix failures without weakening valid assertions.
9. Add additional tests for relevant edge cases discovered during implementation.
10. Run the full test suite.
11. Run `dotnet build`.

A test must fail because the expected behavior is not implemented, not because of an invalid test setup, compilation error, or broken test infrastructure.

Do not change the production implementation merely to satisfy an incorrect test expectation.

Do not weaken or remove meaningful assertions to obtain a passing test result.

Do not treat test-first implementation as a separate development mode. Follow the mode selected by the user in `docs/development-modes.md`.

## 14. Running Tests

Run all tests from the Backend Solution root:

```bash
dotnet test
```

Run selected tests during development:

```bash
dotnet test --filter "FullyQualifiedName~Booster.Create"
```

Use filtered execution for faster feedback while working on a specific component or use case.

Before completing Backend changes, run both:

```bash
dotnet build
dotnet test
```

Both commands must complete successfully unless execution is blocked by an environmental issue or the selected development mode explicitly limits verification.

Rules:

- Do not claim that tests passed if they were not executed successfully.
- If execution is blocked by an environmental problem, report the exact problem.
- Do not treat blocked tests as successful.
- Do not repeat successful test runs when no relevant code has changed.
- Do not run Docker, Docker Compose, database migrations, or external infrastructure operations without explicit user approval.

## 15. Test Quality Checklist

Before considering a test complete, verify:

- [ ] The test verifies a meaningful behavior.
- [ ] The correct test level was selected.
- [ ] The test follows the existing project structure.
- [ ] The test name describes the scenario and expected result.
- [ ] Arrange / Act / Assert is clear.
- [ ] The test is independent of other tests.
- [ ] All asynchronous operations are awaited.
- [ ] Domain behavior is tested without infrastructure.
- [ ] Aggregate behavior is tested through the Aggregate Root.
- [ ] Integration tests use the actual application pipeline and PostgreSQL when required.
- [ ] Integration tests use actual JWT authentication when authentication is required.
- [ ] Database state is reset through the established fixture and base class.
- [ ] Test data is prepared explicitly.
- [ ] Test helpers do not hide persistence side effects.
- [ ] Assertions verify observable behavior.
- [ ] No unnecessary mocks or abstractions were introduced.
- [ ] The test fails for the expected reason when the behavior is missing.
- [ ] The targeted tests pass after implementation.
- [ ] The full test suite passes when required.
- [ ] `dotnet build` succeeds when required.

Apply only the items relevant to the current task.

## 16. Completion Report

After writing or modifying tests, provide a concise report containing:

1. Test project and files created or modified.
2. Test level used and why.
3. Scenarios covered.
4. Important setup or infrastructure decisions.
5. Whether tests were written before production implementation and what the initial failure demonstrated, when applicable.
6. Targeted test execution results.
7. Full test suite result.
8. Build result.
9. Remaining untested scenarios or infrastructure limitations.

Do not claim coverage that the tests do not provide.

Do not claim successful execution if a command was not run or failed.