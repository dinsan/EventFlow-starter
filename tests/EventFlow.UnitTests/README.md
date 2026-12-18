# EventFlow.UnitTests

The project uses xUnit and references only the Domain project.

Initial test targets:
- Tenant creation and rename validation.
- Webhook destination validation.
- Event creation validation.
- Event lifecycle state transitions.

Keep domain tests fast and independent of PostgreSQL, RabbitMQ, and Redis.
