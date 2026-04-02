# 🛒 ShopFlow — Order Management System

A microservices-based Order Management System built with **.NET 10**, **React + TypeScript**, **RabbitMQ**, **PostgreSQL**, **Redis**, and **Docker**.

## Architecture

| Service | Port | Description |
|---------|------|-------------|
| **Identity** | 5100 | Authentication, JWT, user management |
| **Catalog** | 5200 | Products, categories, stock management |
| **Cart** | 5300 | Shopping cart (Redis-backed) |
| **Order** | 5400 | Order lifecycle management |
| **Payment** | 5500 | Payment processing |
| **Notification** | 5600 | Async email & alert notifications |
| **API Gateway** | 5000 | YARP reverse proxy |
| **Web App** | 3000 | React SPA |

### Infrastructure

| Service | Port | Credentials |
|---------|------|-------------|
| PostgreSQL | 5432 | shopflow / shopflow_dev_2024 |
| Redis | 6379 | — |
| RabbitMQ | 5672 (AMQP) / 15672 (UI) | shopflow / shopflow_dev_2024 |

## Getting Started

### Prerequisites

- Docker & Docker Compose
- .NET 10 SDK
- Node.js 20+

### Run Infrastructure

```bash
docker compose up -d shopflow-postgres shopflow-redis shopflow-rabbitmq
```

### Run Identity Service

```bash
cd src/Services/Identity/ShopFlow.Identity.Api
dotnet run
```

### Run All (Docker)

```bash
docker compose up --build
```

## Project Structure

```
ShopFlow/
├── docker-compose.yml
├── src/
│   ├── ApiGateway/              # YARP API Gateway
│   ├── BuildingBlocks/          # Shared libraries
│   │   ├── ShopFlow.Shared/     # Events, models, extensions
│   │   └── ShopFlow.MessageBus/ # MassTransit + RabbitMQ
│   ├── Services/
│   │   ├── Identity/            # Auth microservice
│   │   ├── Catalog/             # Product microservice
│   │   ├── Cart/                # Cart microservice
│   │   ├── Order/               # Order microservice
│   │   ├── Payment/             # Payment microservice
│   │   └── Notification/        # Notification microservice
│   └── WebApp/
│       └── shopflow-web/        # React + TypeScript SPA
├── infra/
│   └── docker/                  # Docker init scripts
└── tests/                       # Integration & unit tests
```

## Event Flow (RabbitMQ)

```
CartCheckedOut → Order creates order → OrderCreated
    → Payment processes → PaymentApproved / PaymentFailed
        → Order updates status → OrderStatusChanged
            → Catalog decrements stock (StockDecremented)
            → Notification sends email
```

## Tech Stack

- **Backend:** .NET 10 Minimal APIs, Entity Framework Core, MassTransit
- **Frontend:** React 19, TypeScript, Tailwind CSS
- **Messaging:** RabbitMQ via MassTransit
- **Database:** PostgreSQL (per service), Redis (cart/cache)
- **Infrastructure:** Docker, Docker Compose
- **Gateway:** YARP Reverse Proxy

## License

MIT
