# TotalChainEcommerceApiNet

Backend REST API for TotalChain Ecommerce, built with .NET 8 following Clean Architecture principles.

## Architecture

### Clean Architecture (4 Layers)

```
TotalChainEcommerceApiNet.sln
├── Domain          Entities, DTOs, repository interfaces, enums, settings models
├── Application     Business logic, service interfaces, mapping
├── Infrastructure  EF Core DbContext, repositories, email, auth, Stripe, middleware, background services
├── API             Controllers, Program.cs, middleware pipeline
├── UnitTests       xUnit + Moq (73 tests)
└── IntegrationTests WebApplicationFactory + SQLite in-memory (27 tests)
```

- **Domain** — No dependencies. Contains 16 entity records (Category, SubCategory, Reference, Product, Stock, Kardex, Cart, CartDetail, Order, OrderDetail, User, EmailQueue, AuditLog, NotificationQueue, Message, Shipment), DTOs, enums (MovementType, QueueStatus, ShipmentStatus, AuditAction), repository interfaces, and settings models.
- **Application** — Depends only on Domain. Defines service interfaces and implements business logic.
- **Infrastructure** — Depends on Application + Domain. Implements repositories (EF Core), DbContext with seed data, auth services (JWT, hashing), email queue with Brevo, Stripe payment integration, WhatsApp integration (OpenWA), geocoding (Nominatim OSM), auditing interceptor, background services (notifications, shipment status), and middleware (exception handling, request logging, rate limiting).
- **API** — Depends on Infrastructure + Application + Domain. Configures DI, JWT auth, CORS, Swagger, and the middleware pipeline. Entry point.

## Technical Decisions

### Single Domain Model
Shared domain model between API and Angular frontend. DTOs decouple internal entities from API contracts, allowing the frontend to consume only the data it needs via `ApiResponse<T>` wrapper.

### Common Repository Interfaces
Generic `IRepository<T>` with typed sub-interfaces per entity, providing consistent CRUD + specific query methods across all repositories.

### Database Selection
Multi-provider support via `appsettings.json` → `DatabaseSettings.Provider`. Choose: `SqlServer`, `MySQL`, `PostgreSQL`, or `SQLite`. In-memory SQLite used for integration tests.

Supported providers:
| Provider | Package |
|---|---|
| SqlServer | `Microsoft.EntityFrameworkCore.SqlServer` |
| MySQL | `Pomelo.EntityFrameworkCore.MySql` |
| PostgreSQL | `Npgsql.EntityFrameworkCore.PostgreSQL` |
| SQLite | `Microsoft.EntityFrameworkCore.Sqlite` |

### Entity ID Strategy
IDs use prefix + auto-increment strings (`cat`, `sub`, `ref`, `prod`, `stk`) except `Kardex.Id` (int), `Cart.IdCart` (int), `NotificationQueue.NotificationQueueId` (int), `Order.IdOrder` (int).

### Security
- **JWT** authentication with Bearer tokens (configurable via `JwtSettings`)
- Password hashing with `KeyDerivation.Pbkdf2` + random salt
- Role-based authorization (`Admin` role on management endpoints)
- `SecurityHelper` for input sanitization

### Stripe (Payment Gateway)
Integrated via `Stripe.net` v50.1.0. Creates checkout sessions, confirms payments, handles webhooks. Configurable via `StripeSettings` (SecretKey, PublishableKey, SuccessUrl, CancelUrl). CancelUrl includes `?orderId=` so frontend can clean up unpaid orders on cancel page.

### Brevo (Email)
Transactional email via Brevo API (v3 `smtp`). Email queue pattern stores pending emails in the database and processes them via background job. Configurable via `EmailConfiguration`. Low-stock email notifications use `IServiceScopeFactory` to avoid DbContext concurrency.

### WhatsApp (OpenWA)
WhatsApp notifications via self-hosted OpenWA API. `OpenWASessionService` manages QR-based session linking, `NotificationService` queues messages, `NotificationBackgroundService` polls every 15 seconds and sends pending notifications.

