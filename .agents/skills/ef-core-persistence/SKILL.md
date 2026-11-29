---
name: ef-core-persistence
description: Implement and modify BoostHub persistence using EF Core and PostgreSQL, following the established Repository and Feature-owned Query abstractions, entity configurations, LINQ Query Syntax, Unit of Work, transaction handling, and migration conventions. Use when changing database access, persistence mappings, repositories, queries, or database schema.
---

# EF Core Persistence

## Purpose

This Skill defines how to implement and modify persistence-related functionality in BoostHub.

The objective is to keep database access consistent with the established architecture while preserving Domain integrity, correct transaction behavior, and predictable database operations.

Persistence code must follow the existing separation between:

- Domain Entities and Value Objects.
- Application persistence abstractions.
- Feature-owned Query contracts and Projections.
- PostgreSQL and EF Core implementations.

Do not introduce alternative persistence patterns or abstractions without an explicit architectural reason and user approval.

## 1. Context and Preparation

Before implementing persistence changes:

1. Read `AGENTS.md`, `README.md`, and `architecture.md` if they have not already been reviewed or may have changed.
2. Read the relevant backend documentation:
   - `docs/backend/persistence.md`
   - `docs/backend/domain-modeling.md`
   - `docs/backend/application-flow.md`
   - `docs/backend/error-handling.md`
3. Read this Skill and other directly relevant Skills.
4. Inspect `AppDbContext` and the relevant EF Core configurations.
5. Inspect the corresponding Domain Entity and Value Object definitions.
6. Inspect existing Repository contracts and implementations.
7. Inspect the relevant Feature Query contracts and Projections.
8. Inspect the Unit of Work implementation and dependency injection registration when transaction behavior is involved.
9. Inspect existing migrations when modifying the database schema.

Reuse existing implementations and conventions wherever possible.

Do not repeat inspections that are unnecessary for the current task.

If a requested persistence change requires modifying architectural boundaries or introducing a new persistence mechanism, explain the reason and obtain user approval before proceeding.

## 2. Persistence Architecture

The current persistence implementation uses:

- PostgreSQL as the relational database.
- EF Core for ORM and database access.
- Domain Entities directly as persisted entities.
- Repository abstractions for Entity access and modifications.
- Feature-owned Query contracts for read operations.
- `IUnitOfWork` for saving changes and managing transactions.

There are no separate persistence Entity models.

### 2.1. Project Responsibilities

`Core.Application` owns:

- `IUnitOfWork`.
- Repository interfaces.
- Other persistence-related Application ports.

`Core.Features` owns:

- Feature-specific Query contracts (`IQueries`).
- Feature-specific Projections.

`Adapters.Outbound.Postgres` owns:

- `AppDbContext`.
- EF Core Entity configurations.
- Repository implementations.
- Feature Query implementations.
- Unit of Work implementation.
- PostgreSQL-specific persistence behavior.

`Migrations` owns database migration infrastructure.

Do not move these responsibilities between projects without explicit approval.

### 2.2. Dependency Boundaries

Persistence implementations may depend on the abstractions and Domain models required by their responsibilities.

Rules:

- Handlers must not depend directly on `AppDbContext`.
- Domain models must not depend on EF Core persistence implementations.
- Features must use Repository and Query abstractions rather than database implementations.
- HTTP Endpoints must not execute database operations directly.
- Persistence-specific types must not leak into Application contracts unnecessarily.

Do not introduce circular dependencies or additional project references to bypass these boundaries.

## 3. Repository Pattern

Repositories are responsible for accessing and modifying Domain Entities.

Repository contracts belong to `Core.Application/Ports/Persistence/Repositories`.

Their implementations belong to `Adapters.Outbound.Postgres`.

### 3.1. Repository Conventions

Each Entity has its own Repository contract and implementation.

Rules:

- Follow the existing naming and method conventions.
- Keep Repository interfaces focused on the operations required by the application.
- Use Domain Entities as the primary persistence models.
- Return the appropriate Entity or collection type.
- Accept cancellation tokens for asynchronous database operations.
- Keep database implementation details inside the adapter.

Do not introduce generic CRUD repositories.

Do not create a universal repository with methods such as `GetAll`, `Find`, `Update`, and `Delete` merely to reduce the number of interfaces.

