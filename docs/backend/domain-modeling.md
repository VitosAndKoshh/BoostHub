# Domain Modeling

## 1. Purpose

This document defines the Domain Modeling conventions used in the BoostHub Backend.

It describes:

- Domain layer responsibilities;
- Aggregate boundaries;
- Aggregate Roots and dependent Entities;
- Value Objects;
- Entity creation and state management;
- Domain invariants;
- Domain errors and exceptions;
- Domain services;
- Relationships between Aggregates.

The Domain Model is responsible for representing business concepts and enforcing business rules independently of HTTP, database, and other infrastructure concerns.

## 2. Domain Layer Responsibilities

The Domain layer contains the core business model of BoostHub.

It is responsible for:

- Representing business entities and concepts;
- Defining Aggregate boundaries;
- Enforcing business invariants;
- Controlling state transitions;
- Defining Value Objects;
- Representing Domain errors;
- Maintaining consistency within Aggregates.

The Domain layer must not depend on:

- ASP.NET Core;
- Wolverine;
- Entity Framework Core;
- PostgreSQL;
- HTTP request or response types;
- Infrastructure-specific implementations;
- Application Handlers.

Domain logic must remain independent of the technologies used to execute and persist application operations.

## 3. Domain Structure

Each folder directly under the Domain project represents a separate Aggregate.

The folder name determines the corresponding Aggregate Root Entity name.

Example:

```text
Core.Domain/
├── Account/
│   ├── AccountEntity.cs
│   ├── AccountErrors.cs
│   └── ...
├── Booster/
│   ├── BoosterEntity.cs
│   ├── BoosterApplicationEntity.cs
│   ├── BoosterErrors.cs
│   └── ...
├── Order/
│   ├── OrderEntity.cs
│   ├── OrderErrors.cs
│   └── ...
└── ...
```

The `<FolderName>Entity` class is the Aggregate Root of its folder.

Aggregate-specific Value Objects should be placed according to their actual ownership and reuse requirements. Do not impose an additional folder-placement convention that does not reflect the existing Domain design.

## 4. Aggregate Roots

An Aggregate Root is the entry point for accessing and modifying the state of its Aggregate.

Every Aggregate Root must:

- Inherit from `AggregateRootBase<Guid>`;
- Protect its internal state;
- Enforce Aggregate invariants;
- Control changes to dependent Entities;
- Expose only the operations required by the Domain and application layers.

Example:

```csharp
public sealed class OrderEntity : AggregateRootBase<Guid>
{
    private readonly List<OrderConfirmationEntity> _confirmations = [];

    public IReadOnlyCollection<OrderConfirmationEntity> Confirmations =>
        _confirmations.AsReadOnly();

    private OrderEntity()
    {
    }

    public static OrderEntity Create(/* parameters */)
    {
        // Validate input and create the Aggregate.
    }

    public void Confirm(/* parameters */)
    {
        // Apply the state transition.
    }
}
```

This example illustrates the intended structure. Actual properties, methods, and factory signatures must follow the requirements of the specific Aggregate.

### 4.1. Aggregate Boundaries

An Aggregate defines a consistency boundary.

Its Aggregate Root is responsible for maintaining invariants across the Aggregate's internal objects.

A dependent Entity must not be treated as an independently managed Aggregate.

Application code must access and modify dependent Entities through their owning Aggregate Root.

### 4.2. Dependent Entity Modifications

All changes to dependent Entities must go through their owning Aggregate Root.

This applies to:

- Creating dependent Entities;
- Updating dependent Entity state;
- Changing dependent Entity status;
- Removing dependent Entities;
- Executing operations that affect multiple objects inside the Aggregate.

For example, if `BoosterApplicationEntity` belongs to the `Booster` Aggregate, application code must not directly call its state-changing methods.

Instead, the operation must be exposed through `BoosterEntity`.

Conceptually:

```csharp
public sealed class BoosterEntity : AggregateRootBase<Guid>
{
    private readonly List<BoosterApplicationEntity> _applications = [];

    public void ApproveApplication(Guid applicationId)
    {
        var application = _applications.FirstOrDefault(
            x => x.Id == applicationId);

        if (application is null)
            throw new DomainException(BoosterErrors.ApplicationNotFound);

        application.Approve();
    }
}
```

The example is illustrative. Use the actual error and method conventions of the project.

The owning Aggregate Root must control the operation and ensure that its invariants remain valid.

## 5. Entities

Entities are objects identified by their identity rather than solely by their attributes.

The project uses the following base types:

| Type | Purpose |
|---|---|
| `AggregateRootBase<Guid>` | Base class for Aggregate Roots |
| `EntityBase<Guid>` | Base class for dependent Entities |

Dependent Entities must inherit from `EntityBase<Guid>`.

They must not inherit from `AggregateRootBase<Guid>` unless they represent an independently defined Aggregate Root.

### 5.1. Entity State

Entities must protect their state.

Use private setters or other encapsulation mechanisms rather than public setters.

