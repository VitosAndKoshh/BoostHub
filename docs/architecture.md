# BoostHub Architecture

## 1. Project Overview

BoostHub is a platform that connects customers who need gaming-related services with boosters who provide those services.

The platform follows a client-server architecture with a modular monolithic Backend, separate Web and Mobile clients, and containerized infrastructure.

The Backend is the central component responsible for business logic, authentication, authorization, data persistence, and communication with clients.

The project is under active development. The Backend provides the main application foundation, while the Web and Mobile clients are being integrated with the API.

The current `dev` branch is the source of truth for the implementation described in this document.

## 2. Technology Stack

### 2.1. Backend

| Technology | Purpose |
|---|---|
| .NET 10 | Application runtime |
| ASP.NET Core Minimal APIs | HTTP API |
| C# | Backend language |
| Entity Framework Core | ORM and database access |
| PostgreSQL | Relational database |
| Wolverine | Command and Query dispatching, application pipeline |
| FluentValidation | Request validation |
| Mapster | Object mapping where appropriate |
| JWT | Authentication tokens |
| Docker | Backend containerization |

The Backend uses a modular monolithic architecture with Feature-oriented organization.

### 2.2. Frontend

| Technology | Purpose |
|---|---|
| React | UI library |
| Vite | Development server and build tooling |
| TypeScript / JavaScript | Frontend development |
| React Native Web | Shared React Native-compatible components where used |

The Web client communicates with the Backend through its HTTP API.

The Frontend is under active integration with the Backend.

### 2.3. Mobile

| Technology | Purpose |
|---|---|
| React Native | Mobile application framework |
| Expo | Development and build tooling |
| TypeScript / JavaScript | Mobile application development |
| Socket.IO Client | Client-side real-time communication |

The Mobile application is under development.

Its API integration must be aligned with the current Backend API contracts.

The presence of a client-side real-time communication library does not imply that a corresponding Socket.IO server is implemented in the Backend.

### 2.4. Infrastructure

| Technology | Purpose |
|---|---|
| Docker Compose | Local environment orchestration |
| PostgreSQL | Persistent data storage |
| Nginx | Reverse proxy |
| Docker | Container runtime |

The infrastructure is organized into separate Compose configurations for the database, Backend, migration runner, Frontend, and Nginx.

## 3. High-Level Architecture

The system consists of the following components:

```text
                    ┌──────────────────────┐
                    │      Web Client      │
                    │    React + Vite      │
                    └──────────┬───────────┘
                               │
                               │ HTTP
                               │
                    ┌──────────▼───────────┐
                    │        Nginx         │
                    │    Reverse Proxy     │
                    └──────────┬───────────┘
                               │
                    ┌──────────▼───────────┐
                    │    Backend API       │
                    │    ASP.NET Core      │
                    │    Minimal APIs      │
                    └──────────┬───────────┘
                               │
                    ┌──────────▼───────────┐
                    │   Modular Monolith   │
                    │                      │
                    │  Core.Features       │
                    │  Core.Application    │
                    │  Core.Domain         │
                    │  Adapters            │
                    └──────────┬───────────┘
                               │
                    ┌──────────▼───────────┐
                    │      PostgreSQL      │
                    └──────────────────────┘

                    ┌──────────────────────┐
                    │     Mobile Client    │
                    │   Expo + React Native│
                    └──────────┬───────────┘
                               │
                               └── HTTP API
```

The diagram represents the logical system architecture. It does not imply that every client feature is fully integrated.

## 4. Backend Architecture

### 4.1. Architectural Style

The Backend follows a modular monolithic architecture organized around Features.

Its architectural approach combines ideas from:

- Feature-oriented architecture;
- Vertical Slice Architecture;
- Clean Architecture;
- Onion Architecture;
- Hexagonal Architecture.

The implementation prioritizes clear responsibility boundaries, readable code, and cohesive Feature organization rather than strict adherence to a single architectural methodology.

The application is deployed as one Backend service. Its internal modules are separated by responsibility and project boundaries.

### 4.2. Backend Solution Structure

The main Backend structure is:

```text
backend/Monolith/
├── src/
│   ├── Core.Abstractions/
│   ├── Core.Domain/
│   ├── Core.Application/
│   ├── Core.Features/
│   ├── Adapters.Inbound.Http/
│   ├── Adapters.Outbound.Postgres/
│   ├── Adapters.Outbound.Security/
│   └── Bootstrap.Api/
│
├── Migrations/
│
├── tests/
│   ├── Domain.UnitTests/
│   └── Features.IntegrationTests/
│
├── docker/
│
└── infra/
    ├── migrator/
    └── service/
```