Do not expose `IQueryable` from Repository contracts.

Do not return EF Core-specific types through Application abstractions.

### 3.2. Repository Responsibilities

Repositories are used for Domain Entity access and modifications.

Use them when the application needs to:

- Retrieve an Entity for a state-changing operation.
- Add a new Entity.
- Remove an Entity.
- Perform other established Entity persistence operations.

Do not use Repositories as a replacement for Feature Queries.

Do not place complex read projections or endpoint-specific data retrieval inside Repository implementations when the operation belongs to a Feature Query.

## 4. Feature-Owned Queries

Read operations are implemented through Feature-owned Query contracts.

The Feature defines the contract and Projection. The PostgreSQL adapter implements the contract.

This keeps the read model close to the use case while keeping database implementation details outside the Feature.

### 4.1. Query Contract Ownership

Query interfaces belong inside their respective Feature.

Follow existing naming conventions.

Current naming principles:

- `I` identifies an interface.
- `Get` identifies a retrieval operation.
- No additional prefix generally represents retrieval of all matching records, usually with pagination.
- `My` identifies a user-specific retrieval criterion.
- `ById` identifies retrieval by an identifier.
- `Queries` identifies a query abstraction implemented using LINQ Query Syntax.

Do not create a centralized project-wide collection of Feature Query contracts.

Do not move a Feature Query contract into the PostgreSQL adapter.

### 4.2. Projection Ownership

Each Feature owns its own Projection.

A Projection is both:

- The read model returned by the persistence query.
- The response model used by the application and HTTP Endpoint.

Rules:

- Define Projections inside their corresponding Features.
- Do not reuse another Feature's Projection merely because the selected properties are identical.
- Keep each Feature independent.
- Include only the fields required by the use case.
- Do not expose Domain Entities as read responses.
- Do not introduce additional DTO mapping when the Projection already represents the required response.

Do not introduce Mapster or another mapping library as a persistence requirement.

### 4.3. Query Implementation

Query implementations belong in `Adapters.Outbound.Postgres`.

They implement the corresponding Feature-owned `IQueries` interface and use `AppDbContext`.

Follow these conventions:

- Use LINQ Query Syntax.
- Use `AsNoTracking` for read-only operations where appropriate.
- Select directly into the Feature Projection.
- Apply filtering and sorting before pagination.
- Use the existing pagination implementation.
- Accept and propagate cancellation tokens.

Do not move EF Core query construction into Handlers.

## 5. LINQ Query Syntax

LINQ Query Syntax is mandatory for database query construction in the current project.

Do not use LINQ Method Syntax for query composition.

Forbidden examples include:

```csharp
query.Where(x => x.IsActive);
query.Select(x => new ExampleProjection(x.Id));
query.Join(...);
```

Use Query Syntax instead.

### 5.1. Query Construction

Build the base query using `from` and `join` clauses.

Store the composed query in a local variable and conditionally add filters and ordering.

Example:

```csharp
var query =
    from game in context.Games.AsNoTracking()
    join platform in context.GamePlatforms.AsNoTracking()
        on game.Id equals platform.GameId
    select new GameProjection
    {
        Id = game.Id,
        Name = game.Name,
        PlatformName = platform.Name
    };

if (request.IsActive.HasValue)
{
    query =
        from item in query
        where item.IsActive == request.IsActive.Value
        select item;
}

if (!string.IsNullOrWhiteSpace(request.Search))
{
    query =
        from item in query
        where item.Name.Contains(request.Search)
        select item;
}

if (request.SortByName)
{
    query =
        from item in query
        orderby item.Name
        select item;
}
```

This example illustrates the required query style. Adapt the selected properties and conditions to the actual Entity model and use case.

Do not use Method Syntax as a shortcut when adding optional filters or ordering.

### 5.2. Filtering

Filtering must be performed in the database query.

Rules:

- Apply filters before pagination.
- Add optional filters conditionally.
- Avoid loading all records into memory to filter them afterward.
- Do not implement application-level filtering over an already paginated result.
- Preserve correct behavior when multiple filters are combined.

Consider relevant filtering requirements:

- Exact matches.
- Partial text searches.
- Enum values.
- Boolean flags.
- Date ranges.
- Related Entity identifiers.
- User-specific conditions.

Only implement filters required by the use case.

