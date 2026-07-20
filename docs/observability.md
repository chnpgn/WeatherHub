# Observability in WeatherHub

---

# Introduction

Modern applications rarely operate in isolation.

A single client request may traverse multiple services, databases, caches, queues, and third-party APIs before a response is returned.

When something goes wrong, answering questions such as:

* Why is the application slow?
* Which service failed?
* How many retries occurred?
* Which downstream dependency is unhealthy?
* Which user experienced the failure?

requires much more than traditional logging.

This is where **Observability** becomes essential.

WeatherHub demonstrates the three pillars of observability:

* Logs
* Metrics
* Traces

Together they provide complete visibility into application behaviour.

---

# The Three Pillars

```text
                 Observability
                       │
        ┌──────────────┼──────────────┐
        │              │              │
      Logs          Metrics        Traces
```

Each pillar answers a different question.

| Pillar  | Answers                    |
| ------- | -------------------------- |
| Logs    | What happened?             |
| Metrics | How often is it happening? |
| Traces  | Where did it happen?       |

None of them replaces the others.

---

# Structured Logging

WeatherHub uses **Serilog** for structured logging.

Instead of writing plain text:

```text
Weather retrieved successfully.
```

we log structured data.

Example:

```text
City=Nairobi

Duration=184ms

StatusCode=200

CorrelationId=7bb9...
```

This enables log aggregation platforms to:

* Filter
* Search
* Aggregate
* Build dashboards

without parsing free-form text.

---

# Logging Strategy

Logging occurs at several layers.

```text
Middleware

↓

Controller

↓

Decorators

↓

HttpClient

↓

Provider
```

Examples include:

* Request started
* Cache hit
* Cache miss
* Provider called
* Retry attempt
* Timeout
* Circuit opened
* Response returned

Rather than logging everything, WeatherHub logs meaningful events that help explain application behaviour.

---

# Correlation IDs

Imagine a request flowing through three services.

```text
Browser

↓

WeatherHub

↓

Weather Provider

↓

Database
```

Without a shared identifier, each service produces unrelated log entries.

Finding every log associated with a single request becomes extremely difficult.

WeatherHub solves this by generating a **Correlation ID** for every incoming request.

Example:

```text
e472dfaf-cde8-4b4f-a46d-0b8d5743f622
```

The identifier is attached to:

* Incoming logs
* Outgoing HTTP requests
* Downstream logs
* Trace metadata

This allows a request to be followed across service boundaries.

---

# Delegating Handlers

The Correlation ID is propagated using a custom Delegating Handler.

```text
Incoming Request

↓

Correlation Middleware

↓

HttpClient

↓

Correlation Handler

↓

FakeWeather.Api
```

Every outbound request automatically includes the correlation identifier.

Business code never needs to manage this manually.

---

# Distributed Tracing

Logging tells us that an event occurred.

Tracing shows **how the request travelled through the system**.

Example:

```text
GET /weather/Nairobi

│

├── Controller

├── Cache

├── HttpClient

└── FakeWeather.Api
```

Each operation becomes a **Span**.

The collection of spans forms a **Trace**.

---

# Trace Anatomy

A distributed trace consists of:

```text
Trace

│

├── Span

├── Span

├── Span

└── Span
```

Each span records:

* Name
* Parent
* Start time
* End time
* Duration
* Status
* Attributes

This allows engineers to identify precisely where time is being spent.

---

# OpenTelemetry

WeatherHub uses OpenTelemetry as its instrumentation framework.

OpenTelemetry is vendor-neutral.

It collects telemetry without requiring application code to depend on a specific monitoring platform.

```text
Application

↓

OpenTelemetry SDK

↓

Exporter

↓

Backend
```

Because of this design, switching from Jaeger to another backend requires little or no application code changes.

---

# Instrumentation

WeatherHub currently instruments:

* ASP.NET Core
* HttpClient

Future versions will instrument:

* Entity Framework Core
* Redis
* Background Services
* Messaging
* Authentication

Each instrumentation library automatically creates spans for supported operations.

---

# Jaeger

Jaeger receives telemetry exported by OpenTelemetry.

```text
WeatherHub

↓

OpenTelemetry

↓

OTLP Exporter

↓

Jaeger
```

Jaeger allows developers to:

* Search traces
* Inspect spans
* Measure latency
* Identify bottlenecks
* Analyse failures

without changing application code.

---

# Metrics

Metrics summarise application behaviour over time.

Unlike logs, they are numerical.

Examples include:

```text
Requests/sec

Average latency

Retry count

Cache hit ratio

Timeout count

Circuit breaker state
```

Metrics enable dashboards and alerts.

For example:

"If cache hit ratio falls below 60%."

or

"If timeout count exceeds 100 per minute."

---

# Relationship Between Logs, Metrics and Traces

Suppose users report that weather requests are slow.

Logs tell us:

```text
Provider call completed in 5 seconds.
```

Metrics tell us:

```text
Average provider latency increased 300%.
```

Traces show:

```text
95% of request time spent inside FakeWeather.Api.
```

Each pillar contributes part of the overall picture.

---

# Observability Flow

```text
Request

↓

Middleware

↓

Controller

↓

Decorators

↓

HttpClient

↓

Provider

↓

OpenTelemetry

↓

Exporter

↓

Jaeger
```

Meanwhile, structured logs are written throughout the request lifecycle.

---

# Why Observability Matters

Without observability, diagnosing production issues often involves guesswork.

Questions such as:

* Which dependency failed?
* Which request timed out?
* How many retries occurred?
* Which customer experienced the issue?

become difficult to answer.

Observability provides the evidence required to diagnose and resolve issues quickly.

---

# Future Enhancements

Version 2 will extend observability by introducing:

* Authentication events
* Authorization failures
* JWT validation traces
* Policy evaluation logs
* Identity correlation

Version 3 will add:

* Database tracing
* Redis instrumentation
* Background service metrics
* Queue instrumentation
* Health check telemetry

---

# Summary

Observability is far more than logging.

WeatherHub combines structured logging, correlation IDs, distributed tracing, and telemetry instrumentation to provide a complete view of application behaviour.

By adopting OpenTelemetry and vendor-neutral instrumentation, the project remains flexible while demonstrating modern operational practices used in production systems.

As the application evolves, observability evolves alongside it, ensuring that new components remain measurable, traceable, and diagnosable from day one.
