# Domain Modeling

## 1. General Principles

The Domain layer contains the core business model of BoostHub.

It is responsible for:
- Business entities and their state.
- Aggregate Roots and aggregate boundaries.
- Value Objects.
- Domain invariants and business rules.
- Domain-specific errors and exceptions.

Domain logic must remain independent of application, infrastructure, and HTTP concerns.

Do not place use-case orchestration, persistence logic, HTTP-specific behavior, or infrastructure dependencies in the Domain layer.

## 2. Domain Structure

The Domain project is organized around aggregates.

Each domain folder represents one aggregate.

The class whose name corresponds to the folder name, with the `Entity` suffix, is the Aggregate Root of that aggregate.

Example:

```text
Core.Domain/
├── Abstractions/
│   ├── AggregateRootBase.cs
│   ├── DomainException.cs
│   ├── EntityBase.cs
│   ├── EntityStatus.cs
│   └── ValueObjectBase.cs
├── Account/
│   ├── AccountEntity.cs
│   ├── AccountIdentityEntity.cs
│   └── GamePlatformAccountEntity.cs
├── Order/
│   ├── OrderEntity.cs
│   ├── OrderConfirmationEntity.cs
│   └── OrderDisputeEntity.cs
└── ValueObjects/
    ├── Nickname.cs
    └── Price.cs
```

In this structure:
- `Account/AccountEntity.cs` is the Aggregate Root of the Account aggregate.
- `AccountIdentityEntity` and `GamePlatformAccountEntity` are dependent Entities belonging to the Account aggregate.
- `Order/OrderEntity.cs` is the Aggregate Root of the Order aggregate.
- `OrderConfirmationEntity` and `OrderDisputeEntity` are dependent Entities belonging to the Order aggregate.

When adding a new aggregate:
1. Create a folder named after the aggregate.
2. Create its Aggregate Root using the `<AggregateName>Entity` naming convention.
3. Place its dependent Entities in the same folder.
4. Keep aggregate-related domain errors and codes in the same folder.

Do not create additional aggregate folders for dependent Entities.

## 3. Entities and Aggregate Roots

### 3.1. Base Classes

All entities must inherit from the appropriate base class:

- Aggregate Roots inherit from `AggregateRootBase<Guid>`.
- Dependent Entities inherit from `EntityBase<Guid>`.

Use these base classes consistently. Do not inherit an Aggregate Root directly from `EntityBase<Guid>`.

### 3.2. Constructors and Creation

Entities should expose controlled creation through static factory methods named `Create`.

Constructors should follow these rules:
- A private parameterless constructor must be provided for Entity Framework Core.
- Constructors used for normal creation should not be publicly accessible.
- Required data must be supplied during creation.
- Factory methods are responsible for validating input and establishing a valid initial state.

Do not expose unrestricted public constructors that allow entities to be created in an invalid state.

### 3.3. Properties and State Changes

Entity properties must not expose unrestricted public setters.

Use:
- `get` for immutable properties.
- `init` for properties that are assigned only during initialization.
- `private set` for properties whose values can change through entity behavior.

State changes should be implemented through explicit methods rather than direct property assignment from outside the entity.

Prefer methods that describe the business operation being performed.

Avoid exposing internal state mutation mechanisms to other layers.

### 3.4. Collections

When an entity owns a collection of dependent entities:
- Keep the mutable collection private.
- Expose it as `IReadOnlyCollection<T>` or another suitable read-only abstraction.
- Provide methods for adding, updating, or removing collection items where appropriate.

Do not expose mutable collections that allow external code to bypass entity behavior.

## 4. Aggregate Boundaries

Each aggregate has exactly one Aggregate Root, identified by the domain folder structure.

Aggregate Roots inherit from `AggregateRootBase<Guid>`. Their dependent Entities inherit from `EntityBase<Guid>`.

Aggregate boundaries define ownership and consistency responsibilities.

### Current Implementation

The current implementation does not yet enforce that every modification of a dependent Entity must be performed through its Aggregate Root.

Feature Handlers may currently modify dependent Entities directly.

Do not assume this future restriction is already enforced in the existing code.

### Future Architectural Direction

The intended direction is to make Aggregate Roots the entry point for modifications to their dependent Entities.

In the future:
- External layers should request state changes through the Aggregate Root.
- Aggregate Roots should control modifications to their dependent Entities.
- Dependent Entities should not be independently modified from Feature Handlers.
- Business invariants involving the aggregate should be enforced within the Aggregate Root.

