# Distributed E-Commerce Microservices Platform

A cloud-native, production-ready e-commerce platform built using modern architectural patterns in **.NET 8** and **C# 12**.

## 🚀 Architecture & Design Patterns
*   **Microservices Architecture:** Independently deployable, loosely coupled services handling specific business domains (Catalog, Basket, Ordering, Discount, and Identity).
*   **CQRS & Vertical Slice Architecture:** Implemented via **MediatR** to ensure a clean separation of concerns between reads and writes within individual features.
*   **API Gateway:** Configured using **YARP (Yet Another Reverse Proxy)** for secure, centralized routing and authentication checks.
*   **Asynchronous Messaging:** Cross-service communication integrated via **RabbitMQ** for reliable, decoupled event publishing and subscription.
*   **Data Consistency:** Domain-Driven Design (DDD) tactical patterns utilized alongside database transactions to guarantee data integrity across services.

## 🛠️ Tech Stack
*   **Backend:** .NET 8, ASP.NET Core Web API, Minimal APIs, Carter
*   **Data & Caching:** Entity Framework Core, PostgreSQL, Redis, gRPC
*   **Containerization:** Docker, Docker Compose
*   **Tools & Security:** JWT Authentication, FluentValidation, MediatR