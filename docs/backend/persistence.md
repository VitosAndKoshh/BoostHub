# Persistence

## 1. Purpose

This document defines the persistence conventions used in the BoostHub Backend.

It describes:

- EF Core configuration;
- PostgreSQL integration;
- DbContext responsibilities;
- Entity mapping;
- Repository responsibilities;
- Query and Projection abstractions;
- Unit of Work;
- Wolverine persistence integration;
- Transaction boundaries;
- Database migrations.

The persistence layer is responsible for storing and retrieving application data while keeping database-specific implementation details outside the Domain Model.

## 2. Persistence Architecture

BoostHub uses Entity Framework Core with PostgreSQL.

The persistence implementation belongs to `Adapters.Outbound.Postgres`.

The architecture uses Domain Entities directly as EF Core entities. There is no separate persistence Entity model.

```text
Core.Domain
     |
     | Domain Entities
     v
Adapters.Outbound.Postgres
     |
     +------> AppDbContext
     |
     +------> Entity Configurations
     |
     +------> Repositories
     |
     +------> Query Implementations
     |
     v
PostgreSQL
```

The persistence adapter implements the abstractions defined by the application layer and the query contracts owned by Features.

## 3. AppDbContext

`AppDbContext` is the central EF Core database context.

It is responsible for:

- Managing database access;
- Tracking Entity changes;
- Applying Entity configurations;
- Exposing configured Entity sets;
- Providing the EF Core persistence boundary.

The DbContext must not contain application use-case logic or Domain business rules.

### 3.1. Entity Configurations

Entity mappings must be implemented through separate EF Core configuration classes.

Use `IEntityTypeConfiguration<TEntity>` for Entity-specific mapping.

Configurations are discovered through the existing assembly scanning mechanism:

```csharp
modelBuilder.ApplyConfigurationsFromAssembly(
    typeof(AppDbContext).Assembly);
```

Avoid putting extensive mapping logic directly inside `OnModelCreating`.

Each configuration should describe the persistence mapping of its corresponding Entity.

### 3.2. Domain Entity Mapping

Domain Entities are mapped directly.

Do not create separate database models or persistence DTOs for Entities unless a concrete requirement justifies such a change and the architectural approach is approved.

Mapping must respect the Domain encapsulation rules.

For example:

- Private constructors must remain compatible with EF Core materialization;
- Private setters must be mapped correctly;
- Encapsulated collections must use the established backing-field configuration;
- Value Objects must be mapped according to their structure;
- Domain invariants must not be bypassed through application code.

Persistence configuration must not introduce business behavior into Domain Entities.

## 4. Repository Pattern

Repositories provide persistence operations for Aggregate Roots.

Repository abstractions belong to the application layer.

Their implementations belong to `Adapters.Outbound.Postgres`.

The repository is responsible for operations such as:

- Retrieving an Aggregate Root;
- Adding an Aggregate Root;
- Removing an Aggregate Root where required;
- Providing persistence-specific access needed by the application.

### 4.1. Repository Boundaries

Repositories must follow Aggregate boundaries.

Each repository should manage its corresponding Aggregate Root.

Do not create independent repositories for dependent Entities.

Dependent Entities are retrieved and modified through their owning Aggregate Root.

For example, if `BoosterApplicationEntity` belongs to the `Booster` Aggregate, its state must be modified through `BoosterEntity`, not through a separate `BoosterApplicationRepository`.

### 4.2. Repository Responsibilities

Repositories must not:

- Implement application workflows;
- Contain HTTP-specific logic;
- Return HTTP response types;
- Duplicate Domain business rules;
- Bypass Aggregate Root boundaries;
- Perform unrelated operations across multiple Aggregates.

Repository methods should express persistence operations rather than application use cases.

### 4.3. Repository Implementations

Repository implementations use EF Core and the configured `AppDbContext`.

They must follow existing naming, asynchronous execution, cancellation, and registration conventions.

Do not introduce additional repository abstractions when an existing interface already represents the required operation.

## 5. Queries and Projections

Read operations use Query abstractions owned by their corresponding Features.

The persistence adapter implements these abstractions.

This allows Features to define the data they need without depending directly on EF Core query implementation details.

The dependency relationship is:

