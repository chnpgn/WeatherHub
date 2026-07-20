# Request Lifecycle

> **Following a single HTTP request from the browser through every layer of the WeatherHub application.**

---

# Introduction

One of the best ways to understand a software architecture is to follow a single request as it travels through the system.

In this document, we will trace the execution of the following request:

```http
GET /weather/Nairobi
```

Rather than examining individual classes in isolation, we will observe how every component collaborates to produce the final response.

---

# High-Level Flow

```text
Client
    │
    ▼
Kestrel
    │
    ▼
Middleware Pipeline
    │
    ▼
Endpoint Routing
    │
    ▼
WeatherController
    │
    ▼
LoggingDecorator
    │
    ▼
FallbackDecorator
    │
    ▼
CachingDecorator
    │
    ▼
HttpWeatherProvider
    │
    ▼
Delegating Handlers
    │
    ▼
Resilience Pipeline
    │
    ▼
FakeWeather.Api
    │
    ▼
Response
```

Although this appears to be a simple request, many architectural layers collaborate behind the scenes.

---

# Step 1 — Client Sends Request

The client sends an HTTP request.

```http
GET /weather/Nairobi
```

The request reaches ASP.NET Core through Kestrel.

At this point:

* No controller has executed.
* No business logic has run.
* No decorators have been invoked.

Only the web server has accepted the connection.

---

# Step 2 — Middleware Pipeline Begins

The request enters the ASP.NET Core middleware pipeline.

Example pipeline:

```text
Request

↓

Exception Handling

↓

Correlation ID

↓

Serilog Request Logging

↓

Rate Limiter

↓

Routing

↓

Authorization (Version 2)

↓

Controller
```

Each middleware has one responsibility.

Every middleware decides whether to:

* Process the request
* Modify the request
* Short-circuit the request
* Pass execution to the next middleware

This is an implementation of the **Chain of Responsibility** pattern.

---

# Step 3 — Correlation ID

Our custom middleware generates a unique correlation identifier.

Example:

```text
7bb9b29c-66b8-4ad6-a3f0-c918efc61bd0
```

The value is stored in the current `HttpContext`.

Every log generated during the request contains this identifier.

Later, our `DelegatingHandler` propagates the same identifier to downstream services.

This allows a request to be followed across multiple services.

---

# Step 4 — Rate Limiting

The request passes through the consumer rate limiter.

If the caller exceeds the configured quota, the pipeline terminates immediately.

```text
Client

↓

Rate Limiter

↓

429 Too Many Requests
```

Notice that:

* No controller executes.
* No decorators execute.
* No provider executes.

The request ends here.

This protects the application from abuse before expensive resources are consumed.

---

# Step 5 — Endpoint Routing

ASP.NET Core examines the request.

```http
GET /weather/Nairobi
```

The routing system matches:

```text
WeatherController

↓

Get(city)
```

The framework creates the controller and injects its dependencies.

---

# Step 6 — Controller

The controller should remain intentionally simple.

Its responsibility is to coordinate work rather than implement business logic.

Typical flow:

```text
Receive Request

↓

Validate

↓

Call IWeatherProvider

↓

Return Response
```

The controller does not know:

* Whether caching exists
* Whether fallback exists
* Whether logging exists

It only depends on:

```text
IWeatherProvider
```

This is Dependency Inversion in practice.

---

# Step 7 — Logging Decorator

Execution enters the first decorator.

Responsibilities include:

* Recording request start
* Recording request completion
* Recording exceptions

The decorator performs work before and after calling the next provider.

```text
Log Start

↓

Next Provider

↓

Log End
```

Business logic remains unchanged.

---

# Step 8 — Fallback Decorator

The fallback decorator prepares for failure.

It executes:

```text
Try

↓

Next Provider

↓

Catch Exception

↓

Fallback Response
```

Possible fallback strategies include:

* Cached weather
* Default weather
* Friendly error response

The controller never knows fallback occurred.

---

# Step 9 — Cache Decorator

The cache decorator checks whether the requested city already exists.

```text
Lookup

↓

Hit?

```

If yes:

```text
Return Cached Weather
```

No HTTP request is made.

If no:

```text
Provider

↓

Store Cache

↓

Return Response
```

This significantly reduces latency and downstream traffic.

---

# Step 10 — HttpWeatherProvider

The request now reaches the real provider.

Responsibilities:

