EcoMesh

A high-throughput Telemetry data collector built with C# and ASP.NET Core.

> **Status:** Work in Progress — core ingestion, correlation tracking, and rate-limiting mechanics, among others, are actively being developed and refined.

Telemetry nodes can send bursts of sensor and system events that overwhelm downstream processing or storage if handled synchronously or without backpressure.

EcoMesh focuses on lightweight ingestion and traffic control:
- **Fast decoupling:** Validates incoming telemetry payloads and returns `202 Accepted` rather than tying client responses to slow downstream writes.
- **Request tracing:** Attaches an `X-Correlation-Id` header via middleware to trace requests across logs and responses.
- **Burst protection:** Uses a token-bucket rate limiter with background token replenishment to shed excess traffic with `429 Too Many Requests` when capacity runs out.

## How It Works (Current and Planned)

### Currently Implemented
- **Telemetry Endpoint (`POST /api/telemetry`):** Accepts JSON telemetry packets (`Id`, sensor readings, and `Timestamp`), runs basic payload validation, and returns `202 Accepted` when permitted.
- **Correlation ID Middleware:** Ensures requests carry an `X-Correlation-Id` for easier debugging and log correlation.
- **Rate Limiter & Refill Loop:** Tracks available tokens and refills capacity on a background interval, returning `429` when no tokens remain.                              - **Redis Cache:** Decentralized/Individualized Token Buckets per connection, with a Redis database and lazy math for buckets.

### Planned / In Progress
- Buffering or queuing ingested telemetry packets for asynchronous downstream processing.
- Full dependency injection (`Singleton`) registration and graceful shutdown cancellation for background tasks.
- Expanded load-testing and deployment configurations.

### This project is in its infancy and will be updated as time goes on.