```text
Core.Features
     |
     | Query / Projection contracts
     v
Adapters.Outbound.Postgres
     |
     | Query implementations
     v
AppDbContext
     |
     v
PostgreSQL
```

The Postgres adapter references `Core.Features` to implement Feature-owned query contracts.

This is an intentional dependency in the current architecture.

### 5.1. Query Responsibilities

Queries are responsible for retrieving data.

They may:

- Filter records;
- Apply sorting;
- Project data into read models;
- Apply pagination;
- Load the data required by a use case.

Queries must remain read-only.

They must not modify persistent state.

### 5.2. Projections

Projections represent data shaped for a particular read operation.

They should contain only the information required by the corresponding use case.

Avoid returning complete Domain Entity graphs when the caller only needs a small read model.

Use EF Core projections where appropriate to retrieve only the required data.

For example:

```csharp
var projection = await dbContext.Orders
    .Where(x => x.Id == orderId)
    .Select(x => new OrderProjection(
        x.Id,
        x.Status,
        x.CreatedAt))
    .FirstOrDefaultAsync(cancellationToken);
```

The example is illustrative. Use the existing projection types and query conventions of the relevant Feature.

### 5.3. Pagination

Paginated reads must follow the existing paging abstractions.

Use the established paging request and response types rather than implementing unrelated pagination formats for individual Features.

Pagination logic belongs in the query implementation where it concerns database retrieval.

The application layer remains responsible for interpreting the query result.

## 6. Unit of Work

The application layer exposes the `IUnitOfWork` abstraction.

The current abstraction exposes:

```csharp
Task<int> SaveChangesAsync(
    CancellationToken cancellationToken);
```

The concrete implementation uses EF Core to persist tracked changes.

However, ordinary Command Handlers must not manually call `IUnitOfWork.SaveChangesAsync`.

Persistence for successful Commands is handled through the configured Wolverine `SaveChangesPolicy`.

The Unit of Work abstraction must not be expanded with methods that do not exist in the current implementation.

In particular, do not assume that `IUnitOfWork` provides an `ExecuteInTransactionAsync` method.

## 7. Wolverine Persistence Integration

Wolverine is integrated with the EF Core persistence lifecycle.

The application uses a configured `SaveChangesPolicy`.

For successful Command processing, the policy adds a `SaveChangesAction` to the Wolverine pipeline.

The general flow is:

```text
Command
   |
   v
Wolverine
   |
   v
Handler
   |
   v
Domain / Repository Operations
   |
   v
Handler Result
   |
   v
Wolverine Persistence Policy
   |
   v
SaveChangesAction
   |
   v
AppDbContext.SaveChangesAsync()
   |
   v
PostgreSQL
```

This means Handlers should focus on executing the use case and returning the appropriate result.

They should not manually manage the ordinary save lifecycle.

### 7.1. Successful Commands

When a Command completes successfully, the configured persistence policy adds the save action to the processing pipeline.

Pending EF Core changes are then persisted through the configured mechanism.

Do not add manual `SaveChangesAsync` calls to ordinary Command Handlers.

### 7.2. Failed Commands

A failed application result must not be treated as a successful Command execution.

The configured persistence policy is responsible for determining whether the save action is applied according to its success conditions.

Do not manually persist changes after returning a failed application result.

A Handler should avoid leaving partially applied in-memory state when an operation fails.

### 7.3. Queries

Queries are read-only.

They must not rely on the Command persistence lifecycle and must not modify tracked Entity state.

Use no-tracking queries where appropriate for read-only operations.

## 8. Transactions

Transactions are required when a use case needs multiple persistence operations to be committed atomically.

Transaction boundaries must reflect the actual consistency requirements of the use case.

Do not assume that every Command needs an explicitly created transaction.

Do not assume that multiple repository operations are automatically atomic merely because they execute within one Handler.

### 8.1. Transaction Responsibilities

Before implementing transaction-specific behavior:

1. Inspect the current Wolverine configuration.
2. Inspect the existing EF Core persistence integration.
3. Identify which operations must be atomic.
4. Determine the actual transaction boundary.
5. Use the transaction mechanism supported by the current infrastructure.

Do not introduce a new transaction abstraction without an architectural reason and approval.