When implementing new functionality, do not introduce unnecessary coupling between aggregates. Cross-aggregate operations should be coordinated by the Feature Handler rather than allowing one aggregate to directly modify another aggregate's state.

Do not perform a broad aggregate-boundary refactoring as part of an unrelated feature task.

## 5. Navigation Properties and Persistence

Domain entities do not use Entity Framework navigation properties.

Relationships between entities are represented through identifiers and configured in the persistence layer.

Entity Framework Core configuration belongs in the outbound persistence adapter, not in the Domain layer.

Do not introduce:
- EF Core attributes into domain entities.
- Persistence-specific base classes or interfaces into the Domain layer.
- Navigation properties solely to simplify database queries.

When a use case requires data from multiple entities or aggregates, the persistence layer should retrieve the required data through the appropriate query or repository.

## 6. Value Objects

Value Objects represent concepts defined by their values rather than by identity.

Value Objects:
- Inherit from `ValueObjectBase`.
- Use value-based equality.
- Must be immutable after creation.
- Have private constructors.
- Expose static factory methods named `Create`.
- Validate their input during creation.

Use get-only properties. Do not introduce public setters, private setters, or `init` setters for Value Object state.

A private parameterless constructor may be provided when required by Entity Framework Core materialization.

Shared Value Objects are located in the `ValueObjects/` directory.

Do not assume that every Value Object must be placed in the same directory. Follow the existing project organization and avoid introducing arbitrary placement rules.

## 7. Domain Invariants and Exceptions

Domain invariants must be enforced within the Domain layer.

Entities and Value Objects are responsible for protecting their own valid state.

When a domain operation violates an invariant:
1. Identify the corresponding predefined Domain Error.
2. Throw `DomainException` with that error.

Do not introduce raw exceptions for expected domain rule violations.

Do not move domain invariants into Feature Handlers or HTTP endpoints merely to simplify error handling.

Feature-level validation and use-case checks are separate responsibilities. A Feature Handler should perform use-case orchestration and checks that depend on application context, repositories, or the current user.

Do not duplicate domain invariants in Feature Handlers unless an early validation check is necessary and the Domain layer remains responsible for enforcing the invariant.

## 8. Domain Errors

Domain errors are defined per aggregate.

Each aggregate may contain:
- `<AggregateName>Codes.cs`
- `<AggregateName>Errors.cs`

Errors belonging to dependent Entities should be grouped in the owning aggregate's error definitions rather than creating separate error classes for every dependent Entity.

Follow the existing error naming, code, message, and `ErrorType` conventions.

Do not:
- Define duplicate error codes.
- Create errors for behavior that does not exist.
- Introduce a new error-handling mechanism.
- Place HTTP status codes or HTTP-specific behavior in Domain Errors.

When a Feature Handler needs to return a domain-related failure, reuse the corresponding predefined Domain Error.

## 9. Adding or Modifying Domain Functionality

When implementing domain functionality:

1. Identify the aggregate responsible for the behavior.
2. Identify whether the change belongs to its Aggregate Root, a dependent Entity, or a Value Object.
3. Place new domain types in the appropriate existing directory.
4. Implement business rules and invariant checks in the Domain layer.
5. Use the appropriate factory methods and behavior methods.
6. Reuse existing Domain Errors where applicable.
7. Update aggregate error definitions only when a genuinely new error is required.
8. Ensure that the implementation does not introduce dependencies on Application, Infrastructure, or HTTP layers.

Before creating new abstractions, base classes, or architectural patterns, inspect the existing implementation and follow established conventions.

Do not perform unrelated refactoring while implementing a domain feature.

## 10. Agent Guidelines

When working with the Domain layer:

- Treat every domain folder as an aggregate.
- Treat `<FolderName>Entity` as that aggregate's Aggregate Root.
- Use `AggregateRootBase<Guid>` for Aggregate Roots.
- Use `EntityBase<Guid>` for dependent Entities.
- Keep dependent Entities in their owning aggregate's folder.
- Preserve controlled entity creation and state mutation.
- Keep Value Objects immutable.
- Keep domain invariants inside the Domain layer.
- Reuse predefined Domain Errors.
- Do not assume future aggregate-boundary restrictions are already enforced.
- Do not invent directory-placement rules for Value Objects.
- Do not introduce persistence or HTTP dependencies into the Domain layer.
- Do not refactor unrelated domain code without explicit task requirements.

When existing code does not follow a documented convention, do not silently perform a broad refactoring. Report the discrepancy and ask for approval when resolving it is outside the scope of the assigned task.