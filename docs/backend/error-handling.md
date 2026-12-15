# Error Handling

## 1. General Rules

Error handling in BoostHub is distributed across the Domain, Features, and HTTP layers.

Each layer has its own responsibilities:

- **Domain** — defines domain errors and enforces business invariants.
- **Features** — executes use cases and returns expected failures through `ResultBase`.
- **HTTP** — converts Results and exceptions into HTTP responses.

The same `Error` and `ErrorCode` abstractions are used across Domain and Features. There is no separate Application Error type.

### General Requirements

- Keep business rules independent of HTTP-specific concerns.
- Use predefined errors instead of creating duplicate error definitions.
- Do not use exceptions as a regular control flow mechanism.
- Do not introduce new error-handling abstractions without an explicit requirement.
- Preserve the distinction between expected failures and unexpected exceptions.

## 2. Domain Errors

### 2.1. Error Definitions

`ErrorCode` is a shared primitive defined in `Core.Abstractions`.

`Error` and `ErrorType` are defined in `Core.Domain`.

Concrete Domain Errors are defined in `Core.Domain` alongside their owning Aggregate Root.

Each Aggregate Root groups its error definitions into two classes:

- `*Codes` — contains `ErrorCode` instances identifying errors.
- `*Errors` — contains corresponding `Error` instances.

Errors related to dependent entities are grouped within the owning Aggregate Root's error definitions. Do not create separate error definition classes for dependent entities unless explicitly required.

Example:

```text
Core.Domain/
└── Account/
    ├── AccountEntity.cs
    ├── AccountCodes.cs
    ├── AccountErrors.cs
    ├── Identity/
    └── GamePlatformAccount/
```

`AccountCodes` contains the error codes belonging to the Account aggregate.

`AccountErrors` contains the corresponding error definitions.

### 2.2. Error Structure

Each `Error` contains:

- `Code` — an `ErrorCode` identifying the error.
- `Message` — a human-readable description.
- `Type` — an `ErrorType` describing the error category.

Error codes must be stable, unique, and independent of HTTP status codes.

Use the established naming convention from existing Domain error definitions. Do not introduce alternative code formats.

Error messages must describe the actual problem and must not contain HTTP-specific information.

### 2.3. ErrorType

`ErrorType` defines the semantic category of an error.

The currently used categories include:

- `Validation` — invalid input or violation of a validation-related domain rule.
- `Conflict` — an operation conflicts with the current domain state or an existing resource.
- `NotFound` — a required resource does not exist.

Use the category that reflects the actual reason for failure.

Do not treat `ErrorType` as an HTTP status code. HTTP status mapping belongs to the HTTP layer.

### 2.4. DomainException

`DomainException` is used by the Domain Model to report violations of business rules and domain invariants.

Domain Entities and Value Objects throw `DomainException` with the corresponding predefined Domain Error when an operation violates a domain rule.

Examples:

- Attempting an invalid Entity state transition.
- Creating a Value Object with invalid values.
- Adding a duplicate dependent entity to an Aggregate Root.
- Performing an operation that violates an aggregate invariant.

Requirements:

- Use an existing Domain Error whenever one describes the violation.
- If a new domain rule introduces a new failure condition, define the corresponding code in `*Codes` and error in `*Errors`.
- Do not create HTTP responses or use HTTP status codes in Domain.
- Do not return `ResultBase` from Domain Entities or Value Objects.
- Do not use generic exceptions to report domain rule violations.

## 3. Feature Error Handling

### 3.1. Result Pattern

Features use the Result Pattern to represent expected use case outcomes.

The main types are:

- `ResultBase` — a result without a value.
- `ResultBase<T>` — a result containing a value.

A Result represents whether an operation succeeded and contains an error when the operation fails.

Handlers must return a Result for expected use case failures instead of using exceptions as regular control flow.

### 3.2. Using Errors in Features

Features use the same `Error` definitions as the Domain layer.

There is no separate Application Error class or independent Application error code registry.

A Handler may return an existing Domain Error when a use case cannot be completed.

Examples:

- A required resource was not found.
- The current user does not own the requested resource.
- The operation is not allowed in the current use case context.
- Required related data is missing.

When handling a failure:

- Reuse an existing error if it accurately describes the failure.
- Do not create a duplicate error solely because the failure occurs in a Feature.
- Do not throw `DomainException` from a Handler to represent an expected use case failure.
- Return the appropriate `ResultBase` or `ResultBase<T>` failure.
- Do not introduce HTTP-specific errors or status codes into Feature code.

