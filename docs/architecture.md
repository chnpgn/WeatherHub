# WeatherHub Architecture Guide

---

# Introduction

WeatherHub is intentionally designed as a learning project that demonstrates enterprise backend development concepts using ASP.NET Core.

Instead of focusing on CRUD operations, the project focuses on architectural quality attributes including:

* Maintainability
* Extensibility
* Reliability
* Observability
* Resilience
* Testability

The application demonstrates how modern backend services communicate with downstream services while remaining resilient to failures.

---

# High-Level Architecture

```
                  Client
                     │
                     ▼
             WeatherHub.Api
                     │
                     ▼
             IWeatherProvider
                     │
     ┌───────────────┴────────────────┐
     ▼               ▼                ▼
 Logging      Fallback        Caching
 Decorator    Decorator       Decorator
                     │
                     ▼
          HttpWeatherProvider
                     │
             Delegating Handlers
                     │
             Resilience Pipeline
                     │
                     ▼
             FakeWeather.Api
                     │
                     ▼
           OpenTelemetry Exporter
                     │
                     ▼
                 Jaeger
```

---

# Architectural Principles

The project follows several architectural principles.

## Separation of Concerns

Each class has a single responsibility.

Examples include:

* Controllers receive HTTP requests.
* Providers communicate with external services.
* Decorators implement cross-cutting concerns.
* Middleware processes incoming requests.
* Delegating handlers process outgoing HTTP requests.

This separation reduces coupling and improves maintainability.

---

## Dependency Inversion

High-level components depend on abstractions instead of concrete implementations.

Example:

```
Controller

↓

IWeatherProvider

↓

Concrete Provider
```

Controllers never know whether the implementation is cached, logged, or wrapped in fallback logic.

---

# Request Lifecycle

A request flows through several independent pipelines.

```
HTTP Request

↓

Middleware

↓

Routing

↓

Controller

↓

Decorators

↓

HttpClient

↓

Delegating Handlers

↓

Resilience

↓

FakeWeather.Api

↓

Response
```

Each stage has a clearly defined responsibility.

---

# Incoming Pipeline

The ASP.NET Core middleware pipeline processes every incoming request.

Responsibilities include:

* Logging
* Correlation IDs
* Exception handling
* Rate limiting
* Authentication (Version 2)
* Authorization (Version 2)

The middleware pipeline acts as the application's first line of processing.

---

# Service Layer

The service layer is implemented using the Decorator Pattern.

```
LoggingDecorator

↓

FallbackDecorator

↓

CachingDecorator

↓

HttpWeatherProvider
```

Each decorator adds one behavior while remaining unaware of the others.

This follows the Open/Closed Principle.

---

# Outgoing Pipeline

External HTTP calls use HttpClientFactory.

```
HttpClient

↓

CorrelationIdHandler

↓

TimingHandler

↓

Resilience Handler

↓

SocketsHttpHandler

↓

FakeWeather.Api
```

Unlike middleware, which processes incoming requests, delegating handlers process outgoing requests.

---

# Resilience Pipeline

The resilience pipeline protects the application from downstream failures.

```
Retry

↓

Timeout

↓

Circuit Breaker
```

Retry handles transient failures.

Timeout prevents requests from hanging indefinitely.

Circuit Breaker prevents repeated calls to unhealthy services.

Together they reduce cascading failures.

---

# Caching Strategy

Caching is implemented as a decorator.

```
Request

↓

Cache Lookup

↓

Hit

↓

Return Cached Response
```

or

```
Request

↓

Cache Lookup

↓

Miss

↓

Provider

↓

Cache Response

↓

Return Response
```

The HTTP provider remains unaware that caching exists.

---

# Fallback Strategy

If the downstream provider becomes unavailable, fallback logic can return:

* Cached data
* Default responses
* Graceful error messages

instead of propagating failures directly to consumers.

---

# Logging Strategy

Structured logging is implemented using Serilog.

Every request includes:

* Correlation ID
* Timestamp
* Log level
* Message
* Exception details (when applicable)

Structured logs simplify troubleshooting and production diagnostics.

---

# Correlation IDs

Each incoming request receives a unique correlation identifier.

The same identifier is propagated to downstream HTTP requests through a DelegatingHandler.

This enables logs across multiple services to be linked together.

---

# Distributed Tracing

OpenTelemetry automatically creates distributed traces.

Each request becomes a tree of spans.

```
Request

↓

Controller

↓

Decorator

↓

HttpClient

↓

FakeWeather.Api
```

These traces are exported to Jaeger for visualization.

---

# Metrics

The project is designed to support OpenTelemetry Metrics.

Examples include:

* Cache hit rate
* Provider latency
* Total requests
* Retry count
* Timeout count

These metrics will later be visualized using Prometheus and Grafana.

---

# Design Patterns

The solution demonstrates several enterprise patterns.

| Pattern                 | Purpose                   |
| ----------------------- | ------------------------- |
| Dependency Injection    | Loose coupling            |
| Decorator               | Cross-cutting concerns    |
| Middleware              | Incoming request pipeline |
| DelegatingHandler       | Outgoing request pipeline |
| Strategy                | Provider selection        |
| Factory                 | HttpClient creation       |
| Chain of Responsibility | Request processing        |

Each pattern addresses a specific architectural problem rather than being used for its own sake.

---

# Observability

WeatherHub implements the three pillars of observability.

```
Logs

↓

Metrics

↓

Traces
```

Logs explain **what happened**.

Metrics explain **how often it happens**.

Traces explain **where time is spent**.

Together they provide complete visibility into system behavior.

---

# Future Evolution

Version 2 of WeatherHub will introduce:

* JWT Authentication
* Cookie Authentication
* Claims-Based Authorization
* Policy-Based Authorization
* Refresh Tokens

without requiring significant architectural changes.

This demonstrates one of the primary goals of the architecture: the ability to extend the application through composition rather than modification.

---

# Summary

WeatherHub is intentionally designed around modern ASP.NET Core architectural practices.

By combining middleware, decorators, delegating handlers, resilience, structured logging, caching, and distributed tracing, the solution demonstrates how production-grade backend systems can be built using composable and testable components.

Rather than relying on large monolithic classes, the application is organized into small, focused building blocks that each solve a single problem while collaborating through well-defined abstractions.
