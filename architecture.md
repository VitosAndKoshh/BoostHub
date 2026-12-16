# BoostHub Architecture

## 1. Overview

BoostHub is a project consisting of four main parts:

- **Backend** — a .NET 10 modular monolith, and database migrator.
- **Frontend** — a web application built with React.
- **Mobile** — a mobile application planned to be built with React Native.
- **Infrastructure** — Docker-based infrastructure, Nginx reverse proxy, Postgres database.

Each part has its own responsibilities and is organized separately within the repository.

This document describes the current architecture and implementation status of each part. Planned functionality is explicitly distinguished from what is currently implemented.

## 2. Repository Structure

The repository is organized into the following main directories:

```text
BoostHub/
├── backend/
│   └── Monolith/
│       ├── src/
│       ├── tests/
│       ├── docker/
│       └── infra/
│
├── frontend/
│   ├── docker/
│   ├── infra/
│   └── app/
│
├── mobile/
│
└── infra/
```

| Directory | Responsibility |
|---|---|
| `backend/Monolith/src/` | Backend application projects |
| `backend/Monolith/tests/` | Backend test projects |
| `backend/Monolith/docker/` | Backend Docker configuration |
| `backend/Monolith/infra/` | Backend infrastructure configuration |
| `frontend/` | React web application and its infrastructure configuration |
| `mobile/` | React Native mobile application; currently empty |
| `infra/` | Shared infrastructure configuration, including Nginx |

## 3. Backend

The Backend is built as a **.NET 10 modular monolith**.

It is organized around separation of responsibilities between Domain, Application, Features, Adapters, and Bootstrap.

Key architectural characteristics:

- Feature-oriented organization — functionality is organized into separate Features.
- Domain Model — business entities and Value Objects are located in `Core.Domain`.
- Wolverine — internal dispatching of Commands and Queries between Endpoints and Handlers.
- Entity Framework Core — interaction with PostgreSQL.
- Repository — abstraction for data modification operations.
- Queries — separate queries for retrieving data and creating Projections.
- Minimal APIs — HTTP API implementation without Controllers.
- Dependency Injection — component registration through DI extensions in each project.

The Backend architecture is not a strict implementation of Clean Architecture. It contains intentional project dependency compromises required by the current organization of Features and Persistence.

### 3.1. Solution Structure

The Backend Solution consists of the following projects:

| Project | Responsibility |
|---|---|
| `Core.Abstractions` | Primitives, base templates, and common abstractions |
| `Core.Domain` | Domain model, Entities, Value Objects, business rules, and Domain Errors |
| `Core.Application` | Application layer, ports, services, and common contracts |
| `Core.Features` | Business functionality organized into Features |
| `Adapters.Inbound.Http` | HTTP API, Middleware, authorization, and HTTP contracts |
| `Adapters.Outbound.Postgres` | PostgreSQL, EF Core, Queries, and Repository implementations |
| `Adapters.Outbound.Security` | JWT and password hashing |
| `Bootstrap.Api` | Composition Root and application startup |
| `Migrations` | EF Core migrations and Design-time DbContext Factory |

#### 3.1.1. Core.Abstractions

Contains common primitives, base templates, and abstractions used by other parts of the system.

Main components:

- `AggregateRoot` and `IAggregateRoot`;
- `ErrorCode`;
- `ResultBase` and `ResultBase<T>`;
- `IDomainEvent` and `IIntegrationEvent`;
- common security-related constants.

This project must not depend on other Solution projects.

Domain errors and their concrete definitions are located in `Core.Domain`, not in this project.

#### 3.1.2. Core.Domain

Contains the domain model and business rules.

Main components:

- Entities;
- Value Objects;
- Domain Errors;
- DomainException;
- `Error` and `ErrorType`;
- base Entity and AggregateRoot classes.

The domain model is responsible for maintaining its own integrity. Domain objects are created and modified through designated factories and behavior methods, rather than by changing their properties externally.

**Current Aggregate Roots status:** although `AggregateRootBase` and `IAggregateRoot` exist in the project, the model is not yet fully separated into aggregates and Aggregate Roots. `AggregateRootBase` is currently functionally equivalent to `EntityBase`.

#### 3.1.3. Core.Application

Contains application-level abstractions and components required for interaction between Features and other parts of the system.

Main components:

- Persistence Ports;
- Repository interfaces;
- `IUnitOfWork`;
- Security Ports;
- `PaginationOptions`;
- `PagedResult<T>`;
- Application Dependency Injection extensions.

This project must not depend on concrete external infrastructure implementations.

#### 3.1.4. Core.Features

Contains the main system functionality.

Each Feature is organized in a separate directory and contains the components required to implement a specific use case.

Depending on its requirements, a Feature may contain:

- Endpoint;
- Command or Query;
- Handler;
- Validator;
- Projection;
- Mapper;
- Request / Response;
- other components required by the specific use case.

Not all components are mandatory for every Feature.

Wolverine is used to dispatch Commands and Queries to their corresponding Handlers.

The project also contains shared Feature Services, such as `BoosterService` and `CurrentUserService`.

**Important dependency constraint:** `Core.Features` references `Adapters.Inbound.Http`. This is an intentional compromise that allows Endpoints to use HTTP abstractions and contracts directly. The use of HTTP adapter types is restricted to Endpoint classes. Other Feature components must not use HTTP types.

#### 3.1.5. Adapters.Inbound.Http

Responsible for interaction between the system and HTTP clients.

Contains:

- Minimal API abstractions;
- `IEndpoint`;
- HTTP contracts;
- Authorization infrastructure;
- Middleware;
- HTTP extensions;
- Swagger/OpenAPI configuration;
- CORS configuration;
- API route version configuration.

Endpoints are implemented directly inside their respective Features, while the HTTP adapter provides shared abstractions and infrastructure.

The `IUserContext` implementation, `HttpUserContext`, is also located in this project.

#### 3.1.6. Adapters.Outbound.Postgres

Responsible for accessing PostgreSQL through Entity Framework Core.

Contains:

- `AppDbContext`;
- Entity Configurations;
- Repository implementations;
- Queries implementations;
- Unit of Work;
- Database Seeders;
- PostgreSQL Dependency Injection extensions.

**Important dependency constraint:** this project references `Core.Features` because the `IQueries` interfaces and corresponding Projections belong to their respective Features.

A Feature owns the query contract and the data shape it requires, while the Persistence Adapter is responsible for implementing data retrieval.

#### 3.1.7. Adapters.Outbound.Security

Contains implementations of security-related abstractions:

- `JwtProvider`;
- `PasswordHasher`;
- Access Token configuration;
- Security Dependency Injection extensions.

Implements the corresponding ports declared in the Application layer.

#### 3.1.8. Bootstrap.Api

Serves as the application's Composition Root.

Responsible for:

- creating the WebApplication Builder;
- invoking Dependency Injection extensions;
- configuring the application;
- building the WebApplication;
- starting the application.

This is where all required dependencies and adapters are assembled.

#### 3.1.9. Migrations

A separate project for storing EF Core migrations.

Contains:

- Database migrations;
- Model Snapshot;
- `AppDbContextFactory`;
- configuration for Design-time DbContext operations.

Migrations are created and applied manually. There is no automatic migration execution during API startup.

### 3.2. Dependency Graph

Current Backend project dependencies:

```text
Core.Abstractions
       ↑
       |
Core.Domain
       ↑
       |
Core.Application
       ↑
       |
Core.Features ───────────────→ Adapters.Inbound.Http
       ↑                              ↑
       |                              |
Adapters.Outbound.Postgres            |
       ↑                              |
       |                              |
Migrations                     Bootstrap.Api
                                      ↑
                       ┌──────────────┼──────────────┐
                       |              |              |
                 Adapters.Http   Adapters.Postgres  Adapters.Security
```

Complete list of Project References:

| Project | Dependencies |
|---|---|
| `Core.Abstractions` | — |
| `Core.Domain` | `Core.Abstractions` |
| `Core.Application` | `Core.Abstractions`, `Core.Domain` |
| `Core.Features` | `Adapters.Inbound.Http`, `Core.Application`, `Core.Domain` |
| `Adapters.Inbound.Http` | `Core.Application` |
| `Adapters.Outbound.Postgres` | `Core.Application`, `Core.Domain`, `Core.Features` |
| `Adapters.Outbound.Security` | `Core.Application` |
| `Bootstrap.Api` | HTTP, Postgres, and Security adapters, `Core.Application`, `Core.Features` |
| `Migrations` | `Adapters.Outbound.Postgres` |

#### 3.2.1. Architectural Compromises