### 5.3. Sorting

Sorting must be performed by the database before pagination.

Rules:

- Support only the sort fields required by the Feature.
- Define deterministic ordering when necessary.
- Consider adding a stable secondary ordering when multiple records may have the same primary sort value.
- Do not accept arbitrary SQL fragments or untrusted property names.
- Do not sort paginated results in memory.

Use Query Syntax ordering clauses.

### 5.4. Pagination

Follow the existing pagination implementation.

HTTP pagination parameters are normalized by the existing `PaginationOptions`:

- Default page: `1`.
- Default size: `20`.
- Page is normalized to at least `1`.
- Size is clamped to the range `1..100`.

The application-level paginated result is `PagedResult<T>`.

The HTTP response is `PagedResponse<T>`.

Rules:

- Filtering and sorting must happen before pagination.
- Use the established `ToPaginatedResultAsync` implementation where appropriate.
- Do not manually duplicate pagination logic in individual Query implementations.
- Do not introduce a different pagination contract for one Feature without approval.

## 6. EF Core Entity Configurations

Each persisted Entity must have a separate configuration class implementing `IEntityTypeConfiguration<TEntity>`.

Configurations belong in:

`Adapters.Outbound.Postgres/EntityConfigurations`

Follow the existing conventions:

- `internal`.
- `sealed`.
- One configuration class per Entity.
- Explicit table and column mapping where required.
- Explicit relationship configuration.
- Explicit delete behavior.

`AppDbContext` discovers configurations through:

```csharp
modelBuilder.ApplyConfigurationsFromAssembly(
    typeof(AppDbContext).Assembly);
```

Do not move mapping configuration into Domain Entities.

Do not place all Entity configurations into `OnModelCreating`.

### 6.1. Table and Column Mapping

Follow existing table and column naming conventions.

Use explicit `HasColumnName` mappings where required by the current implementation.

When adding or renaming a property:

1. Inspect the corresponding Domain property.
2. Update its Entity configuration.
3. Check for column naming conflicts.
4. Review nullability and requiredness.
5. Review existing migrations and schema compatibility.

Do not assume EF Core conventions produce the intended schema.

### 6.2. Required Properties

Configure required properties explicitly when required by the existing model and schema conventions.

Use `IsRequired` where appropriate.

Ensure that database nullability is consistent with the Domain model.

Do not make a required Domain property nullable in the database merely to simplify EF Core materialization.

### 6.3. Relationships

Domain Entities do not contain EF Core navigation properties.

Configure relationships using foreign key properties.

For example:

```csharp
builder
    .HasOne<RelatedEntity>()
    .WithMany()
    .HasForeignKey(entity => entity.RelatedEntityId)
    .OnDelete(DeleteBehavior.Restrict);
```

Adapt the relationship and delete behavior to the actual business requirements.

Rules:

- Configure foreign keys explicitly.
- Configure requiredness explicitly.
- Configure delete behavior explicitly.
- Do not introduce navigation properties into Domain Entities.
- Do not rely on implicit cascade behavior when the project convention requires explicit configuration.

### 6.4. Value Objects

Value Objects are mapped through `OwnsOne`.

Nested Value Objects use nested `OwnsOne` configuration.

Rules:

- Preserve the ownership structure.
- Configure owned properties explicitly where required.
- Follow established column naming conventions.
- Ensure the mapping matches the immutable Value Object structure.
- Review all affected configurations when changing a nested Value Object.

Do not create separate persistence Entity models for Value Objects.

### 6.5. Enum Properties

Enums are stored as strings.

Use the established string conversion configuration.

Do not change an enum's storage representation without explicit approval and a migration plan.

### 6.6. Delete Behavior

Delete behavior must be explicitly configured.

Choose the appropriate behavior according to the actual relationship and business rules.

Do not select cascade deletion merely because it is convenient.

Consider whether deleting the principal should:

- Be restricted while dependent records exist.
- Remove dependent records.
- Set the foreign key to null, when the relationship allows it.

Do not change existing delete behavior without understanding its impact on existing data.

## 7. Unit of Work

The application uses `IUnitOfWork` to control persistence saving and transaction execution.

The abstraction belongs to `Core.Application`.

Its implementation belongs to `Adapters.Outbound.Postgres`.

