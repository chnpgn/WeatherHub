# Design Patterns Used in WeatherHub

---

# Introduction

WeatherHub intentionally demonstrates several software design patterns commonly used in modern ASP.NET Core applications.

These patterns were not introduced to make the project more complex. Instead, each pattern solves a specific architectural problem.

Understanding *why* a pattern exists is far more valuable than memorizing its structure.

---

# Pattern Selection Philosophy

Before introducing any design pattern, ask the following questions:

1. What problem am I trying to solve?
2. Is this problem likely to occur repeatedly?
3. Will the pattern simplify future maintenance?
4. Does the benefit outweigh the additional complexity?

WeatherHub uses only patterns that provide a clear architectural benefit.

---

# Dependency Injection

## Problem

Classes become tightly coupled when they instantiate their own dependencies.

Example:

```csharp
var provider = new HttpWeatherProvider();
```

The controller now depends directly on a concrete implementation.

Replacing or testing the provider becomes difficult.

---

## Solution

Depend on abstractions.

```text
WeatherController

↓

IWeatherProvider

↓

Concrete Implementation
```

ASP.NET Core's Dependency Injection container determines which implementation to inject.

---

## Benefits

* Loose coupling
* Easier testing
* Runtime composition
* Improved maintainability

---

## Where Used

Throughout the application.

Examples include:

* Controllers
* Providers
* Decorators
* Delegating Handlers
* Logging
* Memory Cache
* HttpClientFactory

---

# Decorator Pattern

## Problem

Suppose we want to add:

* Logging
* Caching
* Fallback

to every provider.

Without decorators we might write:

```text
WeatherProvider

↓

Logging

↓

Caching

↓

Fallback
```

inside one large class.

The class quickly becomes difficult to understand and maintain.

---

## Solution

Wrap one object inside another.

```text
LoggingDecorator

↓

FallbackDecorator

↓

CachingDecorator

↓

HttpWeatherProvider
```

Each decorator adds one responsibility.

---

## Benefits

* Open/Closed Principle
* Reusable behaviours
* Small classes
* Easy testing
* Runtime composition

---

## Trade-Offs

Decorators introduce additional classes.

However, each class becomes significantly simpler.

This is generally considered a worthwhile trade-off in enterprise applications.

---

## Where Used

WeatherHub implements decorators for:

* Logging
* Caching
* Fallback

Additional decorators can be added later without modifying existing implementations.

---

# Middleware Pattern

## Problem

Some behaviour should execute for every HTTP request.

Examples:

* Logging
* Correlation IDs
* Exception handling
* Authentication
* Authorization
* Rate Limiting

Implementing this inside every controller would create duplication.

---

## Solution

ASP.NET Core Middleware.

```text
HTTP Request

↓

Middleware

↓

Routing

↓

Controller
```

Each middleware performs one task before passing execution to the next middleware.

---

## Benefits

* Centralized request processing
* Highly composable
* Easy ordering
* Minimal duplication

---

## Where Used

Current middleware includes:

* Correlation ID
* Rate Limiting
* Logging
* Exception Handling

Future versions will include:

* Authentication
* Authorization

---

# Chain of Responsibility

Although not explicitly implemented as a separate pattern, both Middleware and Decorators together form a Chain of Responsibility.

Each component decides whether to:

* Process the request
* Modify the request
* Pass execution onward

```text
Component A

↓

Component B

↓

Component C

↓

Component D
```

This creates highly flexible request pipelines.

---

# Delegating Handler

## Problem

Every outgoing HTTP request should:

* Propagate Correlation IDs
* Record execution time
* Attach authentication tokens
* Add custom headers

Adding this code inside every HTTP call creates duplication.

---

## Solution

DelegatingHandler.

```text
HttpClient

↓

CorrelationIdHandler

↓

TimingHandler

↓

Resilience

↓

Provider API
```

Each handler processes outgoing requests before they reach the network.

---

## Benefits