The current architecture contains two non-typical dependencies:

1. `Core.Features` → `Adapters.Inbound.Http`.
2. `Adapters.Outbound.Postgres` → `Core.Features`.

These are intentional decisions within the current architecture.

**Core.Features → Adapters.Inbound.Http**

Features use HTTP abstractions exclusively inside Endpoint classes. Handlers, Commands, Queries, Validators, Projections, and other components must not depend on the HTTP adapter.

If other components require HTTP-related functionality, it must be represented by an appropriate port in `Core.Application`.

**Adapters.Outbound.Postgres → Core.Features**

The `IQueries` interfaces and Projections are located in their respective Features. This keeps the data retrieval contract and the Projection shape close to the functionality they belong to.

The Postgres Adapter implements these contracts.

These dependencies must not be treated as accidental violations or changed independently during regular development.

### 3.3. Application Flow

The main HTTP request processing flow:

```text
HTTP Request
     |
     v
Endpoint
     |
     v
Command / Query
     |
     v
Wolverine
     |
     v
Handler
     |
     ├── Domain Entities
     ├── Application Services
     ├── Repository
     ├── IQueries
     └── IUnitOfWork
     |
     v
Result / Projection / PagedResult
     |
     v
Endpoint
     |
     v
HTTP Response
```

The Endpoint is responsible for accepting the HTTP request, creating a Command or Query, and dispatching it through Wolverine.

Wolverine resolves the corresponding Handler and executes it.

The Handler implements the use case by interacting with the domain model, services, and Persistence abstractions.

Queries are used to retrieve data, while Repositories are used to modify state.

The Endpoint converts the execution result into the appropriate HTTP response.

Detailed Application Flow rules are described in `docs/backend/application-flow.md`.

### 3.4. Dependency Injection

Each project is responsible for registering its own components through Dependency Injection extensions.

`Bootstrap.Api` invokes these extensions and assembles the application's dependencies.

The main registration entry point:

```csharp
services
    .AddFeatureServices(featuresAssembly)
    .AddApplication(featuresAssembly)
    .AddSecurity(configuration)
    .AddPostgres(configuration)
    .AddApi(configuration, featuresAssembly);
```

Some components are registered automatically through Reflection:

- Feature Services;
- Queries;
- Repositories.

Naming conventions based on class and interface suffixes are used for these registrations.

The main components are registered with a Scoped lifetime.

Specific registration rules and DI extension responsibilities are defined by the respective projects.

### 3.5. API and Security

#### 3.5.1. API

The Backend uses ASP.NET Core Minimal APIs.

Controllers are not used.

Each Endpoint implements `IEndpoint` and is located in its corresponding Feature.

Current route format:

```text
/api/v1/...
```

`v1` is a regular route segment. A separate API versioning mechanism is not currently used.

All Endpoints have OpenAPI metadata. Swagger UI is generated based on Minimal API metadata.

Using OpenAPI JSON as a separate contract for the Frontend is planned but has not yet been implemented.

#### 3.5.2. Authentication

JWT Bearer is used for authentication.

JWTs are created through `IJwtProvider`, implemented in `Adapters.Outbound.Security`.

The token contains:

- Subject — User ID;
- Role — a set of user roles.

The token is signed using HMAC SHA-256.

Token validation is performed through ASP.NET Core JWT Bearer.

#### 3.5.3. Authorization

Authorization is implemented at two levels:

**Endpoint-level authorization**

- Authentication;
- Role-based authorization;
- `RequireAuthorization()`;
- `RequireRoles()`.

Role checks are performed through a custom Authorization Handler that retrieves the user's current roles from the database.

**Handler-level authorization**

Handlers verify whether the user has access to a specific resource, including whether the resource belongs to the current user.

Thus, role-based authorization and resource ownership checks are separate mechanisms.

### 3.6. Persistence

The primary database is PostgreSQL.

Entity Framework Core is used to interact with it.

The current data access approach:

- Reads — through Queries;
- Writes — through Repository;
- Transaction management — through Unit of Work.

EF Core works directly with Domain Entities; separate Persistence Models are not used.

Each Entity has its own Entity Configuration.

Queries are implemented in the Postgres Adapter, while their contracts and Projections are located in the corresponding Features.

Current Queries use LINQ Query Syntax.

Detailed database access rules are described in `docs/backend/persistence.md`.