The exact contents of individual projects may evolve as the application develops.

### 4.3. Project Responsibilities

#### Core.Abstractions

Contains shared low-level abstractions and base types used by other Backend components.

It must not become a general-purpose location for business logic or domain-specific errors.

#### Core.Domain

Contains the domain model:

- Aggregate Roots;
- Entities;
- Value Objects;
- Domain business rules;
- Domain errors;
- Domain-specific behavior.

The Domain layer contains business rules independently of HTTP, EF Core, and infrastructure implementation details.

#### Core.Application

Contains application-level abstractions and ports required by the application.

Examples include:

- Repository abstractions;
- Query-related abstractions where appropriate;
- Unit of Work abstraction;
- Security and application service contracts.

It defines required capabilities without depending on their infrastructure implementations.

#### Core.Features

Contains application use cases organized by Feature.

A Feature typically contains:

- Endpoint;
- Handler;
- Command or Query;
- Optional Validator;
- Optional Mapper;
- Optional Request / Response;
- Optional Projection.

Features coordinate application operations and interact with Domain objects and application abstractions.

#### Adapters.Inbound.Http

Contains HTTP-related infrastructure and abstractions used by the API layer.

It provides HTTP-specific functionality without owning business use-case logic.

#### Adapters.Outbound.Postgres

Contains PostgreSQL and EF Core integration:

- `DbContext`;
- Entity Configurations;
- Repository implementations;
- Query implementations;
- Persistence-related infrastructure.

Domain Entities are mapped directly by EF Core. A separate persistence Entity model is not used.

#### Adapters.Outbound.Security

Contains security infrastructure implementations, including JWT-related functionality and password hashing.

#### Bootstrap.Api

The application entry point.

Responsible for:

- Dependency registration;
- Application startup;
- Middleware configuration;
- Endpoint registration;
- Wolverine configuration;
- Application host configuration.

#### Migrations

Contains EF Core migrations and the design-time infrastructure required to generate them.

Database migrations are executed through the separate migrator application rather than automatically by the API during startup.

### 4.4. Dependency Boundaries

The Backend uses project references to separate application responsibilities from infrastructure implementations.

The main architectural relationships are:

- `Core.Domain` does not depend on infrastructure projects.
- `Core.Application` defines application-level abstractions.
- `Core.Features` contains use cases and depends on Domain and application abstractions.
- `Adapters.Outbound.Postgres` implements persistence abstractions and Feature-owned query contracts.
- `Adapters.Outbound.Security` implements security-related abstractions.
- `Bootstrap.Api` composes the application and its infrastructure.

There are intentional project references between `Core.Features` and adapter projects for the current HTTP Endpoint and Query/Projection organization.

These are established implementation decisions and must not be silently replaced with a different dependency structure.

## 5. Feature-Oriented Application Flow

The Backend uses Wolverine to dispatch Commands and Queries.

The general request flow is:

```text
HTTP Request
     |
     v
Endpoint
     |
     v
Wolverine
     |
     v
Validation Pipeline
     |
     v
Handler
     |
     +------> Domain
     |
     +------> Repositories
     |
     +------> Queries
     |
     +------> Application Services
     |
     v
Result
     |
     v
HTTP Response
```

The Endpoint is responsible for HTTP concerns and dispatching the corresponding Command or Query.

The Handler coordinates one application use case.

Wolverine provides message dispatching and application pipeline behavior, including automatic validation and successful Command persistence handling.

Handlers must not directly invoke other Handlers to coordinate application flows.

Detailed request processing and application pipeline behavior are documented in `docs/backend/application-flow.md`.

## 6. Domain Model

### 6.1. Aggregate Organization

The Domain is organized around Aggregates.

Each Domain folder represents an Aggregate.

The Entity named according to the folder convention, `<FolderName>Entity`, is its Aggregate Root.

Aggregate Roots inherit from:

```csharp
AggregateRootBase<Guid>
```

Dependent Entities inherit from:

```csharp
EntityBase<Guid>
```

Changes to dependent Entities must be performed through their owning Aggregate Root.

The Aggregate Root is responsible for preserving the invariants of its Aggregate.

### 6.2. Domain Objects

The Domain Model consists of:

- Aggregate Roots;
- Dependent Entities;
- Value Objects;
- Domain Errors;
- Domain behavior and invariants.

Entities encapsulate their state and expose explicit methods for valid state transitions.

Value Objects represent immutable domain concepts and are compared by their values.