* Construct HTTP request
* Call downstream service
* Deserialize JSON
* Return WeatherResponse

The provider remains unaware of:

* Logging
* Caching
* Fallback

Those concerns were handled earlier.

---

# Step 11 — Delegating Handlers

The outgoing request enters a second pipeline.

```text
HttpClient

↓

CorrelationIdHandler

↓

TimingHandler

↓

Resilience

↓

Network
```

This resembles ASP.NET middleware, except it processes outgoing requests.

Examples include:

* Propagating Correlation IDs
* Measuring request duration
* Adding JWT tokens (Version 2)
* Adding API Keys

---

# Step 12 — Resilience Pipeline

The resilience pipeline protects communication with external services.

```text
Retry

↓

Timeout

↓

Circuit Breaker
```

Transient failures are retried.

Slow responses time out.

Repeated failures open the circuit breaker.

The application remains responsive even when dependencies become unhealthy.

---

# Step 13 — FakeWeather.Api

The downstream service receives:

```http
GET /weather/Nairobi
```

It processes the request and returns:

```json
{
  "city":"Nairobi",
  "temperature":27,
  "condition":"Sunny"
}
```

The response begins travelling back to WeatherHub.

---

# Step 14 — Decorator Chain (Return Path)

The response flows back through each decorator.

```text
Http Provider

↑

Cache

↑

Fallback

↑

Logging
```

Each decorator may perform additional work.

Examples:

Cache:

```text
Store Response
```

Logging:

```text
Request Completed
```

This demonstrates that decorators participate in both the forward and return paths.

---

# Step 15 — Controller Returns Response

The controller receives the final `WeatherResponse`.

It converts the object into an HTTP response.

ASP.NET Core serializes the object into JSON.

---

# Step 16 — OpenTelemetry

Throughout the request, OpenTelemetry has been recording Activities (spans).

The trace resembles:

```text
GET /weather

├── Controller

├── Cache

├── HttpClient

└── FakeWeather.Api
```

Each span records:

* Start time
* End time
* Duration
* Status
* Tags

The trace is exported to Jaeger.

---

# Step 17 — Structured Logging

Meanwhile, Serilog has produced structured log entries.

Example:

```text
Request Started

↓

Cache Miss

↓

Calling Provider

↓

Provider Returned

↓

Cache Updated

↓

Request Completed
```

All logs contain the same Correlation ID.

---

# Step 18 — Metrics

OpenTelemetry Metrics record application health.

Examples:

* Total requests
* Cache hits
* Cache misses
* Provider latency
* Retry count

Unlike logs and traces, metrics describe the behaviour of the application over time.

---

# Step 19 — Response Leaves the Server

ASP.NET Core sends:

```http
HTTP/1.1 200 OK
```

back to the client.

The request lifecycle is complete.

---

# Complete Lifecycle

```text
Client
│
▼
Kestrel
│
▼
Middleware
│
▼
Routing
│
▼
Controller
│
▼
Logging Decorator
│
▼
Fallback Decorator
│
▼
Caching Decorator
│
▼
HttpWeatherProvider
│
▼
Delegating Handlers
│
▼
Resilience Pipeline
│
▼
FakeWeather.Api
│
▲
Decorator Return Path
│
▲
Controller
│
▲
Middleware
│
▲
Client
```

---

# Architectural Observations

Several independent pipelines execute during a single request:

| Pipeline            | Responsibility                        |
| ------------------- | ------------------------------------- |
| Middleware          | Incoming HTTP processing              |
| Decorators          | Business-level cross-cutting concerns |
| Delegating Handlers | Outgoing HTTP processing              |
| Resilience          | Downstream fault handling             |
| OpenTelemetry       | Distributed tracing                   |
| Serilog             | Structured logging                    |

Each pipeline has a single purpose and can evolve independently.

This separation of concerns is one of the key architectural strengths of WeatherHub.

---

# Summary

A request to WeatherHub passes through multiple layers, each responsible for a single concern. Middleware governs the HTTP request lifecycle, decorators enrich business behaviour, delegating handlers shape outbound communication, resilience policies protect downstream interactions, and OpenTelemetry records observability data without polluting business logic.

The result is an architecture that is modular, testable, resilient, and easy to extend. As new capabilities such as authentication, authorization, messaging, or additional providers are introduced, they can be integrated into the existing pipelines with minimal impact on the rest of the system.
