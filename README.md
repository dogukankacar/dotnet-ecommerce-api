# .NET 10 E-Commerce API

A robust and scalable E-Commerce RESTful API built with **.NET 10** using **Clean Architecture** principles.

## 🚀 Technologies & Features

- **Framework:** .NET 10
- **Architecture:** Clean Architecture (Domain, Application, Infrastructure, API)
- **Database:** SQL Server
- **ORM:** Entity Framework Core (Code-First & Auto-Migrations)
- **Caching:** Redis (Distributed Cache)
- **Authentication & Authorization:** JWT (JSON Web Tokens)
- **Validation:** FluentValidation
- **API Documentation:** Built-in OpenAPI with Scalar API Reference
- **Containerization:** Docker & Docker Compose (for SQL Server and Redis)

## 📁 Project Structure

```text
src/
 ├── API             # API Gateway, Controllers, Configuration (JWT, DI, Middleware)
 ├── Application     # Business Logic, DTOs, Validation Rules, Interfaces
 ├── Domain          # Core Entities, Interfaces, Enums
 └── Infrastructure  # Entity Framework Core, Redis Cache implementation, Repositories
```

## 🛠️ Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker & Docker Compose](https://www.docker.com/)

## ⚙️ How to Run

1. **Start Infrastructure Services (SQL Server & Redis)**
   Navigate to the root directory where `docker-compose.yml` is located and run:
   ```bash
   docker-compose up -d
   ```

2. **Run the Application**
   The application will automatically apply database migrations on startup. 
   Navigate to the API folder or run directly from the root:
   ```bash
   dotnet run --project src/API
   ```

3. **Explore the API**
   Once running, you can explore the API endpoints using the Scalar API Reference:
   - Base URL: `http://localhost:5000` (Depending on your launch settings)
   - Scalar UI: `http://localhost:5000/scalar/v1` (Default endpoint for Scalar)

## 🔑 Authentication

Most endpoints require a valid JWT token. 
1. Use the `/Auth/Register` endpoint to create a new user.
2. Use the `/Auth/Login` endpoint to get your `token`.
3. Add the token in the `Authorization` header as `Bearer <token>` to access secured endpoints.