### Geocoding (Nominatim OSM)
Free geocoding via OpenStreetMap Nominatim API (no key required). `GeocodingService` resolves addresses to coordinates for shipment origin/destination mapping.

### Auditing
`AuditInterceptor` (EF Core `SaveChangesInterceptor`) automatically logs all entity changes to `AuditLogs` table, capturing old/new values, action type (`Create`/`Update`/`Delete`), actor identity, and timestamps.

### Background Services
| Service | Interval | Purpose |
|---|---|---|
| `NotificationBackgroundService` | 15s | Sends queued WhatsApp notifications |
| `ShipmentStatusBackgroundService` | 30s | Auto-advances shipment statuses (OutForDelivery → InTransit → Delivered) |

## Data Model

### Main Entities

```
Category ──╼ SubCategory ──╼ Reference ──╼ Product ──╼ Stock
                                               │
                                               ╞═╼ Kardex
                                               │
                          Cart ──╼ CartDetail ─┘
                            │
                            ╰── Order ──╼ OrderDetail ──╼ Shipment
                                    │
                                    ╰── Message (WhatsApp)
                                    ╰── NotificationQueue
```

| Entity | Key Properties |
|---|---|
| **Category** | `Id` (string PK), `Name`, `Description`, `IsActive`, `SubCategories` (nav) |
| **SubCategory** | `Id` (string PK), `Name`, `CategoryId` (FK), `Category` (nav), `References` (nav) |
| **Reference** | `Id` (string PK), `Name`, `SubCategoryId` (FK), `SubCategory` (nav), `Products` (nav) |
| **Product** | `Id` (string PK), `Code`, `Name`, `UnitPrice`, `CostPrice`, `MinStock`, `ReferenceId` (FK), `Stocks` (nav), `KardexEntries` (nav) |
| **Stock** | `Id` (string PK), `ProductId` (FK), `Quantity`, `Warehouse` |
| **Kardex** | `Id` (int PK), `ProductId` (FK), `MovementType` (enum), `Quantity`, `UnitCost`, `BalanceQuantity`, `BalanceCost`, `CreatedAt` |
| **Cart** | `IdCart` (int PK), `UserEmail` (FK, unique index `IX_Carts_UserEmail`), `TotalPrice`, `Enabled`, `CartDetails` (nav) |
| **CartDetail** | `IdCartDetail` (int PK), `CartId` (FK), `ProductId` (FK), `Amount`, `Price`, `Total` (computed) |
| **Order** | `IdOrder` (int PK), `OrderDate`, `PaymentMethod`, `Total`, `UserEmail` (FK), `CartId` (FK), `PaidAt` (DateTime?), `OrderDetails` (nav), `Shipments` (nav) |
| **User** | `Email` (string PK), `Name`, `Password`, `Role` (Admin/User), `Salt`, `CartId` (FK), `Address`, `PhoneNumber` |
| **EmailQueue** | `EmailQueueId` (int PK), `ToEmail`, `Subject`, `Body`, `SentAt`, `ErrorMessage` |
| **AuditLog** | `Id` (int PK), `EntityName`, `ActionType` (enum), `EntityId`, `OldValues`, `NewValues`, `ChangedBy`, `ChangedAt` |
| **NotificationQueue** | `NotificationQueueId` (int PK), `PhoneNumber`, `Message`, `ScheduledAt`, `SentAt`, `Status` (enum), `RetryCount`, `OrderId` (FK) |
| **Message** | `Id` (int PK), `OrderId` (FK), `PhoneNumber`, `Content`, `Direction`, `CreatedAt` |
| **Shipment** | `Id` (int PK), `OrderId` (FK), `TrackingNumber`, `Status` (enum), `OriginLatitude`, `OriginLongitude`, `DestinationLatitude`, `DestinationLongitude`, `CreatedAt` |

### Unique Cart Per User
`Carts.UserEmail` has a unique nonclustered index (`IX_Carts_UserEmail`). Each user may have only one cart row. When a cart is disabled after checkout, adding an item re-enables and clears the existing cart rather than creating a new row (avoids unique constraint violation).

