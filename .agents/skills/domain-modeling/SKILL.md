---
name: domain-modeling
description: Model and modify Domain Entities, Value Objects, Domain Errors, and business behavior in BoostHub Core.Domain, following established encapsulation, immutability, factory, invariant enforcement, and EF Core compatibility conventions. Use when creating or modifying Domain models or implementing business rules.
---

# Domain Modeling

## Purpose

This Skill defines how to create and modify Domain models in BoostHub.

The objective is to keep business rules, state transitions, and invariants inside the Domain layer while preserving encapsulation and compatibility with the existing persistence architecture.

Domain models must represent valid business concepts and prevent invalid states from being introduced through application code.

Do not treat Domain Entities as simple data containers.

Do not introduce additional DDD patterns or abstractions merely because they are commonly used in other projects. Follow the actual architecture and conventions of BoostHub.

## 1. Context and Preparation

Before implementing Domain changes:

1. Read `AGENTS.md`, `README.md`, and `architecture.md` if they have not already been reviewed or may have changed.
2. Read the relevant backend documentation:
   - `docs/backend/domain-modeling.md`
   - `docs/backend/error-handling.md`
   - `docs/backend/persistence.md`
3. Read this Skill and other directly relevant Skills.
4. Inspect the existing Entity and Value Object implementations.
5. Inspect the base classes in `Core.Domain`.
6. Inspect existing Domain Errors and their usage.
7. Inspect the corresponding EF Core configurations when modifying persisted models.
8. Identify which business invariants and state transitions are affected.

Reuse the established patterns. Do not introduce a new modeling convention without a concrete reason.

If a business rule is ambiguous, ask the user rather than inventing its expected behavior.

## 2. Domain Layer Responsibilities

`Core.Domain` owns:

- Domain Entities.
- Value Objects.
- Domain Errors.
- Domain-specific exceptions.
- Business rules and invariants.
- Entity state transitions.

The Domain layer must not depend on infrastructure implementations or HTTP-specific types.

Do not place the following responsibilities inside Domain models:

- HTTP request or response handling.
- Database access.
- EF Core queries.
- Repository implementations.
- Application use case orchestration.
- Authorization infrastructure.
- External service communication.
- Logging infrastructure.

Domain models should remain independent of the application execution mechanism.

## 3. Entity Modeling

All current Domain Entities inherit from either:

- `EntityBase<Guid>`
- `AggregateRootBase<Guid>`

Follow the base type used by the existing model and inspect its implementation before changing inheritance.

Do not introduce another Entity base class or modify the existing inheritance hierarchy without explicit approval.

### 3.1. Entity Construction

Entities must follow these conventions:

- Constructors are private.
- New instances are created through a public static `Create` factory.
- A private parameterless constructor is provided for EF Core.
- The factory is responsible for validating the initial state.
- The factory must return a valid Entity or throw an appropriate Domain exception.

Example:

```csharp
public sealed class ExampleEntity : EntityBase<Guid>
{
    public string Name { get; private set; } = null!;

    private ExampleEntity()
    {
    }

    private ExampleEntity(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public static ExampleEntity Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException(DomainErrors.Example.InvalidName);
        }

        return new ExampleEntity(Guid.NewGuid(), name);
    }
}
```

This example illustrates the construction convention. Adapt identifiers, properties, errors, and validation rules to the actual business model.

Do not expose public constructors for general Entity creation.

Do not allow application code to instantiate Entities in ways that bypass their factories.

### 3.2. Property Accessibility

Entity properties must use the appropriate accessibility:

- `init` for properties that must not change after initialization.
- `private set` for properties whose values may change through Entity behavior methods.

Do not expose public setters.

Do not use public `init` properties for state that must be controlled by Domain behavior after creation.

Do not make mutable properties externally accessible merely to simplify mapping or persistence.

### 3.3. State Changes

All Entity state changes must happen through methods defined by the Entity itself.

For example:

```csharp
public void Rename(string name)
{
    if (string.IsNullOrWhiteSpace(name))
    {
        throw new DomainException(DomainErrors.Example.InvalidName);
    }

    Name = name;
}
```