* Centralized outbound behaviour
* Easy composition
* Separation of concerns
* Reusable HTTP pipeline

---

## Where Used

WeatherHub uses Delegating Handlers for:

* Correlation ID propagation
* Request timing

Future versions will include:

* JWT token propagation
* Request signing
* API version headers

---

# Strategy Pattern

## Problem

Multiple weather providers may exist.

Examples:

* OpenWeather
* WeatherAPI
* Azure Maps
* Mock Provider

Switching between providers should not require controller changes.

---

## Solution

Define a common interface.

```text
IWeatherProvider

↓

OpenWeatherProvider

↓

AzureWeatherProvider

↓

FakeWeatherProvider
```

The application can substitute one implementation for another.

---

## Benefits

* Runtime provider selection
* Easier testing
* Extensibility

---

## Where Used

Current implementation:

* HttpWeatherProvider
* FakeWeatherProvider

Future implementations could integrate real weather services.

---

# Factory Pattern

## Problem

Creating HttpClient instances manually leads to:

* Socket exhaustion
* DNS refresh problems
* Inconsistent configuration

---

## Solution

HttpClientFactory.

```text
Controller

↓

Provider

↓

HttpClientFactory

↓

Configured HttpClient
```

The factory creates correctly configured clients.

---

## Benefits

* Connection pooling
* Centralized configuration
* Handler composition
* Better performance

---

## Where Used

Typed HttpClient registration.

---

# Options Pattern

## Problem

Configuration values should not be hard-coded.

Examples:

* API Keys
* URLs
* Timeouts

---

## Solution

Bind configuration into strongly typed classes.

```text
appsettings.json

↓

WeatherOptions

↓

Dependency Injection

↓

Consumer
```

Although only partially used in Version 1, the project is structured to adopt the Options Pattern throughout future releases.

---

# Repository Pattern

The project intentionally does **not** implement the Repository Pattern.

Why?

There is currently no database.

Adding a repository would introduce unnecessary abstraction.

This demonstrates an important architectural principle:

> Avoid adding layers until they solve a real problem.

---

# Unit of Work

Likewise, Unit of Work is omitted.

Once Entity Framework Core is introduced in Version 3, we will evaluate whether an explicit Unit of Work abstraction adds value beyond `DbContext`.

---

# Observer Pattern

OpenTelemetry demonstrates aspects of the Observer Pattern.

Instrumentation records activities while exporters observe and publish telemetry without altering business logic.

This allows diagnostics to evolve independently of application behaviour.

---

# SOLID Principles

Several SOLID principles are demonstrated throughout WeatherHub.

### Single Responsibility Principle

Each class performs one well-defined task.

Examples:

* CacheDecorator
* LoggingDecorator
* FallbackDecorator

---

### Open/Closed Principle

Decorators allow behaviour to be extended without modifying existing classes.

---

### Liskov Substitution Principle

Every implementation of `IWeatherProvider` can replace another without affecting consumers.

---

### Interface Segregation Principle

Consumers depend only on the functionality they require.

---

### Dependency Inversion Principle

High-level modules depend on abstractions instead of concrete implementations.

---

# Summary

WeatherHub demonstrates that architectural patterns are practical engineering tools rather than academic exercises.

Each pattern addresses a specific design problem:

| Pattern                 | Solves                            |
| ----------------------- | --------------------------------- |
| Dependency Injection    | Tight coupling                    |
| Decorator               | Cross-cutting concerns            |
| Middleware              | Incoming request processing       |
| Delegating Handler      | Outgoing request processing       |
| Strategy                | Multiple provider implementations |
| Factory                 | Safe HttpClient creation          |
| Options                 | Strongly typed configuration      |
| Chain of Responsibility | Composable pipelines              |

The project intentionally avoids unnecessary patterns and introduces abstractions only when they provide measurable architectural value. This reflects the philosophy that good software architecture is built on solving real problems with the simplest effective design.
