# Architecture overview

## Initial architectural style

Start with a modular monolith split into four projects:

- **Domain** owns business concepts, invariants, and state transitions.
- **Application** owns use cases and ports (interfaces) required by those use cases.
- **Infrastructure** implements persistence, messaging, and external I/O.
- **API** is the HTTP entry point and composition root.

This gives clear boundaries without prematurely operating multiple deployable services.
The delivery worker can later be a separate host while reusing Application and Infrastructure.

## Core concepts

- **Tenant**: customer account boundary.
- **WebhookEndpoint**: destination URL and signing-secret metadata.
- **Event**: immutable event identity, type, and payload metadata.
- **Delivery**: work to deliver one event to one endpoint.
- **DeliveryAttempt**: one network attempt and its outcome.
- **OutboxMessage**: durable instruction to publish work to the broker.

## Reliability model

1. Validate and authorize the request.
2. In one database transaction, persist the event and outbox message.
3. A dispatcher publishes the outbox message to RabbitMQ.
4. A worker consumes the message and attempts HTTP delivery.
5. Record the attempt and schedule retries when appropriate.

The transactional outbox is important: writing to PostgreSQL and publishing to RabbitMQ
are not one atomic transaction. The outbox closes that dual-write gap.

## Security risks to design for

Webhook delivery is an outbound-request feature and therefore creates SSRF risk.
Do not consider URL syntax validation sufficient. Before production, block private,
loopback, link-local, multicast, and metadata-service IP ranges; resolve and validate
addresses at connection time; defend against DNS rebinding; and validate redirect targets.
Use strict timeouts, response-size limits, concurrency quotas, and safe logging.

Tenant isolation must be enforced in every query and command, not only in the UI.
Never trust a tenant identifier supplied by a caller without deriving or validating it
against the authenticated principal.

## Initial decisions

- Use PostgreSQL as the source of truth.
- Keep event and delivery payload-related records for 30 days unless a future tenant policy defines otherwise.
- Limit accepted event payloads to 1 MiB and require valid JSON.
- Require HTTPS webhook destinations; allow HTTP only for localhost or 127.0.0.1 during explicit local development.
- Derive tenant scope from the authenticated tenant and enforce it at every tenant-scoped entity boundary.
- Use RabbitMQ for asynchronous delivery work.
- Keep Redis optional until a measured use case exists.
- Use at-least-once message processing and idempotent state transitions.
- Do not promise exactly-once HTTP delivery: the remote endpoint may receive a request
  even if EventFlow crashes before recording the response.