The method must enforce every invariant relevant to the state transition.

Rules:

- Validate new values before changing state.
- Preserve the Entity's invariants after every operation.
- Do not expose setters as an alternative to behavior methods.
- Do not allow Handlers or Services to modify Entity state directly.
- Avoid methods that simply expose internal setters without enforcing meaningful rules.

If a state transition is invalid, reject it through the established Domain exception and error conventions.

### 3.4. Entity Collections

Collections may be used when they represent part of an Entity's state.

Follow these rules:

- Expose collections as `IReadOnlyCollection<T>`.
- Keep the mutable collection private.
- Do not expose mutable collection instances to application code.
- Perform collection modifications through Entity methods.
- Enforce collection-related invariants inside those methods.

Example:

```csharp
private readonly List<ExampleItem> _items = [];

public IReadOnlyCollection<ExampleItem> Items => _items.AsReadOnly();
```

Use the existing collection patterns where available.

Do not introduce public mutable collections or unrestricted collection setters.

### 3.5. Navigation Properties

Domain Entities must not contain EF Core navigation properties.

Relationships are represented through identifiers and persistence configuration.

For example, use a foreign key property such as `UserId` rather than adding a `User` navigation property to the Domain Entity.

Do not introduce navigation properties to simplify EF Core queries.

If a query requires related data, retrieve it through the appropriate Feature Query contract and Projection.

## 4. Value Object Modeling

Value Objects represent immutable concepts whose identity is determined by their values rather than a separate Entity identifier.

All current Value Objects inherit from `ValueObjectBase`.

Inspect the existing base implementation and follow its equality conventions.

### 4.1. Value Object Construction

Value Objects must follow these rules:

- Constructors are private.
- Creation happens through a public static `Create` factory.
- A private parameterless constructor is provided for EF Core compatibility.
- The factory validates the supplied values.
- Invalid values result in a `DomainException` containing the appropriate Domain Error.

Example:

```csharp
public sealed class ExampleValue : ValueObjectBase
{
    public string Value { get; }

    private ExampleValue()
    {
        Value = null!;
    }

    private ExampleValue(string value)
    {
        Value = value;
    }

    public static ExampleValue Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(DomainErrors.Example.InvalidValue);
        }

        return new ExampleValue(value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
```

Adapt the example to the actual Value Object and its invariants.

### 4.2. Immutability

Value Objects must be fully immutable.

Rules:

- All properties use get-only accessors.
- Do not use `private set` or `init` properties.
- Values are assigned only during construction through the `Create` factory.
- Do not expose methods that mutate the Value Object.
- A changed value must be represented by creating another Value Object.

Do not weaken immutability to simplify EF Core mapping.

### 4.3. Equality

Value Object equality must be based on `GetEqualityComponents()`.

Rules:

- Include every property that contributes to the Value Object's identity.
- Exclude properties that do not participate in value equality, if such properties exist.
- Preserve ordering and consistency of equality components.
- Do not implement a separate equality mechanism unless the existing base type requires it.

When adding or changing a property, review whether it must be included in equality.

### 4.4. Conversions

Implicit or explicit conversion operators may be introduced when they improve usability and preserve clear semantics.

Use implicit conversions only when conversion is unambiguous and cannot hide meaningful validation or data loss.

Use explicit conversions when the operation should be visible at the call site.

Do not add conversion operators merely to reduce a small amount of code.

## 5. Domain Invariants and Validation

Domain invariants must be enforced by the Domain model itself.

A valid Entity or Value Object must remain valid throughout its lifetime.

### 5.1. Creation Invariants

Factories must validate the initial state.

Consider:

- Required values.
- Empty identifiers where applicable.
- String constraints.
- Numeric ranges.
- Valid combinations of properties.
- Relationships represented by identifiers.
- Initial status or state.
- Other business-specific constraints.

Do not assume that application validation is sufficient to guarantee Domain integrity.

### 5.2. State Transition Invariants

Behavior methods must validate whether a requested operation is allowed in the current state.

