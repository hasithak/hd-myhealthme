# HD MyHealthMe - Full-Stack Healthcare Platform

![Vue.js](https://img.shields.io/badge/Vue.js-3.x-4FC08D?style=for-the-badge&logo=vuedotjs&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-5.x-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![Vite](https://img.shields.io/badge/Vite-6.x-646CFF?style=for-the-badge&logo=vite&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-3-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20%2B%20CQRS-brightgreen?style=for-the-badge)

**HD MyHealthMe** is a modern, enterprise-grade healthcare management application built with a **Vue 3 (TypeScript)** frontend and a **.NET 10 (Clean Architecture)** REST API backend. It enables patients to manage health metrics, view lab report analytics, and handle authentication securely.

---

## 🏗️ Architecture & System Design

The project is structured as a full-stack monorepo featuring clear separation between the client presentation layer and backend enterprise business logic.

```mermaid
graph LR
    subgraph Frontend ["hd-myhealthme-web (Vue 3 + Vite)"]
        UI["Vue Components & Views"] --> Pinia["Pinia Stores"]
        Pinia --> Services["Axios API Services"]
    end

    subgraph Backend ["hd-myhealthme-api (.NET 10 Clean Architecture)"]
        Services -- "HTTP / REST API" --> API["HdMyHealthMe.Api (Presentation)"]
        API --> AppLayer["HdMyHealthMe.Application (CQRS / MediatR)"]
        AppLayer --> InfraLayer["HdMyHealthMe.Infrastructure (EF Core)"]
        AppLayer --> DomainLayer["HdMyHealthMe.Domain (Core Business Rules)"]
        InfraLayer --> DB[("SQLite Database")]
    end
```

---

## 📁 Repository Structure

```text
hd-myhealthme/
│
├── hd-myhealthme-web/            # Frontend Application (Vue 3, TypeScript, Vite, Pinia)
│   ├── src/
│   │   ├── components/          # Reusable Vue components (Charts, Lists, Forms)
│   │   ├── router/              # Vue Router 4 protected navigation
│   │   ├── services/            # Axios API service integrations
│   │   ├── stores/              # Pinia state management stores
│   │   └── views/               # Page views (Dashboard, Login, Register)
│   ├── package.json
│   └── vite.config.ts
│
├── hd-myhealthme-api/            # Backend REST API (.NET 10 Clean Architecture)
│   ├── src/
│   │   ├── HdMyHealthMe.Domain/         # Entities, Value Objects, Domain Exceptions
│   │   ├── HdMyHealthMe.Application/    # CQRS Features (Commands, Queries, MediatR)
│   │   ├── HdMyHealthMe.Infrastructure/ # EF Core Persistence, SQLite, Repositories
│   │   └── HdMyHealthMe.Api/            # REST Controllers, Middlewares, Scalar UI
│   ├── ARCHITECTURE.md                  # Detailed Backend Architecture Documentation
│   └── HdMyHealthMe.slnx
│
└── _docs/                        # Architecture diagrams & project specification docs
```

---

## ✨ Key Features

### 💻 Frontend (`hd-myhealthme-web`)
* **User Authentication**: Secure Login & Multi-step Registration flow.
* **Interactive Health Dashboard**: Visual lab report analytics and health metrics charting.
* **State Management**: Centralized store using Pinia.
* **Protected Routes**: Navigation guards enforcing authentication state.
* **Responsive UI**: Clean design system built with Vue 3 Composition API (`<script setup>`).

### ⚙️ Backend API (`hd-myhealthme-api`)
* **Clean Architecture**: Strict dependency flow (`Domain` ← `Application` ← `Infrastructure` ← `Api`).
* **CQRS Pattern**: Vertical slices using MediatR for commands and queries.
* **Validation Pipeline**: Automatic request validation via FluentValidation behaviors.
* **Structured Logging**: Enterprise logging powered by Serilog.
* **Interactive API Reference**: Built-in Scalar UI OpenAPI documentation interface.
* **SQLite Persistence**: Entity Framework Core with automatic database migrations on startup.

---

## 🚀 Quick Start Guide

### Prerequisites

Make sure you have the following installed on your development machine:
* **.NET 10.0 SDK** (or later)
* **Node.js** `v18.x` or higher & **npm** `v9.x` or higher

---

### 1. Setup & Run the Backend API

1. Navigate to the backend API directory:
   ```bash
   cd hd-myhealthme-api
   ```

2. Build and run the API:
   ```bash
   dotnet run --project src/HdMyHealthMe.Api/HdMyHealthMe.Api.csproj
   ```

3. Access the **Scalar API Documentation** in your browser at:
   `https://localhost:7198/scalar/v1` *(or port shown in terminal)*

---

### 2. Setup & Run the Frontend Web App

1. Open a new terminal and navigate to the frontend directory:
   ```bash
   cd hd-myhealthme-web
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Create local environment configuration:
   ```bash
   cp .env.example .env
   ```
   *(Ensure `VITE_API_BASE_URL` points to your backend API URL, e.g., `http://localhost:5027`)*

4. Start the Vite development server:
   ```bash
   npm run dev
   ```

5. Open your browser and navigate to `http://localhost:5173`.

---

## 📜 Documentation

* [Backend Architecture Specification](file:///d:/projects/hd-myhealthme/hd-myhealthme-api/ARCHITECTURE.md) - Deep dive into domain entities, CQRS pipelines, and EF Core persistence configurations.

---

## 📄 License

Distributed under the MIT License. See `LICENSE` for details.
