# Validation

## 1. General Approach

BoostHub uses two levels of data validation:

- **Application validation** — validates incoming Commands and Queries before executing the corresponding operation.
- **Domain validation** — enforces business invariants within Domain Entities and Value Objects.

These levels serve different purposes and do not replace each other.

Application validation checks whether the input data is valid for a specific use case. Domain validation ensures that domain objects cannot enter an invalid state, regardless of where the data originates.

## 2. Application Validation

### 2.1. FluentValidation

FluentValidation is used to validate Commands and Queries.

Validators are located directly within their respective Features, alongside the Command or Query they validate.

Each Command or Query may have its own Validator if input validation is required. Creating a Validator when no validation is needed is optional.

### 2.2. Wolverine Integration

FluentValidation is integrated into the Wolverine pipeline through middleware.

When processing a Command or Query, Wolverine automatically executes the corresponding Validator if one is registered.

Therefore, the Handler receives already validated input data and must not execute FluentValidation manually.

If validation fails, FluentValidation throws a `ValidationException`, and the corresponding Handler is not executed.

### 2.3. What Is Validated

Application validators may check:

- Presence of required values.
- Input data formats.
- Minimum and maximum lengths.
- Allowed values.
- Other constraints required by a specific use case.

The set of validations is determined by the requirements of each use case.

## 3. Domain Validation

### 3.1. Domain Invariants

Business invariants are enforced within Domain Entities and Value Objects.

These validations ensure that a domain object always remains in a valid state.

Domain constraints must not depend on whether the data has passed Application validation. The domain must enforce its own integrity independently.

### 3.2. Validation During Creation

Domain Entities and Value Objects are created through static factory methods named `Create`.

Relevant business invariants are validated during creation.

If the provided values violate domain constraints, a `DomainException` is thrown with the corresponding Domain Error.

### 3.3. Validation During State Changes

All Entity state changes must be performed through its internal behavior methods.

These methods are responsible for validating domain rules before changing the object's state.

External code must not bypass these validations by directly modifying Entity properties.

## 4. Separation of Responsibilities

Application validation and Domain validation should not duplicate each other unnecessarily.

| Application Validation | Domain Validation |
|---|---|
| Validates incoming Commands and Queries | Validates domain objects |
| Implemented using FluentValidation | Implemented within Entities and Value Objects |
| Executed through the Wolverine pipeline | Executed during object creation or state changes |
| Throws `ValidationException` | Throws `DomainException` |

Application validation is responsible for the correctness of input data for a specific use case, while Domain validation ensures business invariants are maintained regardless of the data source.

## 5. HTTP Error Handling

Application validation and Domain validation errors are handled through different paths at the HTTP level.

- `ValidationException`, thrown by FluentValidation, is handled by `ExceptionHandlingMiddleware` and converted into HTTP 400 Bad Request.
- `DomainException` is also handled by `ExceptionHandlingMiddleware`, but the HTTP status code is determined by the corresponding Domain Error type.

For Application validation, the response includes error details, including the names of properties that failed validation.

Detailed rules for HTTP error responses are described in `error-handling.md`.