Domain Errors are organized according to their owning Aggregate.

Detailed modeling conventions are documented in `docs/backend/domain-modeling.md`.

### 6.3. Aggregate Boundaries

Each Aggregate is responsible for maintaining its own invariants.

Operations involving multiple Aggregates are coordinated by the application layer.

One Aggregate must not directly modify another Aggregate's internal state.

The application layer coordinates the operation while respecting the boundaries of each Aggregate.

## 7. Persistence Architecture

### 7.1. Database

PostgreSQL is the primary relational database.

Entity Framework Core is used for:

- Entity mapping;
- Database access;
- Change tracking;
- Repository implementations;
- Query execution;
- Database migrations.

Domain Entities are mapped directly to database tables through EF Core configurations.

### 7.2. Repositories and Queries

The persistence layer separates write and read responsibilities.

Repositories provide persistence operations for domain objects.

Queries provide read-oriented access to data and can return projections optimized for individual use cases.

Feature-specific Query and Projection contracts are defined within the application Feature organization and implemented by the PostgreSQL adapter.

### 7.3. Unit of Work and Persistence Pipeline

The application uses a Unit of Work abstraction for persistence coordination.

Wolverine is configured with a successful Command persistence policy that adds a save operation to the Command processing pipeline.

Handlers should not manually call `SaveChangesAsync` for ordinary Command operations.

Persistence behavior must follow the configured Wolverine pipeline and the established application abstractions.

Explicit transaction behavior must be implemented according to the actual transaction configuration and requirements of a particular use case.

### 7.4. Database Migrations

Migrations are maintained in the separate `Migrations` project.

A standalone migrator container executes database migrations.

The API does not automatically apply migrations during startup.

Database migration operations are part of the infrastructure workflow.

Detailed persistence conventions are documented in `docs/backend/persistence.md`.

## 8. Authentication and Authorization

The current Backend uses JWT-based authentication and its own security infrastructure.

Authentication identifies the user through a validated JWT.

JWT claims include the user subject and role information.

Authorization is enforced through ASP.NET Core authorization policies and project-specific authorization logic.

Role information is also checked through the application's persistence layer where required by the authorization implementation.

Password hashing is handled by the Backend security infrastructure.

Keycloak is a possible future authentication provider and is not part of the current implemented authentication flow.

Do not describe Keycloak integration as implemented.

## 9. API Architecture

The Backend exposes an HTTP API through ASP.NET Core Minimal APIs.

Controllers are not used.

Endpoints are organized alongside their corresponding Features.

The API uses versioned routes following the convention:

```text
/api/v1/...
```

Endpoints handle HTTP concerns, dispatch Commands or Queries, and translate application results into HTTP responses.

The Endpoint layer must remain thin and must not contain business use-case logic.

Authentication and authorization requirements are declared through the ASP.NET Core authorization system.

Detailed Endpoint conventions are defined in the `api-endpoint` Skill.

## 10. Error Handling and Validation

The Backend separates validation, application failures, and domain invariant violations.

### 10.1. Validation

FluentValidation is used for request and Command/Query validation.

Validators are integrated into the Wolverine pipeline.

Validation is responsible for checking input requirements before the corresponding Handler executes.

### 10.2. Application Errors

Expected application failures are represented through the application's Result abstractions.

Handlers return results that can be translated into appropriate HTTP responses.

### 10.3. Domain Exceptions

Domain invariant violations are represented through domain-specific exceptions.

Domain exceptions are handled by the global exception-handling infrastructure.

Detailed error handling and validation rules are documented in:

- `docs/backend/error-handling.md`;
- `docs/backend/validation.md`.

## 11. Testing Architecture

The Backend has two primary automated testing projects.

### 11.1. Domain.UnitTests

Contains unit tests for Domain components.

Tests focus on:

- Entity factories;
- Aggregate behavior;
- Value Object creation and behavior;
- Domain invariants;
- Expected domain failures.

### 11.2. Features.IntegrationTests

Contains integration tests for application Features.

The integration testing infrastructure uses:

- xUnit;
- Testcontainers;
- PostgreSQL;
- WebApplicationFactory;
- Respawn;
- Real application dependency registration and middleware.

Integration tests exercise the actual HTTP pipeline and database behavior.

Authenticated test clients use JWT tokens generated through the application's JWT provider.

Tests should verify both HTTP responses and resulting database state where applicable.

The test organization mirrors the Feature structure:

```text
Features.IntegrationTests/
└── FeatureName/
    └── UseCaseName/
        └── Tests.cs
```

Detailed testing infrastructure and conventions are documented in `docs/backend/testing.md`.

