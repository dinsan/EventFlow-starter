# EventFlow

A multi-tenant webhook delivery platform built with ASP.NET Core and C#.

EventFlow accepts application events, stores them durably, schedules delivery to customer
webhook endpoints, retries transient failures, and exposes delivery history.

## Current milestone

**Milestone 1 — Domain model and tests**: tenant isolation rules, webhook destination
validation, event and delivery lifecycles, payload limits, and domain unit tests.

The initial code is intentionally small. We will implement each capability in a separate,
reviewable step rather than generating a large, untested application all at once.

## Architecture

```text
                    +-----------------------------+
                    |       React Dashboard       |
                    |       (later milestone)     |
                    +--------------+--------------+
                                   |
                                   v
+-------------------+     +--------+---------+
| Customer Services | --> | EventFlow.Api    |
+-------------------+     | ASP.NET Core     |
                          +--------+---------+
                                   |
                          Application use cases
                                   |
                 +-----------------+-----------------+
                 |                                   |
                 v                                   v
          +------+-------+                    +------+------+
          | Domain       |                    | Infrastructure|
          | Entities     |                    | PostgreSQL    |
          | Value types  |                    | RabbitMQ      |
          | Rules        |                    | Redis         |
          +--------------+                    +-------------+
                                                     |
                                                     v
                                           +---------+----------+
                                           | Delivery Workers   |
                                           | (later milestone)  |
                                           +--------------------+
                                                     |
                                                     v
                                           Customer Webhook URLs
```

## Solution structure

```text
EventFlow/
├── src/
│   ├── EventFlow.Api/              # HTTP endpoints, composition root
│   ├── EventFlow.Application/      # Use cases and application contracts
│   ├── EventFlow.Domain/           # Business entities and domain rules
│   └── EventFlow.Infrastructure/   # Persistence and external integrations
├── tests/
│   ├── EventFlow.UnitTests/
│   └── EventFlow.IntegrationTests/
├── docs/
│   ├── architecture.md
│   └── decisions/
├── docker-compose.yml
├── Directory.Build.props
├── EventFlow.sln
└── TODO.md
```

## Prerequisites

- .NET 10 SDK
- Docker Desktop or Docker Engine with Compose
- Git
- An IDE such as Visual Studio, Rider, or VS Code

## Run the API

```bash
dotnet restore
dotnet build
dotnet run --project src/EventFlow.Api
```

The API currently exposes:

- `GET /docs` — interactive API documentation rendered with Redoc
- `GET /health` — basic process health check
- `GET /openapi/v1` — OpenAPI v1 JSON document
- `GET /openapi/v1.json` — OpenAPI v1 JSON document (explicit JSON extension)

## Start local dependencies

```bash
docker compose up -d
```

Local development ports:

| Service | Address |
|---|---|
| PostgreSQL | localhost:5432 |
| RabbitMQ AMQP | localhost:5672 |
| RabbitMQ management | http://localhost:15672 |
| Redis | localhost:6379 |

Local-only credentials are defined in `docker-compose.yml`. Replace them with secrets
before using any shared or production environment.

## Engineering principles

1. Keep domain rules independent of frameworks and infrastructure.
2. Persist an event before acknowledging successful ingestion.
3. Use an outbox to avoid losing work between database commits and message publication.
4. Make delivery processing idempotent.
5. Retry transient errors with bounded exponential backoff and jitter.
6. Treat customer endpoints and payloads as untrusted input.
7. Test business rules without requiring Docker; test infrastructure with real dependencies.
8. Add observability before optimizing performance.

See [TODO.md](TODO.md) for the full implementation plan and [docs/architecture.md](docs/architecture.md)
for initial design constraints.
