---
name: domain-modeling
description: Create and modify BoostHub Domain Aggregates, Aggregate Roots, dependent Entities, Value Objects, Domain Errors, and business behavior while enforcing Aggregate boundaries, encapsulation, invariants, and EF Core compatibility.
---

# Domain Modeling

## Purpose

This Skill defines how to create and modify Domain models in BoostHub.

The objective is to keep business rules, state transitions, and invariants inside the Domain layer while enforcing the established Aggregate boundaries and preserving compatibility with the persistence architecture.

Domain models must represent valid business concepts and prevent invalid states from being introduced through application code.

Do not treat Domain Entities as simple data containers.

Do not introduce additional DDD patterns or abstractions merely because they are commonly used in other projects. Follow the actual architecture and conventions of BoostHub.

## 1. Context and Preparation

Before implementing Domain changes:

1. Read `AGENTS.md`.
2. Read `README.md` and `docs/architecture.md` when relevant or when their contents may have changed.
3. Read the relevant backend documentation:
   - `docs/backend/domain-modeling.md`
   - `docs/backend/error-handling.md`
   - `docs/backend/persistence.md`
4. Read this Skill and other directly relevant Skills.
5. Inspect the existing Domain folder and its Entity implementations.
6. Inspect the base classes in `Core.Domain`.
7. Inspect existing Domain Errors and their usage.
8. Inspect the corresponding Repository contracts and implementations when Aggregate access is affected.
9. Inspect the corresponding EF Core configurations when modifying persisted models.
10. Identify which business invariants, Aggregate boundaries, and state transitions are affected.

Reuse established patterns.

If a business rule or Aggregate boundary is ambiguous, ask the user rather than inventing its expected behavior.

## 2. Domain Layer Responsibilities

`Core.Domain` owns:

- Domain Aggregates.
- Aggregate Roots.
- Dependent Entities.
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

Domain models must remain independent of the application execution mechanism.

## 3. Aggregate Structure

Every Domain folder represents one Aggregate.

The Entity named `<FolderName>Entity` is the Aggregate Root of that folder.

For example:

```text
Core.Domain/
└── Account/
    ├── AccountEntity.cs
    ├── AccountErrors.cs
    └── ...
```

In this example, `AccountEntity` is the Aggregate Root.

### 3.1. Aggregate Root

Aggregate Roots inherit from:

```csharp
AggregateRootBase<Guid>
```

The Aggregate Root is the entry point for operations that modify its Aggregate.

It is responsible for:

- Protecting Aggregate invariants.
- Controlling changes to its own state.
- Coordinating changes to dependent Entities.
- Ensuring that operations preserve the consistency of the Aggregate.

All modifications to dependent Entities must be performed through their owning Aggregate Root.

Application code must not retrieve a dependent Entity independently and modify it directly.

### 3.2. Dependent Entities

Dependent Entities inherit from:

```csharp
EntityBase<Guid>
```

A dependent Entity belongs to its owning Aggregate and must not be treated as an independently managed Aggregate.

Rules:

- Dependent Entities must not have independent Repository contracts.
- Dependent Entity modifications must be initiated through the owning Aggregate Root.
- Dependent Entity state must not be modified directly by Feature Handlers or Services.
- Dependent Entities must not expose public setters.
- Their behavior methods must enforce their own local invariants where appropriate.
- Aggregate-wide invariants must be enforced by the Aggregate Root.

A dependent Entity may expose behavior methods, but application code must not invoke those methods directly to bypass its Aggregate Root.

The Aggregate Root must coordinate the operation and invoke the appropriate dependent Entity behavior internally.

### 3.3. Aggregate Access and Repository Boundaries

Repositories manage Aggregate Roots.

Rules:

- Each Aggregate has its corresponding Repository contract and implementation according to existing conventions.
- Do not create independent Repositories for dependent Entities.
- Retrieve dependent Entities through their owning Aggregate Root.
- Do not introduce direct dependent Entity persistence operations from Feature Handlers.
- Do not expose Repository implementations to the Domain layer.

