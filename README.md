# TotalChainEcommerceApiNetAngular

Full-stack ecommerce platform with a .NET 8 Web API (Clean Architecture) and Angular 20 SPA, containerized with Docker.

## Architecture

```
┌─────────────────────┐      ┌──────────────────────┐      ┌─────────────────┐
│  Angular 20 (nginx) │ ───> │  .NET 8 Web API      │ ───> │  SQL Server     │
│  Port 4200          │      │  Port 5265           │      │  Port 1433      │
│                     │      │                      │      └─────────────────┘
│  PrimeNG + Bootstrap│      │  15 Controllers      │      ┌─────────────────┐
│  25+ Pages          │      │  83 Endpoints        │ ───> │  OpenWA         │
└─────────────────────┘      │  Clean Architecture  │      │  Port 2785      │
                             └──────────────────────┘      │  WhatsApp       │
                                                           └─────────────────┘
```

Requests from the browser go to nginx (port 4200), which proxies `/api/` and `/Uploads/` to the .NET API container. The API connects to SQL Server and the OpenWA WhatsApp gateway via Docker's internal network.

---

## Tech Stack

| Category | Frontend | Backend |
|---|---|---|
| Framework | Angular 20 (Standalone Components) | .NET 8 |
| UI | PrimeNG 17, Bootstrap 5.3 | Swagger (Swashbuckle) |
| Auth | JWT (jwt-decode) | JWT Bearer + PBKDF2 hashing |
| Payments | Stripe Checkout (redirect) | Stripe.net 50 |
| Maps | Leaflet 1.9 | Nominatim OSM Geocoding |
| Database | — | EF Core 8 (SQL Server, MySQL, PostgreSQL, SQLite) |
| Messaging | — | OpenWA (WhatsApp), Brevo (Email) |
| Container | Docker + nginx | Docker (SDK 8.0 / ASP.NET 8.0) |

## Quick Start

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Git
- Bash (Git Bash on Windows, or WSL)

### One-Command Start

```bash
./start.sh
```

This script:
1. Starts OpenWA (WhatsApp gateway) if not already running
2. Builds and starts all containers (SQL Server, .NET API, Angular)
3. Waits for the API to be ready
4. Opens `http://localhost:4200` in your browser

### Or using Docker Compose directly

```bash
docker compose up -d --build
```

Services are available at:
- **Angular SPA:** http://localhost:4200
- **.NET API:** http://localhost:5265
- **Swagger UI:** http://localhost:5265/swagger
- **SQL Server:** localhost:1433 (SA password: `YourStrongPassword123!`)

## Default Credentials

| Role | Email | Password |
|---|---|---|
| Admin | luis@mail.com | 123456 |
| User | user@totalchain.com | user123 |

## Services

| Service | Container | Port | Description |
|---|---|---|---|
| `totalchainecommerceangular` | nginx | 4200 | Angular SPA + API proxy |
| `totalchainecommerceapi` | ASP.NET 8 | 5265 | REST API (Clean Architecture) |
| `sqlserver` | SQL Server 2022 | 1433 | Database |

## Frontend Pages

### Public
- Product catalog with hierarchical navigation (Category → SubCategory → Reference → Product)
- Shopping cart with stock sync
- Stripe Checkout payment flow
- Order history with detail expansion
- Shipment tracking with progress bar + Leaflet map

### Admin
- CRUD management for Categories, SubCategories, References, Products
- Cart oversight (view all carts, enable/disable)
- Order management (view all orders, search/filter)
- User management (list, delete)
- Kardex stock movement tracking with manual entry
- Audit log viewer
- WhatsApp message queue + QR session linking
- Email queue viewer with delivery status
- Shipment management with map visualization

## API Endpoints

All responses wrapped in `ApiResponse<T>`:
```json
{ "success": true, "data": {...}, "message": "...", "errors": [], "statusCode": 200 }
```

| Controller | Endpoints |
|---|---|
| `Auth` | Register, Login |
| `Categories` | CRUD, search, sort |
| `SubCategories` | CRUD, filter by category, search, sort |
| `References` | CRUD, filter by subcategory, search, sort |
| `Products` | CRUD, search by name/code, stock operations, sort |
| `Carts` | Get/update/disable/enable cart, add/remove items, count |
| `Orders` | List, create from cart, cancel |
| `Payment` | Stripe checkout session, confirm, webhook |
| `Users` (admin) | List, delete |
| `Kardex` (admin) | List movements, register new |
| `AuditLog` (admin) | List all audit entries |
| `Messages` | List WhatsApp messages, session status, link QR, send |
| `Mails` | List/send emails |
| `Shipments` | CRUD, update status |
| `EmailQueue` | Internal (hidden from Swagger) |

See [Backend README](TotalChainEcommerceApiNet/README.md) for full endpoint details.

## Project Structure

