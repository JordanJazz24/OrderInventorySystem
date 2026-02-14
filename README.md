# ??? Order-Inventory System

A microservices-based educational project demonstrating modern distributed system architecture using .NET 8, Docker, and SQL Server.

## ?? Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Technologies](#technologies)
- [Features](#features)
- [Getting Started](#getting-started)
- [API Documentation](#api-documentation)
- [Project Structure](#project-structure)
- [Screenshots](#screenshots)
- [Future Improvements](#future-improvements)

---

## ?? Overview

This project implements a simplified e-commerce system split into two independent microservices:

- **Product.API**: Manages product catalog and inventory
- **Order.API**: Handles customer orders and validates stock availability

The system demonstrates key microservices concepts including:
- Service independence with separate databases
- Inter-service HTTP communication
- Clean Architecture principles
- Domain-Driven Design (DDD) basics
- RESTful API design

---

## ??? Architecture

```
???????????????????????????????????????????????????????????????
?                    Docker Network                           ?
?                                                             ?
?  ???????????????         HTTP           ????????????????  ?
?  ?  Order.API  ? ????????????????????>  ? Product.API  ?  ?
?  ? (Port 5000) ?   Stock Validation     ? (Port 5001)  ?  ?
?  ???????????????                        ????????????????  ?
?         ?                                      ?           ?
?         ?                                      ?           ?
?         ?                                      ?           ?
?    ???????????                           ????????????     ?
?    ? OrderDb ?                           ?ProductDb ?     ?
?    ???????????                           ????????????     ?
?         ?                                      ?           ?
?         ?                                      ?           ?
?         ????????????????????????????????????????           ?
?                        ?                                   ?
?                ??????????????????                          ?
?                ?   SQL Server   ?                          ?
?                ?  (Port 1433)   ?                          ?
?                ??????????????????                          ?
???????????????????????????????????????????????????????????????
```

### Design Principles

- **Database per Service**: Each microservice has its own database
- **Clean Architecture**: Domain ? Application ? Infrastructure layers
- **Repository Pattern**: Abstraction over data access
- **Dependency Injection**: Loose coupling between components

---

## ??? Technologies

### Core Stack
- **.NET 8**: Latest LTS version of .NET
- **C# 12**: Modern C# features
- **ASP.NET Core Web API**: RESTful API framework
- **Entity Framework Core 8**: ORM for database operations

### Database
- **SQL Server 2022**: Relational database
- **EF Core Migrations**: Database schema management

### Infrastructure
- **Docker**: Containerization
- **Docker Compose**: Multi-container orchestration

### API Documentation
- **Swagger/OpenAPI**: Interactive API documentation

---

## ? Features

### Product.API
- ? Full CRUD operations for products
- ? Stock management (increase/decrease)
- ? Product activation/deactivation
- ? Category filtering
- ? Active products listing
- ? Automatic seed data (17 sample products)

### Order.API
- ? Create orders with multiple items
- ? Real-time stock validation via Product.API
- ? Order state machine (Pending ? Confirmed ? Processing ? Completed)
- ? Order cancellation
- ? Customer order history
- ? Automatic order number generation
- ? Total amount calculation

### Business Logic
- ? Prevent orders with insufficient stock
- ? Prevent modifications to non-pending orders
- ? Automatic subtotal calculation per order item
- ? State transition validation

---

## ?? Getting Started

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (Windows/Mac/Linux)
- [Git](https://git-scm.com/downloads)

### Option 1: Run with Docker (Recommended)

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/OrderInventorySystem.git
   cd OrderInventorySystem
   ```

2. **Start all services**
   ```bash
   docker-compose up --build
   ```

3. **Access the APIs**
   - Product API Swagger: http://localhost:5001/swagger
   - Order API Swagger: http://localhost:5000/swagger
   - SQL Server: localhost:1433

4. **Stop services**
   ```bash
   docker-compose down
   ```

### Option 2: Run Locally (Development)

**Prerequisites:**
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB or Express)

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/OrderInventorySystem.git
   cd OrderInventorySystem
   ```

2. **Update connection strings** in `appsettings.json` files to point to your local SQL Server

3. **Run Product.API**
   ```bash
   cd src/Services/Product.API
   dotnet run
   ```

4. **Run Order.API** (in a new terminal)
   ```bash
   cd src/Services/Order.API
   dotnet run
   ```

5. **Access the APIs**
   - Product API: http://localhost:5001/swagger
   - Order API: http://localhost:5000/swagger

---

## ?? API Documentation

### Product.API Endpoints

#### Products Management
```http
GET    /api/products              # Get all products
GET    /api/products/active       # Get active products only
GET    /api/products/{id}         # Get product by ID
GET    /api/products/category/{category}  # Get products by category
POST   /api/products              # Create new product
PUT    /api/products/{id}         # Update product
DELETE /api/products/{id}         # Delete product
```

#### Stock Management
```http
POST   /api/products/{id}/stock/increase   # Increase stock
POST   /api/products/{id}/stock/decrease   # Decrease stock
```

#### Product Status
```http
POST   /api/products/{id}/activate     # Activate product
POST   /api/products/{id}/deactivate   # Deactivate product
```

### Order.API Endpoints

#### Order Management
```http
GET    /api/orders                    # Get all orders
GET    /api/orders/{id}               # Get order by ID
GET    /api/orders/number/{number}    # Get order by order number
GET    /api/orders/customer/{email}   # Get orders by customer email
POST   /api/orders                    # Create new order
```

#### Order Workflow
```http
POST   /api/orders/{id}/confirm    # Confirm order (Pending ? Confirmed)
POST   /api/orders/{id}/process    # Process order (Confirmed ? Processing)
POST   /api/orders/{id}/complete   # Complete order (Processing ? Completed)
POST   /api/orders/{id}/cancel     # Cancel order
```

### Sample Requests

#### Create a Product
```json
POST /api/products
{
  "name": "Wireless Mouse",
  "description": "Ergonomic wireless mouse with USB receiver",
  "price": 29.99,
  "stock": 100,
  "category": "Accessories"
}
```

#### Create an Order
```json
POST /api/orders
{
  "customerName": "John Doe",
  "customerEmail": "john.doe@example.com",
  "orderItems": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 5,
      "quantity": 1
    }
  ]
}
```

---

## ?? Project Structure

```
OrderInventorySystem/
??? src/
?   ??? Services/
?       ??? Order.API/
?       ?   ??? Controllers/          # API endpoints
?       ?   ??? Application/
?       ?   ?   ??? DTOs/            # Data Transfer Objects
?       ?   ?   ??? Interfaces/      # Service & Repository contracts
?       ?   ?   ??? Services/        # Business logic
?       ?   ??? Domain/
?       ?   ?   ??? Entities/        # Domain models
?       ?   ??? Infrastructure/
?       ?   ?   ??? Data/            # DbContext & configurations
?       ?   ?   ??? Repositories/    # Data access implementations
?       ?   ??? Migrations/          # EF Core migrations
?       ?
?       ??? Product.API/
?           ??? Controllers/
?           ??? Application/
?           ?   ??? DTOs/
?           ?   ??? Interfaces/
?           ?   ??? Services/
?           ??? Domain/
?           ?   ??? Entities/
?           ??? Infrastructure/
?           ?   ??? Data/
?           ?   ??? Repositories/
?           ??? Migrations/
?
??? docker-compose.yml               # Docker orchestration
??? .dockerignore
??? README.md
```

---

## ?? Screenshots

### Swagger UI - Product API
![Product API Swagger](docs/images/product-swagger.png)

### Swagger UI - Order API
![Order API Swagger](docs/images/order-swagger.png)

### Creating an Order
![Create Order](docs/images/create-order.png)

---

## ?? Future Improvements

### Short Term
- [ ] Add FluentValidation for DTOs
- [ ] Implement Unit Tests (xUnit)
- [ ] Add Integration Tests
- [ ] Implement Health Checks
- [ ] Add API Versioning

### Medium Term
- [ ] Implement RabbitMQ for asynchronous communication
- [ ] Add event-driven architecture (OrderCreated, StockUpdated events)
- [ ] Implement API Gateway (Ocelot/YARP)
- [ ] Add Authentication/Authorization (JWT)
- [ ] Implement Logging with Serilog
- [ ] Add Distributed Tracing (OpenTelemetry)

### Long Term
- [ ] Implement CQRS pattern with MediatR
- [ ] Add Event Sourcing
- [ ] Implement Saga Pattern for distributed transactions
- [ ] Add Redis for caching
- [ ] Implement Circuit Breaker with Polly
- [ ] Add Kubernetes deployment manifests

---

## ????? Author

**[Your Name]**
- GitHub: [@JordanJazz24](https://github.com/JordanJazz24)
- LinkedIn: [Your LinkedIn](https://www.linkedin.com/in/jordan-ag/)
- Email: jalvarezg24@proton.me

---

## ?? License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---