If a use case needs to modify a dependent Entity, retrieve its Aggregate Root and invoke the corresponding Aggregate Root method.

### 3.4. Cross-Aggregate Operations

One Aggregate must not directly modify another Aggregate's state.

When an application use case involves multiple Aggregates:

1. Coordinate the operation in the appropriate Feature Handler or application Service.
2. Retrieve each required Aggregate Root through its Repository.
3. Invoke each Aggregate Root's public behavior methods.
4. Preserve the invariants of each Aggregate independently.
5. Respect the application's persistence and transaction configuration.

Do not introduce direct references that allow one Aggregate to bypass another Aggregate Root's behavior.

Do not introduce Domain Services or additional coordination abstractions unless the business behavior genuinely requires them.

## 4. Entity Modeling

Domain Entities inherit from either:

- `AggregateRootBase<Guid>` for Aggregate Roots.
- `EntityBase<Guid>` for dependent Entities.

Follow the correct role of the Entity within its Aggregate.

Do not introduce another Entity base class or modify the existing inheritance hierarchy without explicit approval.

### 4.1. Entity Construction

Entities must follow these conventions:

- Constructors are private.
- New instances are created through a public static `Create` factory.
- A private parameterless constructor is provided for EF Core.
- The factory validates the initial state.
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

### 4.2. Property Accessibility

Entity properties must use the appropriate accessibility:

- `init` for properties that must not change after initialization.
- `private set` for properties whose values may change through Entity behavior methods.

Do not expose public setters.

Do not use public `init` properties for state that must be controlled by Domain behavior after creation.

Do not make mutable properties externally accessible merely to simplify mapping or persistence.

### 4.3. State Changes

All Entity state changes must happen through methods defined by the Entity itself.

For Aggregate Roots, these methods also coordinate modifications to dependent Entities.

Rules:

- Validate new values before changing state.
- Preserve the Entity's invariants after every operation.
- Preserve Aggregate-wide invariants in the Aggregate Root.
- Do not expose setters as an alternative to behavior methods.
- Do not allow Handlers or Services to modify Entity state directly.
- Avoid methods that simply expose internal setters without enforcing meaningful rules.

If a state transition is invalid, reject it through the established Domain exception and error conventions.

### 4.4. Entity Collections

Collections may be used when they represent part of an Aggregate's state.

Follow these rules:

- Expose collections as `IReadOnlyCollection<T>`.
- Keep the mutable collection private.
- Do not expose mutable collection instances to application code.
- Perform collection modifications through the owning Aggregate Root.
- Enforce collection-related invariants inside the Aggregate Root.

Example:

```csharp
private readonly List<ExampleItemEntity> _items = [];

public IReadOnlyCollection<ExampleItemEntity> Items => _items.AsReadOnly();
```

Use the existing collection patterns where available.

Do not introduce public mutable collections or unrestricted collection setters.

### 4.5. Navigation Properties

Domain Entities must not contain EF Core navigation properties.

Relationships are represented through identifiers and persistence configuration.

For example, use a foreign key property such as `UserId` rather than adding a `User` navigation property to the Domain Entity.

Do not introduce navigation properties to simplify EF Core queries.

If a query requires related data, retrieve it through the appropriate Feature Query contract and Projection.

## 5. Value Object Modeling

Value Objects represent immutable concepts whose identity is determined by their values rather than a separate Entity identifier.

All current Value Objects inherit from `ValueObjectBase`.

Inspect the existing base implementation and follow its equality conventions.

### 5.1. Value Object Construction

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

### 5.2. Immutability

Value Objects must be fully immutable.

Rules:

- All properties use get-only accessors.
- Do not use `private set` or `init` properties.
- Values are assigned only during construction through the `Create` factory.
- Do not expose methods that mutate the Value Object.
- A changed value must be represented by creating another Value Object.