## API Endpoints

All responses wrapped in `ApiResponse<T>`:
```json
{ "success": true, "data": {...}, "message": "...", "errors": [], "statusCode": 200, "timestamp": "..." }
```

### Auth (`api/Auth`)
| Method | Route | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register new user (requires `Name`) |
| POST | `/api/Auth/login` | Login, returns JWT token + user object with Name |

### Categories (`api/Categories`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/Categories` | List all (with `subCategoryCount`) |
| GET | `/api/Categories/{id}` | Get by ID |
| GET | `/api/Categories/search/{text}` | Search by name |
| GET | `/api/Categories/sorted?ascending=true` | Sorted by name |
| POST | `/api/Categories` | Create |
| PUT | `/api/Categories/{id}` | Update |
| DELETE | `/api/Categories/{id}` | Delete |

### SubCategories (`api/SubCategories`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/SubCategories` | List all |
| GET | `/api/SubCategories/{id}` | Get by ID |
| GET | `/api/SubCategories/by-category/{categoryId}` | Filter by category |
| GET | `/api/SubCategories/search/{text}` | Search by name |
| GET | `/api/SubCategories/sorted?ascending=true` | Sorted by name |
| POST | `/api/SubCategories` | Create |
| PUT | `/api/SubCategories/{id}` | Update |
| DELETE | `/api/SubCategories/{id}` | Delete |

### References (`api/References`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/References` | List all |
| GET | `/api/References/{id}` | Get by ID |
| GET | `/api/References/by-subcategory/{subCategoryId}` | Filter by subcategory |
| GET | `/api/References/search/{text}` | Search by name |
| GET | `/api/References/sorted?ascending=true` | Sorted by name |
| POST | `/api/References` | Create |
| PUT | `/api/References/{id}` | Update |
| DELETE | `/api/References/{id}` | Delete |

### Products (`api/Products`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/Products` | List all (includes stock, category chain) |
| GET | `/api/Products/{id}` | Get by ID |
| GET | `/api/Products/by-reference/{referenceId}` | Filter by reference |
| GET | `/api/Products/search/name/{text}` | Search by name |
| GET | `/api/Products/search/code/{code}` | Search by code |
| GET | `/api/Products/sorted?ascending=true` | Sorted by name |
| POST | `/api/Products` | Create (with `InitialStock`) |
| PUT | `/api/Products/{id}` | Update (with `Stock` quantity) |
| PATCH | `/api/Products/{id}/stock` | Update stock amount |
| DELETE | `/api/Products/{id}` | Delete |

> **Low-stock notification**: When `DecrementStock` drops a product's quantity at or below `MinStock`, the system queues an email alert to `EmailConfiguration.AdminEmail`. Uses `IServiceScopeFactory` to avoid DbContext concurrency.

### Carts (`api/Carts`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/Carts/{email}` | Get cart by user |
| GET | `/api/Carts` | List all carts |
| GET | `/api/Carts/{email}/details` | Get cart details |
| GET | `/api/Carts/{email}/count` | Get item count |
| GET | `/api/Carts/{email}/status` | Get enabled status |
| POST | `/api/Carts/{email}/items` | Add item (re-enables disabled cart) |
| PUT | `/api/Carts/{email}/items` | Update item amount |
| DELETE | `/api/Carts/{email}/items/{productId}` | Remove item |
| PATCH | `/api/Carts/{email}/disable` | Disable cart |
| PATCH | `/api/Carts/{email}/enable` | Enable cart |

### Orders (`api/Orders`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/Orders` | List all orders |
| GET | `/api/Orders/{email}` | List orders by user |
| POST | `/api/Orders/from-cart/{email}` | Create order from cart |
| POST | `/api/Orders/cancel/{id}` | Cancel order (unpaid only; `PaidAt` must be null) |