## 12. Frontend Architecture

The Web client is implemented using React and Vite.

It communicates with the Backend through HTTP requests.

The Frontend has its own application and infrastructure configuration.

Nginx acts as the reverse proxy:

- `/api/` requests are forwarded to the Backend;
- Other requests are forwarded to the Frontend.

The Frontend is partially integrated with the Backend and remains under active development.

Do not assume that all Backend Features are already available through the Web UI.

## 13. Mobile Architecture

The Mobile client is implemented using Expo and React Native.

It contains its own screens, components, and API client.

The Mobile application is under development and its API integration must be aligned with the current Backend API.

The use of `socket.io-client` in the Mobile application does not imply that a Socket.IO server is implemented in the Backend.

Do not assume that all Mobile API routes correspond to currently implemented Backend endpoints.

## 14. Infrastructure Architecture

### 14.1. Infrastructure Components

The local infrastructure is divided into separate Docker Compose configurations.

The main components are:

- PostgreSQL;
- Backend API;
- Database migrator;
- Frontend;
- Nginx reverse proxy.

The Compose configurations are located at:

```text
infra/database/docker-compose.yml

backend/Monolith/infra/migrator/docker-compose.yml

backend/Monolith/infra/service/docker-compose.yml

frontend/infra/docker-compose.yml

infra/nginx/docker-compose.yml
```

### 14.2. Networking

The services use the `boost-hub` Docker network.

Nginx provides the HTTP entry point and routes requests to the corresponding application service.

The current Nginx configuration listens on HTTP port 80.

TLS termination is not part of the current configuration.

### 14.3. Startup Order

The recommended startup order is:

1. PostgreSQL;
2. Backend API;
3. Frontend;
4. Nginx.

Database migrations must be executed separately through the migrator container when required.

Operational commands and environment setup are documented in the relevant files under `docs/commands/`.

## 15. Business Domain Overview

The platform's primary business flow connects customers with boosters.

The main business concepts include:

- User;
- Account;
- Customer;
- Booster;
- Booster Application;
- Game;
- Game Account;
- Boost Request;
- Offer;
- Order;
- Order Confirmation;
- Order Dispute;
- Rating;
- Wallet;
- Payment;
- Payout.

### 15.1. Registration

User registration creates the associated User, Account, Customer, and Wallet records.

### 15.2. Booster Creation

Creating a Booster profile also creates an initial Booster Application.

Both operations are performed within one transaction.

The current Booster Application is global and is not associated with an individual Game.

Game-specific Booster Applications are a possible future extension and must not be treated as implemented functionality.

### 15.3. Boost Request and Offers

Customers create Boost Requests describing the service they need.

Boosters can submit Offers for available requests.

Customers can accept or reject Offers.

### 15.4. Orders

An accepted Offer results in an Order.

Orders represent the execution of the agreed service.

The platform also includes order confirmation and dispute-related functionality.

### 15.5. Wallet, Payments, and Payouts

The Domain contains Wallet, Payment, and Payout concepts.

The currently implemented Wallet functionality includes retrieving the current user's balance.

A complete payment processing and payout lifecycle must not be assumed to exist merely because corresponding Domain Entities are present.

## 16. Current Implementation Status

BoostHub is under active development.

The Backend provides the main architectural foundation and implements a substantial portion of the application's business functionality.

The current development focus includes:

- Fixing existing defects;
- Improving business logic;
- Refining Domain Model behavior;
- Adjusting API contracts;
- Improving test coverage;
- Completing client integrations;
- Stabilizing the application before production-oriented development.

The Web client is partially integrated with the Backend.

The Mobile client is under development and requires further API integration.

Docker infrastructure for the current local environment is integrated.

The project does not currently have a fully implemented payment and payout lifecycle.

Do not treat planned functionality, architectural proposals, or partially implemented client features as completed functionality.

## 17. Related Documentation

The following documents provide detailed information about individual Backend concerns:

| Document | Responsibility |
|---|---|
| `docs/backend/application-flow.md` | Request processing and Wolverine pipeline |
| `docs/backend/domain-modeling.md` | Domain Model and Aggregate conventions |
| `docs/backend/persistence.md` | EF Core and persistence |
| `docs/backend/error-handling.md` | Application and Domain error handling |
| `docs/backend/validation.md` | Validation rules |
| `docs/backend/testing.md` | Testing infrastructure and conventions |

Agent implementation procedures are defined in the corresponding Skills under `.agents/skills/`.

Global agent instructions are defined in the root `AGENTS.md`.