Do not weaken immutability to simplify EF Core mapping.

### 5.3. Equality

Value Object equality must be based on `GetEqualityComponents()`.

Rules:

- Include every property that contributes to the Value Object's identity.
- Exclude properties that do not participate in value equality, if such properties exist.
- Preserve ordering and consistency of equality components.
- Do not implement a separate equality mechanism unless the existing base type requires it.

When adding or changing a property, review whether it must be included in equality.

### 5.4. Value Object Organization

Follow the existing Domain folder organization.

Do not assume that every Value Object must be placed inside its owning Aggregate folder.

Choose its location according to existing project conventions and the actual ownership and reuse requirements.

Do not introduce new organizational conventions without approval.

### 5.5. Conversions

Implicit or explicit conversion operators may be introduced when they improve usability and preserve clear semantics.

Use implicit conversions only when conversion is unambiguous and cannot hide meaningful validation or data loss.

Use explicit conversions when the operation should be visible at the call site.

Do not add conversion operators merely to reduce a small amount of code.

## 6. Domain Invariants and Validation

Domain invariants must be enforced by the Domain model itself.

A valid Aggregate must remain valid throughout its lifetime.

### 6.1. Creation Invariants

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

### 6.2. State Transition Invariants

Behavior methods must validate whether a requested operation is allowed in the current state.

For example, a status transition must consider the current status and the permitted next status.

The Aggregate Root must enforce invariants that depend on multiple Entities or the Aggregate's overall state.

Do not implement state changes as unrestricted property assignments.

### 6.3. Validation Boundaries

Use the correct layer for each type of validation:

- FluentValidation validates incoming application input.
- Domain factories validate Entity and Value Object creation.
- Domain behavior methods validate state transitions and business invariants.
- Aggregate Roots enforce Aggregate-wide invariants.
- Persistence constraints protect database integrity.

These layers complement one another.

Do not move business invariants exclusively into FluentValidation or database constraints.

Do not duplicate every application validation rule inside the Domain without a Domain-level reason.

## 7. Domain Errors and Exceptions

Domain Errors belong to `Core.Domain`.

When a Domain operation violates an invariant, throw the established `DomainException` with a corresponding Domain Error.

### 7.1. Error Definitions

Follow the existing Domain Error organization and naming conventions.

Rules:

- Define errors centrally using the existing Domain Error structure.
- Keep Aggregate-specific errors with the corresponding Aggregate's Domain Error definitions.
- Errors related to dependent Entity behavior belong to the owning Aggregate's error definitions.
- Use descriptive names that communicate the violated business rule.
- Provide meaningful error messages.
- Use the appropriate error code and HTTP status mapping conventions.
- Reuse an existing error when it represents the same business condition.

Do not create duplicate errors for identical conditions.

Do not define Domain Errors inside Feature Handlers or HTTP Endpoints.

### 7.2. DomainException

Use `DomainException` for violated Domain invariants.

Rules:

- Throw it from Entity factories, Value Object factories, or Domain behavior methods when appropriate.
- Pass the relevant Domain Error.
- Do not use it for ordinary application control flow.
- Do not catch it inside the Domain model merely to convert it into another result type.
- Do not replace it with generic exceptions when an established Domain Error exists.

Domain exceptions are handled by the application's existing exception middleware.

Do not convert Domain exceptions into `ResultBase` inside Domain models.

See `docs/backend/error-handling.md` for the complete error propagation and HTTP mapping behavior.

## 8. Entity Identity and Base Classes

Inspect `EntityBase<Guid>` and `AggregateRootBase<Guid>` before implementing changes related to identity or equality.

Rules:

- Follow the identity behavior implemented by the existing base classes.
- Do not introduce a second identifier property.
- Do not override equality or identity behavior without a concrete requirement.
- Do not change the base class implementation to accommodate one Entity without understanding the impact on all existing models.