### Payment (`api/Payment`)
| Method | Route | Description |
|---|---|---|
| POST | `/api/Payment/create-checkout-session` | Create Stripe checkout session (CancelUrl includes `?orderId=`) |
| POST | `/api/Payment/confirm` | Confirm payment by session ID (sets `PaidAt`, creates shipment + pending cart) |
| POST | `/api/Payment/webhook` | Stripe webhook handler |

### Users (`api/Users`) — Admin only
| Method | Route | Description |
|---|---|---|
| GET | `/api/Users` | List all users (includes `Name`) |
| DELETE | `/api/Users/{email}` | Delete user |

### Kardex (`api/Kardex`) — Admin only
| Method | Route | Description |
|---|---|---|
| GET | `/api/Kardex` | List all movements (paginated, sorted) |
| POST | `/api/Kardex` | Register new movement |

### AuditLogs (`api/AuditLog`) — Admin only
| Method | Route | Description |
|---|---|---|
| GET | `/api/AuditLog` | List all audit log entries |

### WhatsApp Messages (`api/Messages`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/Messages?orderId={orderId}` | List messages (admin: all, user: by their order) |
| GET | `/api/Messages/session-status` | Check WhatsApp session status (admin only) |
| POST | `/api/Messages/link` | Link WhatsApp via QR (admin only) |
| POST | `/api/Messages` | Send manual WhatsApp message |

### Mails (`api/Mails`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/Mails?toEmail={email}&date={date}` | List emails (admin: all, user: filtered by their email) |
| POST | `/api/Mails` | Send a new email (admin only) |

### Shipments (`api/Shipments`)
| Method | Route | Description |
|---|---|---|
| GET | `/api/Shipments` | List all shipments |
| GET | `/api/Shipments/{id}` | Get shipment by ID |
| POST | `/api/Shipments` | Create shipment |
| PATCH | `/api/Shipments/{id}/status` | Update shipment status |
| DELETE | `/api/Shipments/{id}` | Delete shipment (admin) |

### EmailQueue (`api/EmailQueue`)
Endpoints hidden from Swagger via `[ApiExplorerSettings(IgnoreApi = true)]`.

## Seed Data

On startup (`EnsureCreated`, no `EnsureDeleted` — database persists across restarts):
- 2 categories (FIRST CATEGORY, SECOND CATEGORY)
- 3 subcategories (FIRST SUBCATEGORY, SECOND SUBCATEGORY, THIRD SUBCATEGORY)
- 3 references (FIRST REFERENCE, SECOND REFERENCE, THIRD REFERENCE)
- 3 products with stock: iPhone 15 Pro, Samsung Galaxy S24, Lenovo ThinkPad X1
- 2 users:
  - `luis@mail.com` / `123456` (Role: **Admin**, Name: "Admin")
  - `user@totalchain.com` / `user123` (Role: **User**, Name: "Test User")
- 2 carts (linked to each user)

## Configuration

### `appsettings.json`

```json
{
  "DatabaseSettings": {
    "Provider": "SqlServer",
    "ConnectionStrings": {
      "SqlServer": "Server=.;Database=TotalChainEcommerceDB;Trusted_Connection=True;TrustServerCertificate=True"
    }
  },
  "JwtSettings": {
    "Key": "your-256-bit-secret-key",
    "Issuer": "TotalChainEcommerceApiNet",
    "Audience": "TotalChainEcommerceApiNet",
    "ExpirationHours": 24
  },
  "StripeSettings": {
    "SecretKey": "sk_test_...",
    "PublishableKey": "pk_test_...",
    "SuccessUrl": "http://localhost:4200/payment/success",
    "CancelUrl": "http://localhost:4200/payment/cancel"
  },
  "EmailConfiguration": {
    "FromEmail": "noreply@totalchain.com",
    "BrevoApiKey": "your-brevo-api-key",
    "AdminEmail": "admin@totalchain.com"
  },
  "OpenWASettings": {
    "BaseUrl": "http://localhost:3000",
    "WebhookUrl": "http://localhost:5160/api/Messages/whatsapp",
    "SessionName": "totalchain-session",
    "ApiKey": "your-openwa-api-key"
  },
  "ShipmentSettings": {
    "OriginLatitude": 40.4235,
    "OriginLongitude": -3.5239,
    "OriginAddress": "Avda. José Garate, 11, Alcalá de Henares, Madrid"
  }
}
```

