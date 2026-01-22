# SemestrLab_1 — Hierarchical Data Management System

## 📋 Overview
This project is a distributed system consisting of a **Web API (Backend)** and a **Desktop Client (WinForms)**. The primary focus is on implementing a clean, N-Tier architecture to manage complex data relationships and hierarchical structures.

## 🏗️ System Architecture
The application follows the principle of **Separation of Concerns (SoC)** and is divided into several logical layers:

*   **Data Access Layer (Core, Repository & DAO):** This layer represents the heart of the system. It contains the **Core** logic: base interfaces (`IRepository`, `IPrimary`), the generalized database context (`AbstractContext`), and the **Generic Repository** pattern implementation. Database models, including composite keys for the `trelation` table, are configured via **Fluent API**.
*   **Business Logic Layer (BLL, BLO & Mapper):** Business logic is encapsulated using **BLO** (Business Logic Objects). A critical part of this layer is the **Mapper**, which ensures that DAO entities (database schema) are isolated from the business logic. This prevents database implementation details from "leaking" into the external API.
*   **Presentation & Integration Layer (UIL):** 
    *   The Server-side is built with **ASP.NET Core Web API**, providing a RESTful interface and **Swagger** documentation.
    *   The Client-side (WinForms) interacts with the backend via custom **ApiClients**, utilizing `HttpClient` and asynchronous JSON processing.

## 🔑 Key Technical Features
*   **Generics Implementation:** The universal `CRUDRepository<T>` minimizes boilerplate code and ensures a consistent approach to data handling across different entities.
*   **Dependency Injection (DI):** All system components are registered in the **IoC container** via `AddScoped` in `Program.cs`, ensuring loose coupling and high testability.
*   **API Documentation:** **Swagger (OpenAPI)** is integrated for real-time endpoint testing and seamless backend-to-client integration.
*   **Distributed Approach:** The system mimics a real-world production environment where the client and server are decoupled, communicating exclusively through HTTP/REST.

## 🛠️ Technology Stack
*   **Backend:** C#, .NET 8/9, ASP.NET Core Web API.
*   **ORM:** Entity Framework Core (PostgreSQL provider).
*   **Database:** PostgreSQL (Schema designed and implemented manually via SQL scripts).
*   **Frontend/Client:** WinForms (C#), `HttpClient` for API consumption.
*   **Documentation:** Swagger UI.