### 8.1. AggregateRootBase

`AggregateRootBase<Guid>` represents the base class for Aggregate Roots in BoostHub.

Follow the Aggregate boundaries defined in this Skill.

Do not treat an Aggregate Root as an ordinary Entity whose dependent Entities can be modified independently.

Do not bypass Aggregate Root behavior merely because EF Core allows a dependent Entity to be loaded or tracked separately.

Any change to the behavior of `AggregateRootBase` requires reviewing its impact across all Aggregates and the persistence layer.

## 9. EF Core Compatibility

Domain models are persisted directly through EF Core.

There are no separate persistence Entity models.

Domain modeling decisions must therefore remain compatible with the existing EF Core configuration approach.

### 9.1. Constructors

Entities and Value Objects must retain their private parameterless constructors for EF Core materialization.

Do not remove these constructors because application code must use factories.

The EF Core constructor exists for persistence materialization, not general application creation.

### 9.2. Property Mapping

Follow the existing configuration conventions:

- Each persisted Entity has a separate `IEntityTypeConfiguration<TEntity>` class.
- Configurations are located in `Adapters.Outbound.Postgres/EntityConfigurations`.
- Configurations are internal and sealed.
- `AppDbContext` discovers configurations through `ApplyConfigurationsFromAssembly`.

When adding a persisted property, review whether its EF Core configuration must also be updated.

Do not move EF Core configuration into Domain Entities.

### 9.3. Value Object Mapping

Value Objects are mapped using EF Core `OwnsOne`, including nested `OwnsOne` mappings when necessary.

When adding or changing a Value Object:

- Review its owning Entity configuration.
- Ensure all required properties are mapped.
- Follow explicit column naming conventions.
- Preserve the existing ownership mapping.
- Do not introduce navigation properties into Domain models.

### 9.4. Relationships

Relationships are configured through EF Core configuration.

Follow existing conventions:

- Use foreign key properties on Domain Entities.
- Configure relationships without Domain navigation properties.
- Configure requiredness explicitly.
- Configure delete behavior explicitly.
- Use the appropriate foreign key constraints.

Do not rely on EF Core conventions when the existing project explicitly configures the relationship.

### 9.5. Enum Mapping

Enums are stored as strings according to the existing persistence convention.

When adding or changing an enum property, ensure its configuration follows the existing approach.

Do not introduce a different storage representation without explicit approval.

For detailed EF Core and persistence procedures, use the `ef-core-persistence` Skill.

## 10. Application Layer Interaction

Domain models must be used through the established Application flow.

Rules:

- Handlers coordinate application use cases.
- Repositories provide access to Aggregate Roots.
- Handlers invoke Aggregate Root factories and behavior methods.
- Aggregate Roots coordinate changes to their dependent Entities.
- Services may coordinate reusable application logic.
- Persistence is handled through the established Application and Wolverine pipeline.

Do not make Domain Entities depend on:

- `IUnitOfWork`.
- Repository interfaces.
- Wolverine.
- FluentValidation.
- HTTP abstractions.
- Application Services.
- Infrastructure implementations.

Do not introduce service dependencies into Entity constructors or factories.

Domain behavior must remain deterministic and independent of infrastructure.

### 10.1. Modifying Dependent Entities

When a Feature Handler needs to modify a dependent Entity:

1. Identify the owning Aggregate.
2. Retrieve its Aggregate Root through the corresponding Repository.
3. Call the Aggregate Root method that represents the requested business operation.
4. Let the Aggregate Root validate the operation and coordinate the dependent Entity change.
5. Persist the resulting Aggregate changes through the established application pipeline.

Do not retrieve a dependent Entity through an independent Repository.

Do not call its state-changing methods directly from a Handler or Service.

If the Aggregate Root does not expose the required operation, add an appropriate behavior method to the Aggregate Root rather than bypassing it.

## 11. Domain Events

Follow existing Domain Event conventions when working with Domain Events.