### 3.7. Messaging

Wolverine is used exclusively as an internal dispatcher between Endpoints and Handlers.

At the current stage:

- Wolverine dispatches Commands and Queries;
- FluentValidation is integrated into the Wolverine pipeline;
- RabbitMQ is not connected;
- inter-service communication is not implemented;
- Outbox is not implemented.

`IDomainEvent` and `IIntegrationEvent` already exist in Core.Abstractions, and Domain Entities support the Domain Events mechanism.

Some code for future event handling in Unit of Work is currently commented out.

In the future, RabbitMQ is planned for inter-service communication, and Outbox is planned for reliable event publishing.

These are future development directions, not current implementations.

### 3.8. Configuration

Backend configuration follows the Options Pattern.

All configuration sections are bound to separate Options classes and accessed through `IOptions<T>`.

Direct configuration access through `IConfiguration` in application components is not the current approach.

Current configuration organization:

- Production — environment variables passed to the container through `.env`;
- `appsettings.json.example` — an example of required configuration parameters and a reference for DevOps;
- Development — local `appsettings.Development.json`, which is not committed to Git.

### 3.9. Logging

The standard `Microsoft.Extensions.Logging.ILogger` is used for logging.

No separate logging provider or centralized log collection system is currently connected.

### 3.10. Development Status

The following capabilities must not be considered implemented:

| Capability | Status |
|---|---|
| RabbitMQ | Planned |
| Outbox Pattern | Planned |
| Domain / Integration Events dispatch | Not activated |
| CI pipeline | Not configured |
| CD pipeline | Not configured |
| Deployment server | Not available |
| OpenAPI JSON as a separate contract | Planned |
| API Rate Limiting | Not implemented |
| Separate DB users | Not configured |
| Restriction of external PostgreSQL access | Not configured |

## 4. Frontend

The Frontend is a web application built with **React**.

No additional architectural details are specified in this document yet.

## 5. Mobile

The Mobile application is planned to be built with **React Native**.

The `mobile/` directory is currently empty. No application structure or architecture has been implemented yet.

## 6. Infrastructure

Infrastructure is maintained separately from Backend, Frontend, and Mobile application code.

The current infrastructure is based on Docker Compose and Nginx.

### 6.1. Docker Structure

The container environment is divided into three independent Compose configurations:

1. Frontend.
2. Backend.
3. Shared Infrastructure.

Current structure:

```text
BoostHub/
│
├── frontend/
│   ├── docker/
│   │   └── Dockerfile
│   └── infra/
│       ├── docker-compose.yml
│       └── .env
│
├── backend/
│   └── Monolith/
│       ├── docker/
│       │   └── Dockerfile
│       └── infra/
│           ├── docker-compose.yml
│           └── .env
│
├── mobile/
│
└── infra/
    ├── docker-compose.yml
    └── .env
```

Each Compose configuration has its own `.env` file and can be started or stopped independently.

### 6.2. Frontend Compose

`frontend/infra/docker-compose.yml` is responsible for starting the containers and services required by the Frontend.

The Frontend Dockerfile is located in `frontend/docker/`.

### 6.3. Backend Compose

`backend/Monolith/infra/docker-compose.yml` is responsible for starting:

- Backend API;
- PostgreSQL.

The Backend uses a multi-stage Dockerfile located in `backend/Monolith/docker/`.

### 6.4. Shared Infrastructure Compose

`infra/docker-compose.yml` is responsible for starting Nginx.

Nginx acts as a reverse proxy and terminates HTTPS/TLS connections.

### 6.5. Independent Startup

Each part can be started and stopped independently through its own Docker Compose configuration.

However, independent startup does not guarantee that all components will work correctly on their own.

For example, Nginx can be started without the Frontend and Backend, but it will not be able to proxy requests correctly to unavailable upstream services.

### 6.6. Additional Components

The ability to start pgAdmin for local development is provided.

The current infrastructure does not include Redis, RabbitMQ, or MinIO.

Separate Development Compose configurations do not exist. The current Compose configurations are intended for Production.

### 6.7. Deployment Status

At the current stage:

- CI/CD is not configured;
- no deployment server is available;
- no CD pipeline exists;
- PostgreSQL has no separate restriction on external access;
- separate database users for the application and administrative access are not configured.

CORS allows all origins (`*`).

Rate limiting and additional HTTP request size restrictions are not configured.