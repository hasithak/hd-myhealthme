# HdMyHealthMe API - Clean Architecture Specification

This document provides a comprehensive overview of the **HdMyHealthMe API** codebase, structured according to enterprise-grade **Clean Architecture** patterns in .NET 10. 

---

## 1. Architectural Overview & Dependency Flow

Clean Architecture organizes the application into distinct concentric layers. The core rule is that **dependencies only point inward**. Inner layers have no knowledge of outer layers.

```mermaid
graph TD
    Api["HdMyHealthMe.Api (Presentation)"] --> Infrastructure["HdMyHealthMe.Infrastructure (Data/External)"]
    Api --> Application["HdMyHealthMe.Application (Business Logic)"]
    Infrastructure --> Application
    Application --> Domain["HdMyHealthMe.Domain (Core Concepts)"]

    style Domain fill:#3399ff,stroke:#000,stroke-width:2px,color:#fff
    style Application fill:#ff9933,stroke:#000,stroke-width:2px,color:#fff
    style Infrastructure fill:#33cc33,stroke:#000,stroke-width:2px,color:#fff
    style Api fill:#ff3333,stroke:#000,stroke-width:2px,color:#fff
```

* **Domain** is completely self-contained. It contains core entities, values, exceptions, and rules.
* **Application** contains business use cases (CQRS). It defines interfaces (e.g. `IApplicationDbContext`) but doesn't implement them.
* **Infrastructure** implements database access (EF Core), external integrations, and helper services.
* **Api** is the entry point. It maps HTTP endpoints to MediatR requests, configures middlewares, and registers dependencies.

---

## 2. Directory Structure Map & Folder Responsibilities

Below is the directory map of the solution.

```
HdMyHealthMe/ (Root)
│
├── HdMyHealthMe.slnx             # Solution configuration file (new .NET 9/10 XML format)
│
└── src/                          # Contains all project layers
    │
    ├── HdMyHealthMe.Domain/      # Core Domain Layer (0 external dependencies)
    │   ├── Common/               # Shared base domain elements (entities, tracking)
    │   │   ├── BaseEntity.cs     # Provides Guid Id
    │   │   └── BaseAuditableEntity.cs # Adds Created/Modified tracking fields
    │   ├── Entities/             # Business concepts & rules (e.g., Patient.cs)
    │   ├── Exceptions/           # Custom domain logic exceptions (e.g., NotFoundException.cs)
    │   └── ValueObjects/         # Value objects protecting invariants (e.g., Email.cs)
    │
    ├── HdMyHealthMe.Application/ # Business Logic & Use Cases (Application Layer)
    │   ├── Common/               # Behaviors, mappings, exceptions, interface contracts
    │   │   ├── Behaviours/       # MediatR pipeline behaviors (Logging, Validation, Performance)
    │   │   ├── Exceptions/       # Application exceptions (e.g., ValidationException.cs)
    │   │   └── Interfaces/       # Abstraction contracts implemented by Infrastructure (e.g., IApplicationDbContext)
    │   ├── Features/             # Vertical slice folder containing use cases
    │   │   └── Patients/         # Patient domain CQRS use cases
    │   │       ├── Commands/     # State-modifying requests (e.g., CreatePatientCommand)
    │   │       └── Queries/      # Read-only requests (e.g., GetPatientsQuery, GetPatientByIdQuery)
    │   └── DependencyInjection.cs# Service registration helper for MediatR, FluentValidation, Mapster
    │
    ├── HdMyHealthMe.Infrastructure/ # Data Access & External Integrations Layer
    │   ├── Persistence/          # Entity Framework Core configurations and DB context
    │   │   ├── Configurations/   # EF Core Entity-to-Table mappings (e.g., PatientConfiguration)
    │   │   ├── Interceptors/     # EF Core Interceptors (e.g., AuditableEntitySaveChangesInterceptor)
    │   │   ├── Migrations/       # Database schema version history
    │   │   └── ApplicationDbContext.cs # EF DBContext implementing application interfaces
    │   ├── Services/             # External service implementations (e.g., DateTimeService)
    │   └── DependencyInjection.cs# Infrastructure service registrations
    │
    └── HdMyHealthMe.Api/         # Presentation / Delivery Layer (Web API Entry point)
        ├── Controllers/          # API Controllers exposing HTTP routes (e.g., PatientsController)
        ├── Middleware/           # HTTP Pipeline Interceptors (e.g., ExceptionHandlingMiddleware)
        ├── Program.cs            # App configuration, Serilog bootstrap, DI trigger, and HTTP pipeline setup
        └── appsettings.json      # Connection strings & logging configurations
```

