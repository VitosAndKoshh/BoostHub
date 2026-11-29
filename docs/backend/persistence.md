# Persistence

## 1. General Overview

BoostHub uses PostgreSQL as its database and Entity Framework Core as its current ORM.

Persistence responsibilities are distributed across the following components:

- `Core.Application` — defines persistence abstractions and contracts.
- `Core.Domain` — contains domain entities and value objects.
- `Core.Features` — owns feature-specific query contracts and projections.
- `Adapters.Outbound.Postgres` — implements persistence abstractions and contains EF Core configurations.
- `Migrations` — contains database migrations.

The persistence layer follows two approaches depending on the operation:

- **Repositories** — used for retrieving and modifying domain entities.
- **Queries** — used for read operations that return feature-specific projections.

## 2. Entity Framework Core

### 2.1. Domain Entities

EF Core works directly with Domain Entities.

Separate persistence models are not used. Domain Entities are mapped directly to database tables through EF Core configurations.

Entity configuration classes are located in `Adapters.Outbound.Postgres`, inside the `EntityConfigurations` directory.

Each Entity must have its own configuration class implementing:

```csharp
IEntityTypeConfiguration<TEntity>
```

Configurations are applied automatically through:

```csharp
modelBuilder.ApplyConfigurationsFromAssembly(
    typeof(AppDbContext).Assembly);
```

### 2.2. Entity Configuration Rules

Entity configurations must explicitly define the database mapping.

The established conventions include:

- Explicit column names using `HasColumnName`.
- Explicit required navigation configuration using `Navigation(...).IsRequired()` where applicable.
- Foreign keys without navigation properties using `HasOne<OtherEntity>().WithMany().HasForeignKey(...)`.
- Enum properties stored as strings.
- Explicit delete behavior for relationships, such as `Restrict`.

Relationships are configured without introducing navigation properties into Domain Entities.

### 2.3. Value Object Mapping

Value Objects are mapped using EF Core `OwnsOne`.

Nested Value Objects are mapped through nested `OwnsOne` configurations.

Value Objects remain fully immutable in the Domain layer. EF Core mapping must not introduce mutable public state or bypass their domain construction rules.

## 3. Repositories

### 3.1. Responsibilities

Repositories are used for operations involving persisted Domain Entities, particularly when an Entity needs to be retrieved or modified.

Repository interfaces are defined in:

`Core.Application/Ports/Persistence/Repositories`

Implementations are located in:

`Adapters.Outbound.Postgres`

### 3.2. Repository Structure

Each Entity has its own Repository interface and implementation.

Generic CRUD repositories are not used.

Repository contracts should expose operations required by the corresponding use cases rather than providing unrestricted generic data access.

Handlers interact with Repository abstractions and do not directly depend on EF Core implementations.

## 4. Queries

### 4.1. Ownership and Implementation

Query contracts and their corresponding Projections belong to individual Features.

The query interfaces are implemented in `Adapters.Outbound.Postgres`.

This means:

- The Feature defines what data is required and the shape of the returned data.
- The persistence adapter defines how that data is retrieved.

Each Feature maintains its own Projection, even when another Feature requires a similar data shape.

A Projection serves as both the read model and the response model. An additional DTO mapping layer is not required.

### 4.2. LINQ Query Syntax

Query implementations must use LINQ Query Syntax.

LINQ Method Syntax must not be used for query construction.

The established query structure is:

1. Define the initial `from` and required `join` clauses.
2. Store the query in a `var query` variable.
3. Apply optional filters through `if` statements.
4. Apply optional sorting through `if` statements.
5. Project the result using `select`.

Example:

```csharp
var query =
    from entity in dbContext.Entities
    join related in dbContext.RelatedEntities
        on entity.RelatedId equals related.Id
    select new EntityProjection
    {
        Id = entity.Id
    };

if (request.Filter is not null)
{
    query = query.Where(...); // Not allowed
}
```

The example above is illustrative only: query construction must use query expressions, including optional filtering and sorting.

### 4.3. Filtering, Sorting, and Pagination

Filtering and sorting parameters are passed through the corresponding Query directly to the `IQueries` implementation.