### CORS
Allowed origin: `http://localhost:4200` (Angular dev server). Configurable in `Program.cs`.

### Environment
In Development mode, Swagger is enabled and the database is auto-created via `EnsureCreated`. The app no longer calls `EnsureDeleted` on startup, preserving data across restarts.

## Running

### Prerequisites
- .NET 8 SDK
- SQL Server (or any supported database)

### Quick start (SQLite)
```bash
git clone <repo>
cd TotalChainEcommerceApiNet

# Edit appsettings.json → DatabaseSettings.Provider = "SQLite"

dotnet run --project TotalChainEcommerceApiNet.API
```

API starts at `http://localhost:5160`. Swagger UI at `http://localhost:5160/swagger/index.html`.

### Change database provider
Edit `appsettings.json`:
```json
"DatabaseSettings": {
  "Provider": "SqlServer",
  "ConnectionStrings": {
    "SqlServer": "Server=.;Database=TotalChainEcommerceDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

## Tests

### Unit Tests (73) — `xUnit` + `Moq` + `FluentAssertions`

| Test Class | Tests |
|---|---|
| `CategoryServiceTests` | 12 — CRUD, search, sort, exists |
| `SubCategoryServiceTests` | 13 — CRUD, search, filter by category |
| `ReferenceServiceTests` | 14 — CRUD, search, filter, exists |
| `ProductServiceTests` | 14 — CRUD, search by name/code, stock operations |
| `UserServiceTests` | 12 — CRUD, login, change password |
| `TokenServiceTests` | 7 — token generation, validation, email extraction |

```bash
dotnet test TotalChainEcommerceApiNet.UnitTests
```

### Integration Tests (27) — `WebApplicationFactory<Program>` + SQLite in-memory

| Test Class | Tests |
|---|---|
| `CategoriesControllerTests` | 10 — CRUD, search, self-contained |
| `ProductsControllerTests` | 11 — CRUD, search by name/code, self-contained |
| `AuthControllerTests` | 5 — register, login |

```bash
dotnet test TotalChainEcommerceApiNet.IntegrationTests
```

Integration tests use `CustomWebApplicationFactory` with isolated SQLite in-memory database per test class. Each test creates its own data (no reliance on seed order).

## Tech Stack

| Category | Technology |
|---|---|
| Framework | .NET 8 |
| Architecture | Clean Architecture / DDD |
| ORM | Entity Framework Core 8 |
| Databases | SQL Server, MySQL, PostgreSQL, SQLite |
| Auth | JWT Bearer (Microsoft.AspNetCore.Authentication.JwtBearer) |
| Payment | Stripe.net 50 |
| Email | Brevo (SendinBlue) SMTP |
| WhatsApp | OpenWA (self-hosted) |
| Geocoding | Nominatim OpenStreetMap |
| Testing | xUnit, Moq, FluentAssertions, Microsoft.AspNetCore.Mvc.Testing |
| API Docs | Swashbuckle / Swagger |
| Auditing | EF Core SaveChangesInterceptor |
| Background Jobs | `IHostedService` (NotificationBackgroundService, ShipmentStatusBackgroundService) |
| Middleware | Exception handling, request logging, rate limiting |

## Screenshots
<img src="img/01.png" width="90%" alt="01">
<img src="img/02.png" width="90%" alt="02">
<img src="img/03.png" width="90%" alt="03">
<img src="img/04.png" width="90%" alt="04">

### Database Relationship Diagram

<kbd>
  <img src="img/TotalChainEcommerceBD.png" width="50%" alt="TotalChainEcommerceBD">
</kbd>

[DeepWiki moraisLuismNet/TotalChainEcommerceApiNet](https://deepwiki.com/moraisLuismNet/TotalChainEcommerceApiNet)