### 3.3. Choosing the Correct Layer

The location of a check depends on the responsibility of the rule.

**Domain validation**

A rule that protects an Entity, Value Object, or Aggregate Root invariant belongs to Domain.

When violated, the Domain Model throws `DomainException` with the corresponding Domain Error.

**Use case validation**

A condition that determines whether a use case can proceed belongs to the Feature.

When violated, the Handler returns a failed Result with the appropriate existing Error.

Do not move domain invariants into Handlers merely to return a Result.

Do not move use case-specific checks into Domain when they are not domain invariants.

## 4. HTTP Error Handling

### 4.1. ResultExtensions

`ResultExtensions` are used by Endpoints to convert Results into HTTP responses.

They are responsible for:

- Determining the HTTP status code for a failed Result.
- Creating an `ErrorResponse`.
- Returning the appropriate successful response when the operation succeeds.

Handlers must not depend on HTTP status codes, HTTP response types, or HTTP-specific contracts.

The HTTP layer maps errors according to their `ErrorType` using the existing mapping implementation.

### 4.2. ExceptionHandlingMiddleware

`ExceptionHandlingMiddleware` is the centralized mechanism for handling exceptions that occur during HTTP request processing.

It handles the following exception types:

| Exception | HTTP Status Code | Handling |
|---|---|---|
| `DomainException` | Determined by `Error.ToStatusCode()` | Returns the Domain Error |
| `FluentValidation.ValidationException` | 400 Bad Request | Returns validation error details |
| Other exceptions | 500 Internal Server Error | Returns generic or debug information |

#### DomainException

When handling a `DomainException`, the middleware:

- Retrieves the Domain Error from the exception.
- Determines the HTTP status code using `Error.ToStatusCode()`.
- Creates a response containing `Code`, `Message`, and one item in `Errors`.

#### ValidationException

When handling a `ValidationException`, the middleware:

- Sets the HTTP status code to 400.
- Creates error details containing property names and corresponding messages.

#### Other Exceptions

Unexpected exceptions result in HTTP 500.

- In `DEBUG`, the response contains `exception.Message`.
- In `RELEASE`, a generic message is returned without exposing internal system details.

Unexpected exceptions are logged at the `Error` level, while Domain and Validation errors are logged at the `Warning` level.

If the HTTP response has already started, the middleware rethrows the exception instead of attempting to create a new response.

All middleware responses are returned in JSON format.

## 5. Authentication Errors

JWT authentication errors are handled directly through `JwtBearerEvents`, rather than through `ExceptionHandlingMiddleware`.

This is because JWT authentication is performed within a separate ASP.NET Core authentication pipeline.

The following responses are currently defined:

| Situation | HTTP Status Code | Response |
|---|---|---|
| Expired Access Token | 401 Unauthorized | `{ "message": "Access token expired", "code": "token-expired" }` |
| Authentication Challenge | 401 Unauthorized | `{ "message": "Unauthorized", "code": "unauthorized" }` |

These responses use a separate format and do not go through the standard `ErrorResponse` handling.

Do not move JWT authentication error handling into `ExceptionHandlingMiddleware` or the Domain error definitions.

## 6. Error Handling Flow

The error handling flow depends on where the failure occurs.

### 6.1. Feature Result

1. The Endpoint dispatches a Command or Query to Wolverine.
2. The Handler executes the use case.
3. If an expected failure occurs, the Handler returns a failed Result containing the corresponding Error.
4. The Endpoint uses `ResultExtensions` to create the HTTP response.

### 6.2. DomainException

1. A Domain operation violates a business rule or invariant.
2. The Domain Model throws `DomainException` with the corresponding Domain Error.
3. The exception propagates through the request processing pipeline.
4. `ExceptionHandlingMiddleware` catches the exception.
5. The middleware determines the HTTP status code using `Error.ToStatusCode()`.
6. The middleware creates a JSON error response.

### 6.3. ValidationException

1. FluentValidation detects invalid request or Command data.
2. A `ValidationException` is thrown.
3. `ExceptionHandlingMiddleware` catches the exception.
4. The middleware returns HTTP 400 with validation details.

### 6.4. JWT Authentication Error

1. ASP.NET Core performs JWT authentication.
2. `JwtBearerEvents` handles the authentication error.
3. The corresponding HTTP 401 response is returned without involving `ExceptionHandlingMiddleware`.