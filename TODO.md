# EventFlow implementation roadmap

Track work with `[ ]` and mark it `[x]` only after implementation and verification.

## Milestone 0 — Foundation

- [x] Create solution and project boundaries.
- [x] Add initial domain entities and status enums.
- [x] Add application ports for persistence and event publishing.
- [x] Add API health endpoint.
- [x] Add local PostgreSQL, RabbitMQ, and Redis Compose services.
- [x] Document architecture and engineering principles.
- [ ] Install .NET 10 SDK and verify `dotnet restore` / `dotnet build`.
- [ ] Create the first Git commit.

## Milestone 1 — Domain model and tests

- [x] Add domain unit test project and test conventions.
- [x] Define tenant identity and tenant isolation rules.
- [x] Define endpoint validation (HTTPS by default; explicit local-dev exception).
- [x] Define event lifecycle and delivery lifecycle.
- [x] Add domain tests for invalid state transitions.
- [x] Decide retention and payload-size limits.

## Milestone 2 — Persistence

- [x] Add EF Core 10 and Npgsql provider.
- [x] Implement `EventFlowDbContext`.
- [x] Configure entity mappings, indexes, constraints, and UTC timestamps.
- [x] Add initial database migration.
- [x] Implement repositories / query services.
- [x] Add integration tests against PostgreSQL.
- [x] Enforce tenant scoping in every data access path.

## Milestone 3 — API security and tenant management

- [ ] Add authentication and authorization.
- [ ] Add tenant creation and membership model.
- [ ] Add API key creation, hashing, rotation, and revocation.
- [ ] Add role-based access control.
- [ ] Add request validation and consistent Problem Details responses.
- [ ] Add rate limiting and request-size limits.
- [ ] Add audit logging for security-sensitive actions.

## Milestone 4 — Endpoint management

- [ ] Create webhook endpoint API.
- [ ] Store endpoint signing secrets securely (never store plaintext).
- [ ] Support endpoint enable / disable / rotate-secret operations.
- [ ] Add endpoint filtering and pagination.
- [ ] Add endpoint CRUD integration tests.

## Milestone 5 — Event ingestion and transactional outbox

- [ ] Implement event ingestion use case.
- [ ] Validate tenant, event type, payload size, and idempotency key.
- [ ] Persist event and outbox record in one database transaction.
- [ ] Return an event identifier and accepted status.
- [ ] Add outbox dispatcher with safe claiming / locking.
- [ ] Publish outbox messages to RabbitMQ.
- [ ] Mark outbox records as published only after broker confirmation.
- [ ] Test crash / retry scenarios.

## Milestone 6 — Delivery workers

- [ ] Create worker host using .NET Worker Service.
- [ ] Consume delivery messages from RabbitMQ.
- [ ] Implement signed HTTP webhook requests (HMAC).
- [ ] Set connection, response, and overall timeouts.
- [ ] Implement bounded exponential backoff with jitter.
- [ ] Classify retryable and non-retryable responses.
- [ ] Add maximum attempts and dead-letter handling.
- [ ] Ensure duplicate messages cannot cause unsafe duplicate state changes.
- [ ] Add worker integration tests.

## Milestone 7 — Delivery observability and operations

- [ ] Persist each delivery attempt and response metadata safely.
- [ ] Add delivery search, filtering, and pagination.
- [ ] Add manual replay with authorization and audit trail.
- [ ] Add health checks for PostgreSQL, RabbitMQ, and Redis.
- [ ] Add structured logs and correlation IDs.
- [ ] Add OpenTelemetry traces and metrics.
- [ ] Add dashboards and alert examples.
- [ ] Avoid logging secrets or full sensitive payloads.

## Milestone 8 — Dashboard

- [ ] Create React + TypeScript application.
- [ ] Add sign-in and tenant selection.
- [ ] Add endpoint management screens.
- [ ] Add event explorer and delivery timeline.
- [ ] Add attempt details and replay action.
- [ ] Add loading, empty, error, and permission states.
- [ ] Add frontend tests and accessibility checks.

## Milestone 9 — Reliability and security hardening

- [ ] Add SSRF protections for customer webhook URLs.
- [ ] Block loopback, private, link-local, and cloud metadata destinations.
- [ ] Revalidate DNS / resolved IPs at connection time to mitigate DNS rebinding.
- [ ] Restrict redirects or revalidate every redirect target.
- [ ] Add outbound concurrency limits and per-tenant quotas.
- [ ] Add payload encryption / retention policy as appropriate.
- [ ] Add secret rotation and key management strategy.
- [ ] Add load and soak tests.
- [ ] Document failure modes and recovery procedures.

## Milestone 10 — Delivery and portfolio polish

- [ ] Add Dockerfiles for API and worker.
- [ ] Add CI pipeline (restore, build, test, format, security checks).
- [ ] Add deployment instructions and environment configuration.
- [ ] Add architecture decision records (ADRs).
- [ ] Add API examples and sample webhook receiver.
- [ ] Record a short demo walkthrough.
- [ ] Publish a clean GitHub repository and release notes.
- [ ] Review README as an employer-facing portfolio page.

## Definition of done

A task is done only when:
- The implementation is committed.
- Relevant tests pass.
- Error and edge cases are considered.
- Security and tenant-isolation implications are reviewed.
- Documentation is updated where needed.