The Unit of Work uses the scoped `AppDbContext` instance shared with the Repository implementations.

### 7.1. Saving Changes

For a single database save operation, the Handler uses:

```csharp
await unitOfWork.SaveChangesAsync(cancellationToken);
```

Do not call `SaveChangesAsync` directly on `AppDbContext` from a Handler.

Do not add redundant save operations when the Unit of Work already handles persistence.

### 7.2. Transactions

For multiple database operations that must be atomic, the Handler uses:

```csharp
await unitOfWork.ExecuteInTransactionAsync(
    async ct =>
    {
        // Database operations
    },
    cancellationToken);
```

The transaction delegate:

- Executes the required database operations.
- Uses the same scoped `AppDbContext`.
- Does not call `SaveChangesAsync` explicitly.
- Completes before the Unit of Work performs its automatic save and commit.

`ExecuteInTransactionAsync` automatically saves changes after successful execution.

On exceptions, the transaction is rolled back.

The implementation may use an EF Core execution strategy to retry transient failures.

### 7.3. Transaction Ownership

The Handler owns transaction orchestration.

Rules:

- Do not move transaction ownership into Repositories.
- Do not start transactions independently inside individual Repository methods.
- Do not invoke another Handler to perform part of a transaction.
- Coordinate all operations belonging to the use case inside the owning Handler.
- Do not introduce nested transaction abstractions.

### 7.4. Retry Safety

The transaction delegate may execute more than once because of execution strategy retries.

Therefore:

- Do not perform non-idempotent external operations inside the delegate.
- Do not send emails or external messages from the transaction callback.
- Do not perform irreversible external side effects inside retryable database operations.
- Ensure repeated execution does not create unintended duplicate effects.

Do not assume Domain Event dispatch or Outbox processing is active. These capabilities are not currently implemented as part of the persistence flow.

## 8. Dependency Injection

Persistence dependencies are registered through the existing PostgreSQL adapter registration mechanism.

Current reflection-based conventions discover:

- Repository implementations whose class names end in `Repository` and interfaces end in `Repository`.
- Query implementations whose class names end in `Queries` and interfaces end in `Queries`.

These dependencies are registered with Scoped lifetime.

Rules:

- Follow existing naming conventions so reflection-based registration discovers implementations.
- Do not add duplicate manual registrations unnecessarily.
- Do not change service lifetimes without understanding the `AppDbContext` lifetime.
- Do not register PostgreSQL implementations in `Core.Application` or `Core.Features`.
- Do not introduce a service locator.

When adding a new Repository or Query implementation, verify that it is discovered by the existing registration mechanism.

## 9. Database Migrations

Database migrations are managed through the separate `Migrations` project.

The API does not automatically apply migrations at startup.

Migration creation and application are manual operations.

### 9.1. Migration Project

Follow the existing `Migrations` project configuration.

The project references `Adapters.Outbound.Postgres`.

Its design-time `AppDbContextFactory` loads:

- `appsettings.Development.json` as a required configuration file.
- Environment variables.

It configures PostgreSQL through `UseNpgsql` and uses the configured migrations assembly.

Do not move migration ownership into `Bootstrap.Api`.

### 9.2. When a Migration Is Required

A migration is generally required when a change affects the database schema, including:

- Adding or removing persisted properties.
- Changing column types or nullability.
- Adding or changing relationships.
- Adding indexes or constraints.
- Changing table or column mappings.
- Changing Value Object ownership mappings.
- Changing enum storage representation.

A change limited to query composition or application logic does not necessarily require a migration.

### 9.3. Migration Workflow

When a schema change is required:

1. Update the relevant Entity configuration.
2. Create the migration using the established CLI workflow.
3. Review the generated migration.
4. Verify that the migration matches the intended schema change.
5. Apply it only when explicitly authorized.

Do not automatically apply migrations.

Do not modify existing migrations merely to make a new migration appear simpler.

Do not delete migration history without explicit approval.

Do not execute migration commands or change a database without user approval.

### 9.4. Configuration Files

The Migrations project's `appsettings.Development.json` is separate from the API runtime configuration.

Do not assume that changing migration design-time configuration changes production API configuration.

Follow the existing configuration ownership and environment variable conventions.

## 10. Database Seeding

The application currently performs startup seeding through:

- `RoleSeeder`.
- `AdminSeeder`.

