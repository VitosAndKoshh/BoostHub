# BoostHub

BoostHub is a game boosting marketplace that connects customers looking for boosting services with boosters who provide them.

Customers can create boosting requests, receive offers from boosters, select a suitable offer, and track order progress. The platform supports order management and fund handling throughout the service lifecycle.

## Tech Stack

- **Backend:** C#, .NET 10, ASP.NET Core Minimal APIs
- **Frontend:** React
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Authentication:** JWT-based authentication with password hashing
- **Handler Dispatching:** Wolverine
- **Validation:** FluentValidation
- **Infrastructure:** Docker, Docker Compose, Nginx
- **Identity Provider:** Keycloak (planned)
- **Message Broker:** RabbitMQ (planned)

## Architecture

The backend is implemented as a monolith using a hybrid architecture influenced by Clean Architecture, Onion Architecture, Hexagonal Architecture, and feature-oriented design.

The application follows Domain-Driven Design (DDD) principles and uses lightweight Command Query Responsibility Segregation (CQRS). Write operations use a rich domain model, while read operations use dedicated projections optimized for individual queries.

The solution separates domain logic, application abstractions, feature implementation, inbound HTTP infrastructure, outbound infrastructure, and application composition.

For more details, see [Architecture Documentation](architecture.md).

## Project Status

The backend is under active development. Its architectural foundation, authentication flow, persistence infrastructure, and core application components are being implemented incrementally.

The MVP is being developed as a monolith. Additional integrations, including Keycloak and broker-based messaging, are planned for later stages.

The frontend is built with React. Its architecture is still being developed.