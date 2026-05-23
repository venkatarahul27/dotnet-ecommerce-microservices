# .NET E-Commerce Microservices

Production-ready e-commerce backend built with .NET 8, Clean Architecture, and microservices patterns. Features CQRS with MediatR, event-driven communication via RabbitMQ, and containerized deployment with Docker Compose.

## Architecture

```
┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐
│   API        │  │   Catalog    │  │   Ordering   │  │   Identity   │
│   Gateway    │  │   Service    │  │   Service    │  │   Service    │
│   (Ocelot)   │  │              │  │              │  │              │
└──────┬───────┘  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘
       │                 │                 │                 │
       └─────────────────┴────────┬────────┴─────────────────┘
                                  │
                         ┌────────▼────────┐
                         │   RabbitMQ      │
                         │   Message Bus   │
                         └─────────────────┘
```

## Services

| Service | Responsibility | Database | Port |
|---------|---------------|----------|------|
| **API Gateway** | Request routing, rate limiting, auth | — | 5000 |
| **Catalog Service** | Products, categories, inventory | PostgreSQL | 5001 |
| **Ordering Service** | Orders, cart, checkout, payments | SQL Server | 5002 |
| **Identity Service** | Users, auth, JWT tokens | PostgreSQL | 5003 |

## Tech Stack

- **Framework:** .NET 8 / ASP.NET Core
- **Architecture:** Clean Architecture + CQRS
- **Messaging:** RabbitMQ with MassTransit
- **Databases:** PostgreSQL, SQL Server
- **ORM:** Entity Framework Core 8
- **API Gateway:** Ocelot
- **Auth:** JWT + ASP.NET Core Identity
- **Containerization:** Docker + Docker Compose
- **Testing:** xUnit, Moq, FluentAssertions

## Quick Start

```bash
# Clone
git clone https://github.com/venkatarahul27/dotnet-ecommerce-microservices.git
cd dotnet-ecommerce-microservices

# Run with Docker Compose
docker-compose up --build

# Or run individual services
cd src/CatalogService
dotnet run
```

## Project Structure

```
dotnet-ecommerce-microservices/
├── src/
│   ├── ApiGateway/
│   │   └── Ocelot configuration & middleware
│   ├── CatalogService/
│   │   ├── Domain/           # Entities, value objects
│   │   ├── Application/      # CQRS handlers, DTOs
│   │   ├── Infrastructure/   # EF Core, repositories
│   │   └── API/              # Controllers, middleware
│   ├── OrderingService/
│   │   ├── Domain/
│   │   ├── Application/
│   │   ├── Infrastructure/
│   │   └── API/
│   ├── IdentityService/
│   │   ├── Domain/
│   │   ├── Application/
│   │   ├── Infrastructure/
│   │   └── API/
│   └── Shared/
│       ├── EventBus/         # RabbitMQ integration
│       └── Common/           # Shared DTOs, exceptions
├── tests/
│   ├── CatalogService.Tests/
│   ├── OrderingService.Tests/
│   └── Integration.Tests/
├── docker-compose.yml
└── README.md
```

## API Examples

### Get Products
```http
GET /api/catalog/products?page=1&pageSize=20
```

### Create Order
```http
POST /api/ordering/orders
Content-Type: application/json

{
  "items": [
    { "productId": "abc-123", "quantity": 2 }
  ],
  "shippingAddress": {
    "street": "123 Main St",
    "city": "Seattle",
    "state": "WA"
  }
}
```

## License

MIT
