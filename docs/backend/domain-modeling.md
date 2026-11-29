# Domain Modeling

## 1. General Principles

The Domain layer contains the core business logic and rules of BoostHub.

It is responsible for:
- Representing business concepts through Entities and Value Objects.
- Enforcing business invariants.
- Controlling changes to domain object state.
- Preventing invalid domain states.

Domain objects must protect their own integrity. External code must not be able to modify their state in ways that bypass domain rules.

## 2. Entities

### 2.1. Base Classes

All current Entities inherit from either:

- `EntityBase<Guid>`
- `AggregateRootBase<Guid>`

Both base classes provide the common Entity functionality.

Currently, `AggregateRootBase` is functionally equivalent to `EntityBase`. It does not yet introduce distinct Aggregate Root behavior.

The separation of Aggregate Roots and regular Entities is planned for a future refactoring.

### 2.2. Constructors and Creation

Entities must follow these construction rules:

- Constructors must be private.
- Entity creation must happen through a static factory method named `Create`.
- A private parameterless constructor must be provided for EF Core.
- A constructor accepting the required Entity data must be provided where appropriate.

The factory method is responsible for validating the initial state and ensuring that the Entity is created with valid data.

### 2.3. Property Mutability

Entity properties follow these rules:

- Immutable properties must use `init`.
- Mutable properties must use `private set`.
- State changes must be performed through internal Entity behavior methods.

External code must not directly modify Entity properties.

This ensures that all state transitions remain under the control of the Entity itself.

### 2.4. Navigation Properties

Entities must not contain navigation properties.

Relationships between entities are configured and handled through EF Core configurations and foreign keys without navigation properties.

Collections may be used when required by the domain model, but they must be exposed as `IReadOnlyCollection`.

## 3. Value Objects

### 3.1. Base Class

All Value Objects inherit from `ValueObjectBase`.

Value Object equality is implemented through the `GetEqualityComponents` method.

This ensures that two Value Objects with the same underlying values are considered equal.

### 3.2. Creation and Validation

Value Objects must follow these rules:

- Constructors must be private.
- Creation must happen through a static factory method named `Create`.
- A private parameterless constructor must be provided for EF Core.
- All domain invariants must be validated during creation.

If validation fails, the factory method throws a `DomainException` containing the corresponding Domain Error.

### 3.3. Immutability

Value Objects must be fully immutable.

All properties must use get-only accessors. Properties must not use `set`, `private set`, or `init`.

Values are assigned only during object creation through the `Create` factory method.

Once created, a Value Object cannot be modified.

### 3.4. Type Conversions

Implicit or explicit conversion operators may be implemented when they improve usability and make the domain model clearer.

Conversions should be introduced only when they have a clear purpose and do not hide important domain behavior.

## 4. Domain Invariants

Domain invariants must be enforced inside the corresponding Entity or Value Object.

Validation must not depend solely on Application-level validation.

Entities are responsible for validating state transitions through their behavior methods, while Value Objects validate their values during creation.

When an invariant is violated, the domain object throws a `DomainException` containing the corresponding Domain Error.

This ensures that domain integrity is maintained regardless of where an operation originates.

## 5. Aggregate Roots

The project currently uses `AggregateRootBase<Guid>` as a base class for some domain objects.

However, there are currently no fully established Aggregate Roots or explicit aggregate boundaries in the domain model.

The current implementation should therefore not be considered a complete implementation of DDD Aggregates.

A future refactoring is planned to introduce a clearer separation between Aggregate Roots and regular Entities, including their responsibilities and boundaries.