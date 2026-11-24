# Stockly - Inventory Management API

A REST API for warehouse inventory management, built with **ASP.NET Core (.NET 10)** and **Clean Architecture**. It tracks products, per-warehouse stock levels, and stock-in / stock-out / adjustment documents, and provides inventory reports and low-stock alerts.

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Business Rules](#business-rules)
- [Authorization](#authorization)
- [API Reference](#api-reference)
- [Getting Started](#getting-started)
- [Default Account](#default-account)
- [Response Format](#response-format)
- [Roadmap](#roadmap)
- [Author](#author)

## Features

- **Authentication & authorization**: JWT login, refresh token, logout, change password, and three roles (Admin, WarehouseStaff, Viewer).
- **Categories, products, suppliers, warehouses**: full CRUD with soft delete (deactivate) and restore.
- **User management** (Admin only): create, update, deactivate, and restore accounts.
- **Stock movements**: stock-in, stock-out, and adjustments with auto-generated document codes; movements can be cancelled and the stock is reverted.
- **Per-warehouse stock**: view stock for all products, stock for a single product, and a product's movement history.
- **Low-stock alerts** based on each product's minimum stock level (`MinStockLevel`).
- **Reports**: inventory report and low-stock report (filter by warehouse, category, keyword; paginated).
- **Centralized error handling** with a global exception handler and a consistent response shape.

## Tech Stack

| Component | Technology |
| --- | --- |
| Framework | ASP.NET Core Web API, .NET 10 |
| ORM / Database | Entity Framework Core 10, SQL Server |
| Authentication | JWT Bearer (access token + refresh token) |
| Password hashing | BCrypt.Net-Next |
| Validation | FluentValidation |
| Automatic DI registration | Scrutor |
| API docs | OpenAPI + Scalar |

## Architecture

The project follows **Clean Architecture** (without MediatR). Each feature is a dedicated **UseCase**, automatically registered in DI via Scrutor (classes whose names end with `UseCase`).

```
src/Stockly/
├── Stockly.Api/              # Controllers, middleware, JWT/OpenAPI setup, ApiResponse
├── Stockly.Application/      # UseCases, Requests/Responses, Validators, Exceptions, Interfaces
│   └── Features/             # Auth, Users, Categories, Products, Suppliers,
│                             # Warehouses, StockMovements, Stocks, Reports
├── Stockly.Domain/           # Entities, Enums, Domain Exceptions, Repository interfaces
└── Stockly.Infrastructure/   # AppDbContext, Repositories, UnitOfWork, Migrations, Security (JWT, BCrypt)
```

Dependency flow: `Api → Application → Domain` and `Infrastructure → Application → Domain`.

Each feature is organized like this:

```
Features/Products/CreateProduct/
├── CreateProductRequest.cs
├── CreateProductResponse.cs
├── CreateProductUseCase.cs
└── CreateProductValidator.cs
```

Highlights:

- **Repository + Unit of Work** to separate data access from business logic.
- **Rich domain model**: entities expose behavior methods (`Stock.Apply`, `StockMovement.Cancel`, `Product.SoftDelete`, ...) and use private setters.
- **Optimistic concurrency** on `Stock` via `RowVersion`, preventing lost updates when several movements modify the same stock concurrently.

## Business Rules

**Stock movements**

| Type | Code format | Effect on stock |
| --- | --- | --- |
| `In` (stock-in) | `PNK-yyyyMMdd-001` | Adds quantity |
| `Out` (stock-out) | `PXK-yyyyMMdd-001` | Subtracts quantity |
| `Adjustment` | `PDC-yyyyMMdd-001` | Adds or subtracts depending on the sign of the quantity (non-zero) |

- Stock can **never go negative**: a stock-out exceeding the available quantity is rejected.
- A supplier can only be attached to a **stock-in** movement.
- An **adjustment** requires a note.
- A product can appear **only once** per movement.
- Deactivated products, warehouses, and suppliers **cannot** be used in stock movements.
- Only a `Completed` movement can be **cancelled**; cancelling reverses its effect on stock.

**Soft delete**: `DELETE` on Category, Product, Supplier, Warehouse, and User only marks the record as inactive (`IsActive = false`); it can be restored via the `/restore` endpoint. Deactivated users cannot log in.

**Low stock**: a product is considered low on stock when `Quantity <= MinStockLevel`; the missing amount (`Shortage`) is calculated as well.

**Authentication**: the access token expires after **15 minutes** by default and the refresh token after **7 days** (both configurable in `appsettings`). Each refresh issues a new token pair.

## Authorization

| Role | Permissions |
| --- | --- |
| `Admin` | Full access, including users, categories, products, suppliers, warehouses, and reports |
| `WarehouseStaff` | Read data, create and cancel stock movements |
| `Viewer` | Read-only access |

## API Reference

All endpoints (except `login` and `refresh-token`) require the header `Authorization: Bearer <access_token>`.

### Auth - `/api/auth`

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/login` | Log in and receive an access token + refresh token |
| POST | `/refresh-token` | Issue a new token pair |
| POST | `/logout` | Log out |
| POST | `/change-password` | Change password |

### Users - `/api/users` (Admin)

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/` , `/{id}` | List / get user |
| POST | `/` | Create user |
| PUT | `/{id}` | Update user |
| DELETE | `/{id}` | Deactivate |
| POST | `/{id}/restore` | Restore |

### Categories, Products, Suppliers, Warehouses

These four resources share the same endpoints. Read: any authenticated user; write: **Admin**.

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/{resource}` | List (paginated, filterable) |
| GET | `/api/{resource}/{id}` | Get by ID |
| POST | `/api/{resource}` | Create |
| PUT | `/api/{resource}/{id}` | Update |
| DELETE | `/api/{resource}/{id}` | Deactivate (soft delete) |
| POST | `/api/{resource}/{id}/restore` | Restore |

`{resource}` ∈ `categories`, `products`, `suppliers`, `warehouses`.

### Stock Movements - `/api/stockmovements`

| Method | Endpoint | Access | Description |
| --- | --- | --- | --- |
| GET | `/` , `/{id}` | Authenticated | List / get stock movement |
| POST | `/` | Admin, WarehouseStaff | Create a stock-in / stock-out / adjustment |
| POST | `/{id}/cancel` | Admin, WarehouseStaff | Cancel and revert stock |

Example: creating a stock-in movement

```json
POST /api/stockmovements
{
  "type": "In",
  "warehouseId": "<warehouse-guid>",
  "supplierId": "<supplier-guid>",
  "note": "First delivery",
  "details": [
    { "productId": "<product-guid>", "quantity": 100 }
  ]
}
```

### Stocks - `/api/stocks`

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/stocks` | Stock per product and warehouse |
| GET | `/api/stocks/low-stock` | Low-stock items |
| GET | `/api/products/{id}/stock` | Stock of a single product |
| GET | `/api/products/{id}/movements` | Movement history of a product |

### Reports - `/api/reports` (Admin)

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/inventory` | Inventory report (filter by warehouse, category, keyword, `includeInactive`) |
| GET | `/low-stock` | Low-stock report (filter by warehouse, category, keyword) |

## Getting Started

### Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Docker, or a full installation)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Setup

**1. Clone the repository**

```bash
git clone https://github.com/Niyaa1786/stockly-inventory-management.git
cd stockly-inventory-management/src/Stockly
```

**2. Configure** `Stockly.Api/appsettings.Development.json` (or use User Secrets):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StocklyDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "JwtSettings": {
    "Issuer": "Stockly",
    "Audience": "StocklyClient",
    "SecretKey": "<a-secret-of-at-least-32-characters>",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  }
}
```

> Never commit a real `SecretKey`. Use User Secrets or environment variables instead:
> `dotnet user-secrets set "JwtSettings:SecretKey" "<secret>" --project Stockly.Api`

**3. Create the database with migrations**

```bash
dotnet ef database update --project Stockly.Infrastructure --startup-project Stockly.Api
```

The migrations create all tables and seed a default Admin account (see [Default Account](#default-account)).

**4. Run the application**

```bash
dotnet run --project Stockly.Api
```

The API runs at `https://localhost:7129` (or `http://localhost:5156`).

**5. Explore the API docs**

In the Development environment, open the Scalar UI at `https://localhost:7129/scalar` to browse and try the endpoints.

## Default Account

The database is seeded with one Admin account so you can log in right after setup:

| Field | Value |
| --- | --- |
| Email | `admin@stockly.com` |
| Password | `Admin@123` |
| Role | `Admin` |

> **Security note:** this account is for local development and demos only. Change the password immediately via `POST /api/auth/change-password`, or deactivate the account, before deploying anywhere public.

Quick login example:

```json
POST /api/auth/login
{
  "email": "admin@stockly.com",
  "password": "Admin@123"
}
```

Use the returned `accessToken` as `Authorization: Bearer <accessToken>` on the other endpoints (in Scalar, paste it into the Bearer auth field).

## Response Format

Every response uses the same structure:

```json
{
  "isSuccess": true,
  "message": "Request successfully",
  "data": { },
  "errors": null,
  "timeStamp": "2026-11-24T10:00:00Z"
}
```

On failure (validation, not found, business rule violation, ...), `isSuccess` is `false`, `data` is `null`, and the details are in `errors`.

## Roadmap

- [ ] Unit tests for domain and use cases
- [ ] Dockerize the app (Dockerfile, docker-compose with SQL Server)
- [ ] Cache report data with Redis
- [ ] Export reports to Excel/PDF
- [ ] Build a frontend

## Author

**Trần Minh Thành** (Tran Minh Thanh)

- GitHub: [Niyaa1786](https://github.com/Niyaa1786)
- Email: <thanhtm1786@gmail.com>