---

## 3. Project Responsibilities & Contents

### 1. `HdMyHealthMe.Domain`
* **Role**: Defines the core business logic, domain models, state, and rules. It has **no references** to databases, APIs, or external libraries.
* **Key Components**:
  * `Entities/Patient.cs`: Encapsulates patient details and exposes methods to modify its state while validating invariants.
  * `ValueObjects/Email.cs`: Ensures valid email syntax upon construction and behaves as a value type (immutable, structural equality).
  * `Exceptions/NotFoundException.cs`: Generic exception indicating a requested entity does not exist.

### 2. `HdMyHealthMe.Application`
* **Role**: Handles application use-cases (CQRS) and orchestrates business flow.
* **Key Components**:
  * `Features/Patients/Commands/CreatePatient/`: Vertical slice containing the write use-case (Command, FluentValidation Validator, and Command Handler).
  * `Features/Patients/Queries/`: Vertical slices for read use-cases (Get all, Get by ID) that map records to DTOs.
  * `Common/Behaviours/`: MediatR Pipeline behaviors executing cross-cutting concerns:
    * `LoggingBehavior.cs`: Automatically prints information about incoming requests and outgoing responses.
    * `ValidationBehavior.cs`: Runs FluentValidation rules and throws `ValidationException` if inputs are invalid.
    * `PerformanceBehavior.cs`: Warns if any execution path takes longer than 500ms.

### 3. `HdMyHealthMe.Infrastructure`
* **Role**: Handles persistence, data access, and infrastructure concerns.
* **Key Components**:
  * `Persistence/ApplicationDbContext.cs`: Manages SQLite database connection and queries.
  * `Persistence/Configurations/`: Contains entity-specific constraints (e.g., string lengths, unique indexes).
  * `Persistence/Interceptors/`: Integrates the `AuditableEntitySaveChangesInterceptor` into the EF Core pipeline to auto-fill audit fields.
  * `Persistence/ApplicationDbContextSeed.cs`: Seeds the database with initial records if empty.

### 4. `HdMyHealthMe.Api`
* **Role**: The host of the application. It translates HTTP requests into command/query objects.
* **Key Components**:
  * `Program.cs`: Bootstraps Serilog logging, initiates the database migration on startup, configures the OpenAPI Swagger engine, and starts the API host.
  * `Middleware/ExceptionHandlingMiddleware.cs`: Intercepts exceptions globally and returns consistent, REST-compliant JSON (RFC 7807 ProblemDetails).
  * `Controllers/`: Controller endpoints that inject and invoke the MediatR mediator.

---

## 4. Key Libraries and Configurations

| Library | Role | Configuration Location |
|---|---|---|
| **Mapster** | High-performance Object Mapping | `Application/DependencyInjection.cs` |
| **Serilog** | Enterprise-grade Structured Logging | `Api/Program.cs` & `Api/appsettings.json` |
| **MediatR** | Command Query Responsibility Segregation (CQRS) & Pipelines | `Application/DependencyInjection.cs` |
| **FluentValidation** | Declarative request validation rules | Registered in `Application/DependencyInjection.cs` |
| **EF Core (SQLite)** | Database Access and ORM | `Infrastructure/DependencyInjection.cs` |
| **Scalar UI** | Modern interactive API documentation interface | `Api/Program.cs` & `Api/appsettings.json` |

---

## 5. Development Guide: Run and Verify

### Prerequisites
* .NET SDK 10.0+ installed

### Build the Solution
```bash
dotnet build
```

### Apply Migrations and Run the API
To run the Web API project locally:
```bash
dotnet run --project src/HdMyHealthMe.Api/HdMyHealthMe.Api.csproj
```

### View Scalar API Docs
Once running, open your browser and navigate to:
* **Interactive API Reference (Scalar)**: `https://localhost:7198/scalar/v1` (replace port with your actual running port)
* **OpenAPI Spec (JSON)**: `https://localhost:7198/openapi/v1.json`