```
TotalChainEcommerceApiNetAngular/
├── start.sh                          # One-command launcher
├── docker-compose.yml                # Main compose (API + Angular + SQL Server)
├── TotalChainEcommerceApiNet/        # .NET 8 Backend
│   ├── Dockerfile
│   ├── NuGet.config
│   ├── TotalChainEcommerceApiNet.sln
│   ├── Domain/                       # Entities, DTOs, interfaces, enums
│   ├── Application/                  # Business logic, service interfaces
│   ├── Infrastructure/               # EF Core, repos, auth, email, Stripe, middleware
│   ├── API/                          # Controllers, Program.cs, middleware pipeline
│   ├── UnitTests/                    # xUnit + Moq (73 tests)
│   └── IntegrationTests/             # WebApplicationFactory + SQLite (27 tests)
├── TotalChainEcommerceAngular/       # Angular 20 Frontend
│   ├── Dockerfile
│   ├── nginx.conf                    # Nginx config with /api/ proxy
│   ├── angular.json
│   └── src/
│       ├── app/                      # Components, services, guards
│       └── environments/             # Environment config (API URL, Stripe key)
└── OpenWA/                           # WhatsApp gateway (auto-cloned by start.sh)
```

## External Integrations

### Stripe (Payments)
Checkout session creation → redirect to Stripe → webhook confirmation → order finalization (`PaidAt` set, shipment created). Cancel URL includes `?orderId=` for frontend cleanup.

### OpenWA (WhatsApp)
Self-hosted WhatsApp gateway. QR-based session linking via admin UI. Sends shipment status notifications via background service (15s polling).

### Brevo / Sendinblue (Email)
Transactional email via Brevo API. Email queue pattern with database persistence. Low-stock alerts sent to admin email. Background processing via `IHostedService`.

## Database

### Default
SQL Server 2022 via Docker. Database `TotalChainEcommerceDb` auto-created on startup via `EnsureCreated()` with seed data (categories, subcategories, references, products, stocks, users, carts).

### Supported Providers
Switch via `appsettings.json` → `DatabaseSettings.Provider`:
- `SqlServer` — `Microsoft.EntityFrameworkCore.SqlServer`
- `MySQL` — `Pomelo.EntityFrameworkCore.MySql`
- `PostgreSQL` — `Npgsql.EntityFrameworkCore.PostgreSQL`
- `SQLite` — `Microsoft.EntityFrameworkCore.Sqlite`

## Environment Variables (Docker)

Variable set in `docker-compose.yml`:

| Variable | Purpose |
|---|---|
| `DatabaseSettings__ConnectionStrings__SqlServer` | SQL Server connection string |
| `DatabaseSettings__Provider` | Database provider (default: `SqlServer`) |
| `ConnectionStrings__SqlServer` | *(legacy — no longer read)* |
| `OpenWA__BaseUrl` | OpenWA API base URL |
| `OpenWA__ApiKey` | OpenWA API key |

## Local Development

### Backend
```bash
cd TotalChainEcommerceApiNet
dotnet run --project TotalChainEcommerceApiNet.API
# API at http://localhost:5160, Swagger at /swagger
```

### Frontend
```bash
cd TotalChainEcommerceAngular
npm install
ng serve
# Dev server at http://localhost:4200 (proxies to API via environment.ts)
```

## Screenshots

### Backend (Swagger)

<img src="TotalChainEcommerceApiNet/img/01.png" width="90%" alt="01">
<img src="TotalChainEcommerceApiNet/img/02.png" width="90%" alt="02">
<img src="TotalChainEcommerceApiNet/img/03.png" width="90%" alt="03">
<img src="TotalChainEcommerceApiNet/img/04.png" width="90%" alt="04">

### Frontend

| | | |
| :---: | :---: | :---: |
| <kbd><img src="TotalChainEcommerceAngular/img/01.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_01"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/02.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_02"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/03.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_03"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/04.png" width="80%" height="90%" alt="TotalChainEcommerceAngular_04"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/05.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_05"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/06.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_06"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/07.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_07"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/08.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_08"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/09.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_09"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/10.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_10"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/11.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_11"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/12.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_12"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/13.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_13"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/14.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_14"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/15.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_15"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/16.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_16"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/17.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_17"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/18.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_18"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/19.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_19"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/20.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_20"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/21.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_21"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/22.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_22"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/23.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_23"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/24.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_24"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/25.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_25"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/26.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_26"></kbd> | <kbd><img src="TotalChainEcommerceAngular/img/27.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_27"></kbd> |
| <kbd><img src="TotalChainEcommerceAngular/img/28.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_28"></kbd> | 
 

## Links

- [Frontend Documentation](TotalChainEcommerceAngular/README.md)
- [Backend Documentation](TotalChainEcommerceApiNet/README.md)
- [OpenWA Gateway](https://github.com/rmyndharis/OpenWA)
- [DeepWiki Project Page](https://deepwiki.com/moraisLuismNet/TotalChainEcommerceApiNetAngular)

---

Developed by [moraisLuismNet](https://github.com/moraisLuismNet)