For example, a status transition must consider the current status and the permitted next status.

Do not implement state changes as unrestricted property assignments.

### 5.3. Validation Boundaries

Use the correct layer for each type of validation:

- FluentValidation validates incoming application input.
- Domain factories validate Entity and Value Object creation.
- Domain behavior methods validate state transitions and business invariants.
- Persistence constraints protect database integrity.

These layers complement one another.

Do not move business invariants exclusively into FluentValidation or database constraints.

Do not duplicate every application validation rule inside the Domain without a Domain-level reason.

## 6. Domain Errors and Exceptions

Domain Errors belong to `Core.Domain`.

When a Domain operation violates an invariant, throw the established `DomainException` with a corresponding Domain Error.

### 6.1. Error Definitions

Follow the existing Domain Error organization and naming conventions.

Rules:

- Define errors centrally using the existing Domain Error structure.
- Use descriptive names that communicate the violated business rule.
- Provide meaningful error messages.
- Use the appropriate error code and HTTP status mapping conventions.
- Reuse an existing error when it represents the same business condition.

Do not create duplicate errors for identical conditions.

Do not define Domain Errors inside Feature Handlers or HTTP Endpoints.

### 6.2. DomainException

Use `DomainException` for violated Domain invariants.

Rules:

- Throw it from Entity factories, Value Object factories, or Domain behavior methods when appropriate.
- Pass the relevant Domain Error.
- Do not use it for ordinary application control flow.
- Do not catch it inside the Domain model merely to convert it into another result type.
- Do not replace it with generic exceptions when an established Domain Error exists.

Domain exceptions are handled by the application's existing exception middleware.

Do not convert Domain exceptions into `ResultBase` inside Domain models.

See `error-handling.md` for the complete error propagation and HTTP mapping behavior.

## 7. Entity Identity and Base Classes

Inspect `EntityBase<Guid>` and `AggregateRootBase<Guid>` before implementing changes related to identity or equality.

Rules:

- Follow the identity behavior implemented by the existing base classes.
- Do not introduce a second identifier property.
- Do not override equality or identity behavior without a concrete requirement.
- Do not change the base class implementation to accommodate one Entity without understanding the impact on all existing models.

### AggregateRootBase

Although some current Entities inherit from `AggregateRootBase<Guid>`, the current implementation does not establish a complete DDD Aggregate model.

For now:

- Follow the existing inheritance convention.
- Do not assume that every `AggregateRootBase` Entity represents a fully enforced Aggregate.
- Do not introduce Aggregate boundaries, Aggregate-specific repositories, or Aggregate consistency rules without explicit architectural approval.
- Do not claim that the project implements full DDD Aggregate semantics.

Any change to the meaning or behavior of `AggregateRootBase` requires reviewing its impact across the Domain and persistence layers.

## 8. EF Core Compatibility

Domain models are persisted directly through EF Core.

There are no separate persistence Entity models.

Domain modeling decisions must therefore remain compatible with the existing EF Core configuration approach.

### 8.1. Constructors

Entities and Value Objects must retain their private parameterless constructors for EF Core materialization.

Do not remove these constructors because application code must use factories.

The EF Core constructor exists for persistence materialization, not general application creation.

### 8.2. Property Mapping

Follow the existing configuration conventions:

- Each persisted Entity has a separate `IEntityTypeConfiguration<TEntity>` class.
- Configurations are located in `Adapters.Outbound.Postgres/EntityConfigurations`.
- Configurations are internal and sealed.
- `AppDbContext` discovers configurations through `ApplyConfigurationsFromAssembly`.

When adding a persisted property, review whether its EF Core configuration must also be updated.

Do not move EF Core configuration into Domain Entities.

### 8.3. Value Object Mapping

Value Objects are mapped using EF Core `OwnsOne`, including nested `OwnsOne` mappings when necessary.

When adding or changing a Value Object:

- Review its owning Entity configuration.
- Ensure all required properties are mapped.
- Follow explicit column naming conventions.
- Preserve the existing ownership mapping.
- Do not introduce navigation properties into Domain models.

