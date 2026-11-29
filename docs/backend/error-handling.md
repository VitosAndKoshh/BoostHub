# Error Handling

## 1. General Approach

Error handling in BoostHub is distributed across the Domain, Application, and HTTP layers.

Each layer is responsible for its own types of errors:

- **Domain** — business errors and violations of domain invariants.
- **Application** — use case execution errors returned through Result.
- **HTTP** — converting Application Results and exceptions into HTTP responses.

The main goal of this approach is to separate business logic from HTTP-specific concerns and provide a consistent error response format.

## 2. Domain Errors

### 2.1. DomainException

The Domain layer uses `DomainException` to report violations of business rules.

It is thrown directly by Domain Entities and Value Objects when an operation violates domain invariants.

For example:
- Attempting an invalid Entity state transition.
- Creating a Value Object with invalid values.
- Violating business constraints during a domain operation.

`DomainException` contains the corresponding Domain Error.

### 2.2. Domain Error

Domain Errors are defined in `Core.Domain`.

Each error contains:
- `Code` — a unique error code.
- `Message` — an error description.
- `Type` — an error type used to determine the HTTP status code.

`ErrorType` defines the error category, while the `ToStatusCode` method converts it into the corresponding HTTP status code.

Domain Errors are independent of HTTP and must not contain HTTP-specific logic.

## 3. Application Errors

### 3.1. Result Pattern

The Result Pattern is used to return errors from Application Handlers.

The main types are:
- `ResultBase` — a result without a value.
- `ResultBase<T>` — a result containing a value.

A Result contains information about whether an operation succeeded and the corresponding error if the operation failed.

Handlers should return a Result for expected use case execution errors instead of using exceptions as a regular control flow mechanism.

### 3.2. Application Errors

Application Errors are created according to the requirements of a specific use case.

They may represent situations where an operation cannot be performed due to the system state or business context, for example:
- The requested resource was not found.
- The user is not allowed to perform an operation on a specific resource.
- The operation cannot be performed due to the current state of related data.

These errors are returned through `ResultBase` or `ResultBase<T>`.

## 4. HTTP Error Handling

### 4.1. ResultExtensions

`ResultExtensions` are used at the Endpoint level to convert Application Results into HTTP responses.

They are responsible for:
- Determining the HTTP status code.
- Creating an `ErrorResponse`.
- Returning a successful response when the operation succeeds.

This ensures that Handlers do not need to know about HTTP status codes or HTTP response formats.

### 4.2. ExceptionHandlingMiddleware

`ExceptionHandlingMiddleware` is the centralized mechanism for handling exceptions that occur while processing HTTP requests.

The middleware handles the following exception types:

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

## 6. Error Handling Flow

The general error handling flow depends on where the error occurs.

### Application Result

1. The Endpoint dispatches a Command or Query to Wolverine.
2. The Handler executes the use case.
3. If an expected error occurs, the Handler returns the corresponding Result.
4. The Endpoint uses `ResultExtensions` to create the HTTP response.

### DomainException or ValidationException

1. The corresponding exception occurs during request processing.
2. The exception is passed to `ExceptionHandlingMiddleware`.
3. The middleware determines the error type and corresponding HTTP status code.
4. The middleware creates a JSON response.

### JWT Authentication Error

1. ASP.NET Core performs JWT authentication.
2. `JwtBearerEvents` handles the error.
3. The corresponding HTTP 401 response is returned without involving `ExceptionHandlingMiddleware`.