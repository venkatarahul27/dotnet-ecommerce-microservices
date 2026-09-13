# .NET E-Commerce Microservices

An early architecture scaffold for an e-commerce backend using C# and .NET. The project explores service boundaries for catalog, ordering, and identity, with a planned API gateway and event-driven communication.

**Status: work in progress.** The repository currently contains initial domain models, a Catalog startup file, and a Docker Compose outline. It is not yet a runnable application.

## Current Implementation

| Component | Present in the repository | Remaining work |
| --- | --- | --- |
| Catalog | Product domain model and `Program.cs` | Project file, application and infrastructure layers, controllers, persistence |
| Ordering | Order domain model | Project file, API, application logic, persistence |
| Identity | Planned in Docker Compose | Service implementation and authentication |
| API Gateway | Planned in Docker Compose | Gateway implementation and routing configuration |
| Messaging | RabbitMQ container declaration | Service integration and event handlers |
| Tests | Planned | Unit and integration test projects |

## Planned Architecture

```text
Client -> API Gateway -> Catalog / Ordering / Identity
                            |
                         RabbitMQ
```

The intended stack includes .NET, Clean Architecture, CQRS with MediatR, Entity Framework Core, PostgreSQL, SQL Server, RabbitMQ with MassTransit, and Docker Compose. These are architecture goals; the complete integrations are not implemented yet.

## Repository Structure

```text
src/
├── CatalogService/
│   ├── Domain/Product.cs
│   └── Program.cs
└── OrderingService/
    └── Domain/Order.cs
docker-compose.yml
LICENSE
README.md
```

## Getting Started

Clone the repository to inspect the models and proposed service configuration:

```bash
git clone https://github.com/venkatarahul27/dotnet-ecommerce-microservices.git
cd dotnet-ecommerce-microservices
```

There are currently no `.csproj` files or service Dockerfiles. `Program.cs` references application and infrastructure layers that have not been added. Consequently, `dotnet run` and `docker compose up --build` cannot start the application in its current state.

## Development Roadmap

- [ ] Create the solution, service project files, and Dockerfiles.
- [ ] Implement a Catalog API with persistence and tests.
- [ ] Implement ordering and event-driven integration.
- [ ] Add identity, authentication, and gateway routing.
- [ ] Add database migrations and reproducible sample data.
- [ ] Add integration tests and automated build checks.

## Contributing

Small, focused contributions toward the roadmap are welcome. Describe the behavior being added and include setup instructions and relevant tests with implementation changes.

## License

[MIT](LICENSE)