All filtering and sorting must be applied at the database query level before pagination.

Queries commonly use `AsNoTracking` for read operations and `ToPaginatedResultAsync` when pagination is required.

### 4.4. Pagination

Pagination is handled through the application's pagination abstractions.

The internal query result is represented by `PagedResult<T>`.

It contains:

- `Items`
- `TotalCount`
- `Page`
- `Size`

The HTTP layer maps it to `PagedResponse<T>`, which additionally contains:

- `TotalPages`
- `HasNext`
- `HasPrevious`

The HTTP pagination defaults are:

- `Page = 1`
- `Size = 20`

Page values are normalized to at least `1`, while Size is clamped to the range `1–100`.

These values are normalized rather than rejected through validation.

## 5. Unit of Work and Transactions

### 5.1. Unit of Work

The application uses `IUnitOfWork` to control persistence operations.

Handlers are responsible for explicitly deciding when changes should be saved or when a transaction is required.

The Unit of Work uses the same scoped `AppDbContext` instance as the corresponding Repository implementations.

### 5.2. Single Save Operation

For a use case requiring a single database save operation, use:

```csharp
await unitOfWork.SaveChangesAsync(cancellationToken);
```

### 5.3. Transactional Operations

For a use case requiring multiple database operations to be executed atomically, use:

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

The transaction is committed when the operation succeeds and rolled back when an exception occurs.

### 5.4. Execution Strategy

The transaction implementation may use EF Core execution strategies to retry transient database failures.

As a result, the transaction delegate may execute more than once.

Operations inside the delegate must account for this behavior and must not assume that the delegate is executed exactly once.

## 6. Database Migrations

### 6.1. Separate Migrations Project

Database migrations are maintained in the separate `Migrations` project.

This project references `Adapters.Outbound.Postgres`, where `AppDbContext` and its EF Core configurations are defined.

### 6.2. Design-Time DbContext Factory

The migrations project contains an `AppDbContextFactory` used to create the DbContext during design-time operations.

The factory loads:

- `appsettings.Development.json` as a required configuration file.
- Environment variables.

It configures PostgreSQL through `UseNpgsql` and specifies the migrations assembly.

The migrations project's `appsettings.Development.json` is separate from the production runtime configuration.

### 6.3. Migration Execution

Migrations are created and applied manually through the .NET CLI.

The API does not automatically create or apply database migrations during startup.

The database schema must be prepared before the application starts.

## 7. Database Seeding

Database seeding is executed automatically during application startup through `SeedDbAsync`.

The current seeding process consists of two seeders:

1. `RoleSeeder`
2. `AdminSeeder`

### 7.1. RoleSeeder

`RoleSeeder` creates the default roles if no roles exist in the database.

If roles are already present, it does not seed them again.

### 7.2. AdminSeeder

`AdminSeeder` creates the initial administrator account if it does not already exist.

The administrator data is provided through `AdminOptions`.

### 7.3. Migration Dependency

Seeding assumes that database migrations have already been applied.

Seeders are responsible for inserting initial data, not for creating or updating the database schema.

## 8. Dependency Injection

Persistence implementations are registered through the PostgreSQL adapter's dependency injection extension.

Repository and Queries implementations use Scoped lifetime.

The current registration mechanism uses reflection:

- Repository implementations are discovered through the `Repository` suffix.
- Query implementations are discovered through the `Queries` suffix.
- Corresponding interfaces are matched by their naming conventions.

This allows persistence implementations to be registered without manually adding each implementation to the DI configuration.

## 9. Current Persistence Boundaries

The current persistence architecture follows these rules:

- Domain Entities are mapped directly through EF Core.
- No separate persistence entity models are used.
- Repositories handle domain entity access and modifications.
- Queries handle read operations and return Feature Projections.
- Query contracts and Projections are owned by Features.
- EF Core implementations are contained in the PostgreSQL adapter.
- Unit of Work controls saving and transaction boundaries.
- Database migrations are maintained separately and applied manually.
- Database seeding runs during application startup and assumes the schema already exists.

EF Core is the current implementation. Replacing query implementations with Dapper is a possible future change, not part of the current architecture.