State changes must be performed through explicit methods that represent meaningful Domain operations.

Avoid exposing generic state mutation methods that allow arbitrary changes without enforcing business rules.

For example:

```csharp
public void Activate()
{
    if (Status != AccountStatus.Pending)
        throw new DomainException(AccountErrors.InvalidStatusTransition);

    Status = AccountStatus.Active;
}
```

The exact transition rules depend on the business requirements of the Entity.

### 5.2. Entity Construction

Entities should be created through explicit factory methods.

The standard approach is:

- A private parameterless constructor for EF Core;
- A factory method such as `Create(...)` for application and Domain usage;
- Validation of required input during creation;
- Initialization of the Entity in a valid state.

Example:

```csharp
public sealed class AccountEntity : AggregateRootBase<Guid>
{
    public string Nickname { get; private set; }

    private AccountEntity()
    {
    }

    private AccountEntity(string nickname)
    {
        Nickname = nickname;
    }

    public static AccountEntity Create(string nickname)
    {
        if (string.IsNullOrWhiteSpace(nickname))
            throw new DomainException(AccountErrors.InvalidNickname);

        return new AccountEntity(nickname);
    }
}
```

Do not expose public constructors that allow application code to bypass the intended creation rules.

## 6. Value Objects

Value Objects represent concepts defined by their values rather than by identity.

They should be immutable.

The project uses `ValueObjectBase` as the base type for Value Objects.

A Value Object should:

- Inherit from `ValueObjectBase`;
- Have a private constructor;
- Expose a factory method;
- Protect its invariants;
- Avoid mutable public state;
- Implement value-based equality through the established base type.

Example:

```csharp
public sealed class Money : ValueObjectBase
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Create(decimal amount, string currency)
    {
        if (amount < 0)
            throw new DomainException(MoneyErrors.InvalidAmount);

        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException(MoneyErrors.InvalidCurrency);

        return new Money(amount, currency);
    }
}
```

The example illustrates the general pattern. Follow the actual equality implementation and factory conventions of the existing project.

### 6.1. Value Object Responsibilities

Value Objects should encapsulate validation and behavior related to the concept they represent.

For example, a rating range should be responsible for validating its own boundaries.

Do not move business rules into Handlers merely because the relevant data is represented by a Value Object.

### 6.2. Value Object Reuse

A Value Object may be used by multiple Aggregates when it represents a shared business concept.

Do not create duplicate Value Objects for the same concept without a meaningful difference in their business semantics.

Conversely, do not force reuse when two concepts have different invariants or meanings.

## 7. Domain Invariants

An invariant is a condition that must always hold for a valid Domain object or Aggregate.

Invariants must be enforced by the Domain Model.

Examples include:

- Required values cannot be empty;
- An operation cannot be performed in an invalid state;
- A completed operation cannot be completed again;
- A dependent Entity must belong to the correct Aggregate;
- A Value Object must contain valid values;
- An Aggregate must preserve consistency across its dependent Entities.

### 7.1. Where to Enforce Rules

Use the following responsibility boundaries:

| Rule type | Responsibility |
|---|---|
| HTTP input format and binding | Endpoint |
| Request-level validation | FluentValidation |
| Domain object validity | Domain Model |
| Aggregate invariants | Aggregate Root |
| Value Object invariants | Value Object |
| Application workflow and coordination | Handler |
| Persistence constraints | Persistence layer and database |

Validation in multiple layers is acceptable when each layer protects a different boundary.

For example, FluentValidation may reject an empty nickname before the Handler executes, while `AccountEntity.Create()` must still reject an empty nickname when called from any other application path.

The Domain Model must never rely exclusively on FluentValidation to remain valid.

## 8. Domain Errors and Exceptions

Domain errors are defined in the Domain project.

Errors should be grouped by their owning Aggregate.

For example:

```text
Core.Domain/
├── Account/
│   ├── AccountEntity.cs
│   └── AccountErrors.cs
├── Booster/
│   ├── BoosterEntity.cs
│   └── BoosterErrors.cs
└── Order/
    ├── OrderEntity.cs
    └── OrderErrors.cs
```

Errors related to dependent Entities belong to the owning Aggregate's error definitions.

Do not create separate error groups for dependent Entities unless the Domain structure explicitly defines them as independent Aggregates.

### 8.1. Domain Exceptions

The Domain Model uses `DomainException` to represent violations of Domain invariants.

Throw a Domain Exception when an operation would leave a Domain object or Aggregate in an invalid state.

Examples:

- Invalid Entity creation;
- Invalid state transition;
- Invalid Value Object construction;
- Violation of an Aggregate invariant.

Domain Exceptions are handled by the application's exception-handling middleware.

### 8.2. Domain Errors vs. Application Errors

Not every application failure is a Domain invariant violation.

Use Domain Exceptions for invalid Domain operations.

Use application Result abstractions for expected use-case outcomes, such as:

- Requested Entity does not exist;
- The current user does not own the requested resource;
- The operation is unavailable in the current application context;
- A requested resource cannot be accessed.

The distinction depends on the responsibility of the rule.

Do not move application-specific concerns into the Domain merely to reuse an error type.

Detailed error handling conventions are described in `docs/backend/error-handling.md`.

## 9. Relationships Between Aggregates

Aggregates must remain independent consistency boundaries.

One Aggregate must not directly modify another Aggregate's internal state.

When a use case involves multiple Aggregates, the application Handler coordinates the required operations.

For example:

```text
Accept Offer Use Case
        |
        v
AcceptOfferHandler
        |
        +------> Offer Aggregate
        |
        +------> Order Aggregate
        |
        v
Application Result
```

The Handler coordinates the operation while each Aggregate remains responsible for its own invariants.

### 9.1. Aggregate References

Relationships between Aggregates should generally be represented through identifiers rather than direct object references.

This keeps Aggregate boundaries explicit and avoids coupling their internal object graphs.

Use the established Domain and persistence conventions when introducing references between Aggregates.

### 9.2. Cross-Aggregate Consistency

A use case that modifies multiple Aggregates must account for the consistency requirements of all involved operations.

The application layer is responsible for coordinating the use case.

The persistence layer is responsible for implementing the required persistence behavior and transaction boundaries.

Do not assume that modifying multiple Aggregates automatically guarantees atomic persistence.

## 10. Domain Services

A Domain Service is appropriate when a business operation:

- Belongs to the Domain;
- Does not naturally belong to one Entity or Value Object;
- Requires Domain concepts to perform its operation;
- Represents meaningful Domain behavior.

Do not create Domain Services for simple Entity operations.

Do not put application workflow coordination, HTTP handling, database access, or infrastructure integration into Domain Services.

If an operation coordinates multiple Aggregates as part of an application use case, it normally belongs in the application layer rather than a Domain Service.

## 11. Domain Events

Domain Events represent meaningful occurrences inside the Domain.

They should describe something that has happened rather than request that something happen.

Examples:

- An Order was accepted;
- A Booster Application was approved;
- A Boost Request was created.

Domain Events must represent actual business occurrences.

Do not introduce events for ordinary method calls or technical operations that have no meaningful Domain significance.

When introducing or modifying Domain Events, inspect the existing event model and dispatching infrastructure.

Do not assume that an event is automatically persisted through an Outbox or delivered to external consumers unless that functionality is implemented and configured.

## 12. EF Core Compatibility

Domain Entities are mapped directly by EF Core.

There is no separate persistence Entity model.

Domain design must therefore remain compatible with the established EF Core mapping conventions.

The following conventions apply:

- Private parameterless constructors may be used by EF Core;
- Entity state is protected through private setters;
- Collections are encapsulated;
- Value Objects must be mapped through the established configuration;
- Persistence configuration belongs to the persistence adapter;
- Domain Entities must not contain EF Core-specific configuration.

Do not add persistence attributes or infrastructure dependencies to Domain classes without an established architectural reason.

Detailed EF Core conventions are described in `docs/backend/persistence.md`.

## 13. Domain Modeling Rules Summary

The following rules are mandatory:

1. Each Domain folder represents one Aggregate.
2. The `<FolderName>Entity` class is its Aggregate Root.
3. Aggregate Roots inherit from `AggregateRootBase<Guid>`.
4. Dependent Entities inherit from `EntityBase<Guid>`.
5. All changes to dependent Entities must go through their owning Aggregate Root.
6. Aggregate Roots enforce their Aggregate invariants.
7. Entities must protect their internal state.
8. Entity creation must use the established factory pattern.
9. Value Objects inherit from `ValueObjectBase`.
10. Value Objects must be immutable and enforce their own invariants.
11. Domain errors belong to the owning Aggregate.
12. Domain invariant violations are represented through `DomainException`.
13. Application workflow failures use application Result abstractions where appropriate.
14. Aggregates must not directly modify other Aggregates.
15. Cross-Aggregate use cases are coordinated by application Handlers.
16. Domain classes must not depend on infrastructure or HTTP concerns.
17. Domain Events must represent meaningful business occurrences.
18. EF Core configuration belongs to the persistence layer.

## 14. Related Documentation

| Document | Responsibility |
|---|---|
| `docs/architecture.md` | Overall Backend architecture and project boundaries |
| `docs/backend/application-flow.md` | Endpoint, Wolverine, Handler, and application execution flow |
| `docs/backend/persistence.md` | EF Core, repositories, queries, and persistence |
| `docs/backend/error-handling.md` | Result abstractions, Domain Exceptions, and HTTP error mapping |
| `docs/backend/validation.md` | FluentValidation and Domain validation boundaries |
| `docs/backend/testing.md` | Domain and integration testing conventions |

Related Skills:

- `domain-modeling`;
- `feature-implementation`;
- `ef-core-persistence`;
- `test-writing`.