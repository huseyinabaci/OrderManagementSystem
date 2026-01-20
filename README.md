# Order Management System

A scalable backend service for e-commerce platforms. This system handles order creation via REST API, asynchronous processing via RabbitMQ, and order tracking.

## ✨ Features

- **RESTful API** - Create, list, and retrieve order details
- **RabbitMQ Integration** - Asynchronous order processing with message queue
- **Worker Service** - Background service for consuming and processing orders
- **Clean Architecture** - Modular and testable design (API, Application, Domain, Infrastructure, Persistence)
- **Inbox/Outbox Pattern** - Ensures reliable message delivery and idempotent processing
- **Dead Letter Queue** - Handles failed messages for retry/inspection

## 🛠 Tech Stack

| Technology | Purpose |
|------------|---------|
| .NET 10 | Core framework |
| Entity Framework Core | ORM with SQLite |
| RabbitMQ | Message broker |
| MediatR | CQRS pattern implementation |
| AutoMapper | Object-to-object mapping |
| xUnit + Moq | Unit testing |
| Swagger/OpenAPI | API documentation |
| Docker | RabbitMQ containerization |

## 🏗 Architecture

```
┌─────────────────┐     ┌─────────────────┐     ┌─────────────────┐
│   WebAPI        │────▶│   RabbitMQ      │────▶│   Worker        │
│   (Producer)    │     │   (Queue)       │     │   (Consumer)    │
└────────┬────────┘     └─────────────────┘     └────────┬────────┘
         │                                               │
         ▼                                               ▼
┌─────────────────────────────────────────────────────────────────┐
│                        SQLite Database                          │
│   (Orders, OutboxMessages, InboxMessages)                       │
└─────────────────────────────────────────────────────────────────┘
```

**Layers:**
- **OrderManagement.WebAPI** - Presentation layer, Controllers
- **OrderManagement.Application** - Business logic, CQRS, DTOs
- **OrderManagement.Domain** - Entities, Interfaces
- **OrderManagement.Infrastructure** - External service integrations (RabbitMQ)
- **OrderManagement.Persistence** - Data access, EF Core
- **OrderManagement.Worker** - Background jobs (RabbitMQ Consumer)
- **OrderManagement.Common** - Shared utilities, Enums, Models

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) or later
- [Docker](https://www.docker.com/get-started) (for RabbitMQ)

### 1. Start RabbitMQ

Run RabbitMQ using Docker Compose:

```bash
docker-compose up -d
```

RabbitMQ Management UI will be available at: http://localhost:15672
- **Username:** guest
- **Password:** guest

### 2. Run the API

```bash
dotnet run --project OrderManagement.WebAPI
```

Swagger UI: https://localhost:7082/swagger (port may vary, check console output)

### 3. Run the Worker Service

Open a new terminal and run:

```bash
dotnet run --project OrderManagement.Worker
```

The worker will listen to the `orders_queue` and process incoming orders.

## 📡 API Endpoints

### Create Order
```http
POST /api/orders
Content-Type: application/json

{
  "productDetails": "iPhone 15 Pro Max",
  "price": 1499.99
}
```

**Response:** `202 Accepted`
```json
{
  "result": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "isSuccessful": true,
  "message": null
}
```

### Get Order by ID
```http
GET /api/orders/{id}
```

**Response:** `200 OK`
```json
{
  "result": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "productDetails": "iPhone 15 Pro Max",
    "price": 1499.99,
    "status": "Completed",
    "createdAt": "2026-01-20T19:30:00Z"
  },
  "isSuccessful": true,
  "message": null
}
```

### Get All Orders
```http
GET /api/orders
```

**Response:** `200 OK`
```json
{
  "result": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "productDetails": "iPhone 15 Pro Max",
      "price": 1499.99,
      "status": "Completed",
      "createdAt": "2026-01-20T19:30:00Z"
    }
  ],
  "isSuccessful": true,
  "message": null
}
```

### Order Status Values

| Status | Description |
|--------|-------------|
| `Pending` | Order created, waiting in queue |
| `Processing` | Order is being processed |
| `Completed` | Order successfully processed |
| `Failed` | Order processing failed |

## 🧪 Running Tests

Run all unit tests:

```bash
dotnet test
```

Run with detailed output:

```bash
dotnet test --verbosity normal
```

## 📁 Project Structure

```
OrderManagementSystem/
├── OrderManagement.WebAPI/          # API Layer
│   ├── Controllers/
│   │   └── OrdersController.cs
│   └── Program.cs
│
├── OrderManagement.Application/     # Application Layer
│   ├── DTOs/
│   ├── Events/
│   └── Features/
│       └── Order/
│           ├── Commands/
│           └── Queries/
│
├── OrderManagement.Domain/          # Domain Layer
│   ├── Entities/
│   │   ├── Order.cs
│   │   ├── OutboxMessage.cs
│   │   └── InboxMessage.cs
│   └── Abstractions/
│
├── OrderManagement.Infrastructure/  # Infrastructure Layer
│   └── Messaging/
│       ├── RabbitMqProducer.cs
│       └── RabbitMqSettings.cs
│
├── OrderManagement.Persistence/     # Persistence Layer
│   ├── Contexts/
│   └── Repositories/
│
├── OrderManagement.Worker/          # Worker Service
│   └── Services/
│       └── OrderProcessingWorker.cs
│
├── OrderManagement.Tests/           # Unit Tests
│
├── docker-compose.yml               # RabbitMQ setup
└── README.md
```