### 8.4. Relationships

Relationships are configured through EF Core configuration.

Follow existing conventions:

- Use foreign key properties on Domain Entities.
- Configure relationships without Domain navigation properties.
- Configure requiredness explicitly.
- Configure delete behavior explicitly.
- Use the appropriate foreign key constraints.

Do not rely on EF Core conventions when the existing project explicitly configures the relationship.

### 8.5. Enum Mapping

Enums are stored as strings according to the existing persistence convention.

When adding or changing an enum property, ensure its configuration follows the existing approach.

Do not introduce a different storage representation without explicit approval.

## 9. Application Layer Interaction

Domain models must be used through the established Application flow.

Rules:

- Handlers coordinate application use cases.
- Repositories provide access to Domain Entities.
- Handlers invoke Entity factories and behavior methods.
- Services may coordinate reusable application logic.
- `IUnitOfWork` controls persistence saving and transaction execution.

Do not make Domain Entities depend on:

- `IUnitOfWork`.
- Repository interfaces.
- Wolverine.
- FluentValidation.
- HTTP abstractions.
- Application Services.
- Infrastructure implementations.

Do not introduce service dependencies into Entity constructors or factories.

Domain behavior should remain deterministic and independent of infrastructure.

## 10. Domain Modeling Review

Before considering a Domain change complete, review the following checklist.

- [ ] The model belongs in `Core.Domain`.
- [ ] The correct existing base class is used.
- [ ] Entity constructors are private.
- [ ] A private parameterless EF Core constructor exists.
- [ ] Entity creation uses a static `Create` factory.
- [ ] Value Object creation uses a static `Create` factory.
- [ ] Value Objects are fully immutable.
- [ ] Entity properties use the correct `init` or `private set` accessibility.
- [ ] Entity state changes happen only through behavior methods.
- [ ] Entity collections are exposed as `IReadOnlyCollection<T>`.
- [ ] No EF Core navigation properties were introduced.
- [ ] All relevant creation invariants are enforced.
- [ ] All relevant state transition invariants are enforced.
- [ ] Domain Errors follow established conventions.
- [ ] Domain exceptions are used appropriately.
- [ ] Value Object equality components are complete.
- [ ] EF Core configurations are updated where necessary.
- [ ] Application and infrastructure dependencies were not introduced into Domain.
- [ ] No unapproved architectural abstractions or patterns were added.

Apply only the items relevant to the changed model.

Do not add unnecessary code merely to satisfy the checklist.

## 11. Scope Control

Domain modeling changes can affect persistence, application behavior, and API contracts.

Rules:

- Implement only the requested business behavior.
- Do not silently change existing business rules.
- Do not refactor unrelated Entities or Value Objects.
- Do not introduce new base classes or modeling abstractions without approval.
- Do not introduce full Aggregate semantics without approval.
- Do not add Domain Events or event dispatching infrastructure based on assumptions.
- Do not introduce external dependencies into `Core.Domain`.

If a requested change requires modifying an existing architectural convention, explain the impact and obtain approval before proceeding.

## 12. Verification

After making Domain changes:

1. Review the complete diff.
2. Verify that Entity and Value Object construction follows established conventions.
3. Verify that all affected invariants are enforced.
4. Verify that no forbidden dependencies were introduced.
5. Review affected EF Core configurations.
6. Run `dotnet build`.
7. Resolve build errors before considering the task complete.
8. Review compiler warnings introduced by the changes.

Do not run database migrations or external infrastructure operations without explicit user approval.

Tests are currently absent from the project. Do not introduce testing infrastructure or tests unless explicitly requested or approved.

## 13. Completion Report

After implementation, provide a concise report containing:

1. Domain models created or modified.
2. Business rules and invariants implemented.
3. Domain Errors added or reused.
4. Changes to Entity or Value Object behavior.
5. EF Core configuration changes, if applicable.
6. Other affected application or persistence components.
7. Build result.
8. Remaining issues or decisions requiring user input.

Do not claim that behavior was verified if it was not.