Do not introduce Domain Events merely to notify another part of the same synchronous application flow.

Do not introduce event dispatching infrastructure, an outbox, or external messaging based on assumptions.

When a requested business operation genuinely requires Domain Events:

1. Inspect the existing event abstractions and dispatching behavior.
2. Determine the required event ownership and lifecycle.
3. Identify persistence and transaction implications.
4. Ask for approval before introducing new event infrastructure or changing the existing event lifecycle.

Do not assume that RabbitMQ or an external message broker is already integrated.

## 12. Domain Modeling Review

Before considering a Domain change complete, review the following checklist.

- [ ] The model belongs in `Core.Domain`.
- [ ] The correct Aggregate folder is used.
- [ ] The `<FolderName>Entity` is the Aggregate Root.
- [ ] Aggregate Roots inherit from `AggregateRootBase<Guid>`.
- [ ] Dependent Entities inherit from `EntityBase<Guid>`.
- [ ] Dependent Entities are not managed through independent Repositories.
- [ ] All dependent Entity modifications go through their owning Aggregate Root.
- [ ] Aggregate-wide invariants are enforced by the Aggregate Root.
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

## 13. Scope Control

Domain modeling changes can affect persistence, application behavior, and API contracts.

Rules:

- Implement only the requested business behavior.
- Do not silently change existing business rules.
- Do not refactor unrelated Aggregates, Entities, or Value Objects.
- Do not introduce new base classes or modeling abstractions without approval.
- Do not weaken Aggregate boundaries to simplify application code.
- Do not introduce speculative future requirements.
- Do not add Domain Events or event dispatching infrastructure based on assumptions.
- Do not introduce external dependencies into `Core.Domain`.

If a requested change requires modifying an existing architectural convention:

1. Explain why the change is necessary.
2. Describe its impact.
3. Identify the affected Aggregates and application components.
4. Obtain approval before proceeding.

## 14. Testing

Domain behavior must be covered by the appropriate tests.

Use:

- `Domain.UnitTests` for isolated Entity, Aggregate Root, Value Object, and business rule behavior.
- `Features.IntegrationTests` for application use cases that coordinate Domain behavior with persistence or other application components.

When changing an Aggregate Root or dependent Entity:

- Test relevant creation behavior.
- Test relevant state transitions.
- Test Aggregate invariants.
- Test that invalid operations are rejected.
- Test dependent Entity changes through the Aggregate Root's public behavior.

Do not test dependent Entity behavior by bypassing its Aggregate Root when the behavior is part of an Aggregate operation.

Use the `test-writing` Skill for test structure, naming, assertions, test data, and execution procedures.

## 15. Verification

After making Domain changes:

1. Review the complete diff.
2. Verify that Entity and Value Object construction follows established conventions.
3. Verify that all affected Aggregate invariants are enforced.
4. Verify that dependent Entity changes go through the owning Aggregate Root.
5. Verify that no forbidden dependencies were introduced.
6. Review affected EF Core configurations.
7. Run the relevant Domain Unit Tests.
8. Run relevant Feature Integration Tests when application behavior or persistence is affected.
9. Run `dotnet build`.
10. Resolve build errors and relevant test failures before considering the task complete.
11. Review compiler warnings introduced by the changes.

Do not run Docker, Docker Compose, database migrations, or external infrastructure operations without explicit user approval.

## 16. Completion Report

After implementation, provide a concise report containing:

1. Aggregates and Domain models created or modified.
2. Business rules and invariants implemented.
3. Aggregate Root behavior added or changed.
4. Dependent Entity changes and how they are coordinated.
5. Domain Errors added or reused.
6. Value Object changes, if applicable.
7. EF Core configuration changes, if applicable.
8. Other affected application or persistence components.
9. Tests added or modified.
10. Build and test results.
11. Remaining issues or decisions requiring user input.

Do not claim that behavior was verified if it was not.