The seeding process runs through `SeedDbAsync`.

Rules:

- Preserve the existing seeding order.
- Role seeding occurs when no roles exist.
- Admin seeding creates the configured administrator when one does not already exist.
- Admin configuration comes from `AdminOptions`.
- Seeding assumes that database migrations have already been applied.

Do not use startup seeding as a replacement for migrations.

Do not make seeders responsible for creating or modifying database schema.

Do not add new seed data or change existing seed behavior without understanding the environment and business implications.

## 11. Persistence Performance and Correctness

Persistence implementations must remain correct and reasonably efficient.

Consider:

- Avoiding unnecessary tracking for read-only queries.
- Selecting only required Projection fields.
- Filtering and sorting in the database.
- Applying pagination before materializing results.
- Avoiding loading complete tables into memory.
- Avoiding unnecessary database round trips.
- Avoiding accidental N+1 query behavior.
- Preserving deterministic pagination.
- Using database constraints to protect critical uniqueness and relationship rules.

Do not introduce speculative performance abstractions.

Do not optimize by bypassing the established persistence architecture.

When a query is potentially expensive, inspect its generated behavior and database access pattern before introducing a more complex solution.

## 12. Persistence Review

Before considering persistence changes complete, review the applicable items:

- [ ] Repository contracts are owned by `Core.Application`.
- [ ] Repository implementations are located in the PostgreSQL adapter.
- [ ] Feature Query contracts remain inside their Features.
- [ ] Query implementations are located in the PostgreSQL adapter.
- [ ] Projections remain owned by their Features.
- [ ] Domain Entities are used directly as persistence models.
- [ ] No generic CRUD repository was introduced.
- [ ] No `IQueryable` leaks through Application abstractions.
- [ ] LINQ Query Syntax is used for database query composition.
- [ ] Filtering and sorting happen before pagination.
- [ ] Read-only queries use `AsNoTracking` where appropriate.
- [ ] Entity configurations are separate and follow existing conventions.
- [ ] Relationships and delete behavior are configured explicitly.
- [ ] Value Objects use the established `OwnsOne` mapping.
- [ ] Enum properties use string storage.
- [ ] Unit of Work owns saving and transaction execution.
- [ ] Transaction delegates do not contain unsafe external side effects.
- [ ] New persistence dependencies are discovered by existing DI registration.
- [ ] Migrations are created only when schema changes require them.
- [ ] No migration was applied without approval.
- [ ] No unapproved infrastructure or architectural changes were introduced.

Apply only the items relevant to the current task.

## 13. Scope Control

Persistence changes can affect existing records and database compatibility.

Rules:

- Implement only the requested persistence behavior.
- Do not silently change existing database schema conventions.
- Do not modify unrelated Entity configurations.
- Do not introduce Dapper or another ORM.
- Do not introduce a new Repository abstraction.
- Do not change migration history without approval.
- Do not apply migrations or modify external databases without approval.
- Do not introduce database-side behavior that conflicts with Domain invariants.

A future migration from EF Core to Dapper has been considered, but it is not part of the current implementation.

Do not implement or prepare that migration unless explicitly requested.

If a requested change requires an architectural decision, explain the alternatives and wait for approval.

## 14. Verification

After implementing persistence changes:

1. Review the complete diff.
2. Verify project dependency boundaries.
3. Verify Repository and Query registration.
4. Review affected Entity configurations.
5. Verify query composition and pagination behavior.
6. Review transaction ownership and retry safety.
7. Verify that schema changes have corresponding migrations when required.
8. Run `dotnet build`.
9. Resolve build errors before considering the task complete.
10. Review compiler warnings introduced by the changes.

Do not run Docker, Docker Compose, database migrations, or external database operations without explicit user approval.

Tests are currently absent from the project. Do not introduce testing infrastructure or tests unless explicitly requested or approved.

## 15. Completion Report

After implementation, provide a concise report containing:

1. Persistence functionality created or modified.
2. Repository and Query contracts affected.
3. Entity configurations changed.
4. Query behavior, including filtering, sorting, and pagination where applicable.
5. Transaction and Unit of Work behavior.
6. Migration requirements and status.
7. Build result.
8. Remaining risks or decisions requiring user input.

Do not claim that a migration was applied or a database was updated if it was not.