Do not manually create nested or competing transactions around an existing configured transaction.

### 8.2. Multi-Aggregate Operations

Some application use cases modify more than one Aggregate.

The application Handler coordinates those operations.

The persistence mechanism must preserve the atomicity requirements of the use case where applicable.

The fact that multiple Aggregates are modified does not automatically define the correct transaction strategy.

The strategy must be based on the actual persistence configuration and business requirements.

## 9. Database Migrations

Database migrations are maintained in the separate `Migrations` project.

The migration project is responsible for storing EF Core migration history and providing the configuration required to generate and apply migrations.

The API application must not automatically apply migrations during startup.

Database schema changes are managed through the established migration workflow.

### 9.1. Migration Creation

When changing the persistence model:

1. Update the relevant Domain Entity or Value Object when required.
2. Update the corresponding EF Core configuration.
3. Generate the migration using the established Migrations project configuration.
4. Inspect the generated migration.
5. Verify that the migration reflects the intended schema change.
6. Apply the migration through the established migration workflow.

Do not manually edit migration files to hide an incorrect model configuration.

Manual migration changes are acceptable only when necessary and must accurately represent the intended database operation.

### 9.2. Migration Execution

Migrations are applied through the standalone migrator infrastructure.

The API container and the migrator have separate responsibilities.

Do not introduce automatic migration execution into API startup without explicit architectural approval.

### 9.3. Design-Time DbContext

The Migrations project uses the established design-time `AppDbContextFactory`.

The factory must follow the existing configuration and connection-string conventions.

Do not introduce a second independent design-time configuration mechanism.

## 10. Persistence and Domain Boundaries

The persistence layer must respect the Domain Model.

The following rules apply:

- Domain Entities remain the source of business state and behavior.
- EF Core configurations belong to the Postgres adapter.
- Repositories operate on Aggregate Roots.
- Dependent Entities are modified through their Aggregate Root.
- Query implementations belong to the persistence adapter.
- Query and Projection contracts remain owned by their corresponding Features.
- Persistence code must not duplicate Domain invariants.
- Database-specific concerns must not leak into Domain classes.
- Application Handlers must not directly depend on `AppDbContext` for ordinary use cases.

Direct DbContext access should be limited to the established persistence implementation and other explicitly approved infrastructure scenarios.

## 11. Persistence Rules Summary

The following rules are mandatory:

1. PostgreSQL is accessed through EF Core.
2. Domain Entities are mapped directly; there is no separate persistence Entity model.
3. `AppDbContext` belongs to the Postgres adapter.
4. Entity configurations use `IEntityTypeConfiguration<TEntity>`.
5. Entity configurations are discovered through the established assembly scanning mechanism.
6. Repositories manage Aggregate Roots.
7. Dependent Entities must not have independent repositories.
8. Query and Projection contracts belong to Features.
9. Query implementations belong to the Postgres adapter.
10. Queries must remain read-only.
11. Read operations should use appropriate projections.
12. Pagination must follow established paging abstractions.
13. Ordinary successful Command persistence is handled by Wolverine `SaveChangesPolicy`.
14. Ordinary Command Handlers must not manually call `SaveChangesAsync`.
15. Transaction handling must follow actual infrastructure configuration and use-case requirements.
16. Migrations belong to the separate `Migrations` project.
17. API startup must not automatically apply migrations.
18. Persistence configuration must not introduce business rules into Domain Entities.
19. Application Handlers must not directly access `AppDbContext` for ordinary use cases.

## 12. Related Documentation

| Document | Responsibility |
|---|---|
| `docs/architecture.md` | Overall Backend architecture and project boundaries |
| `docs/backend/application-flow.md` | Endpoint, Wolverine, Handler, and application execution flow |
| `docs/backend/domain-modeling.md` | Aggregate Roots, Entities, Value Objects, and Domain rules |
| `docs/backend/error-handling.md` | Result abstractions, Domain Exceptions, and HTTP error mapping |
| `docs/backend/validation.md` | FluentValidation and Domain validation boundaries |
| `docs/backend/testing.md` | Backend testing infrastructure and conventions |

Related Skills:

- `ef-core-persistence`;
- `domain-modeling`;
- `feature-implementation`;
- `test-writing`.