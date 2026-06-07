# TotalChainEcommerceAngular

Frontend SPA for TotalChainEcommerce, built with Angular 20, PrimeNG 17, and Bootstrap 5.

## Key Features

### For General Users
- **Product Catalog** — Browse hierarchical categories, subcategories, references, and products with search and pagination.
- **Shopping Cart** — Add/remove products, update quantities, real-time stock tracking with cross-component sync.
- **Stripe Payment** — Full checkout flow: create order, redirect to Stripe Checkout, confirm payment on return.
- **Order History** — View past orders with expandable detail lines.
- **WhatsApp Notifications** — Receive automated shipment status updates via WhatsApp.
- **Email Notifications** — Receive order confirmations and shipment updates via email.
- **Shipment Tracking** — View shipment status with progress bar and interactive Leaflet map showing origin, destination and current package position.
- **Responsive Design** — Mobile-first layout with adaptive navbar and table resizing.

### For Administrators
- **CRUD Management** — Full create/read/update/delete for categories, subcategories, references, and products.
- **Cart Oversight** — View all user carts and their details; enable/disable carts.
- **Order Management** — View all orders across users with search by email, ID, payment method, or date.
- **User Management** — List and delete registered users.
- **Kardex** — Track stock movements with PrimeNG table, pagination, sorting, search, and manual movement entry.
- **Audit Logs** — View entity change history captured by the AuditInterceptor with role-based access.
- **WhatsApp Messages** — View queued and sent WhatsApp notifications; connect WhatsApp session via QR code.
- **Email Messages** — View queued and sent emails with delivery status.
- **Shipment Management** — View all shipments with tracking numbers, statuses, and map visualization.

## Technology Stack

| Category | Technology |
|---|---|
| Framework | Angular 20 (Standalone Components) |
| UI Library | PrimeNG 17 (Table, Dialog, ConfirmDialog, InputNumber, Button, Tooltip, Toast, Messages) |
| CSS | Bootstrap 5.3.3, custom CSS |
| Icons | PrimeIcons 7, Bootstrap Icons |
| Auth | JWT (jwt-decode for client-side token parsing) |
| State Mgmt | RxJS BehaviorSubject (CartService, UserService, StockService) |
| Payments | Stripe Checkout (redirect flow) |
| Maps | Leaflet 1.9.4 (CDN) with geocoded origin/destination markers |
| Storage | sessionStorage (user session), localStorage (per-user cart cache) |
| Build | Angular CLI 20 + Vite/esbuild |
| Forms | Template-driven forms with PrimeNG inputs |

## Project Structure

```
src/
├── app/
│   ├── app.component.ts/html          # Root: <app-navbar> + <router-outlet>
│   ├── app.routes.ts                  # All routes (lazy-loaded)
│   ├── guards/
│   │   └── auth-guard.service.ts      # JWT decode, role check, token retrieval
│   ├── interfaces/                    # IApiResponse, ILogin, IRegister, IUserSession, IMessage
│   ├── services/
│   │   ├── app.service.ts             # Auth endpoints (login, register)
│   │   └── user.service.ts            # User state (email, name, role, isAdmin, role$ observable)
│   ├── shared/
│   │   ├── navbar/                    # Dynamic navbar (guest/user/admin menus)
│   │   ├── login/                     # Login form
│   │   ├── register/                  # Registration form w/ Name field + password strength
│   │   ├── footer/                    # Application footer
│   │   └── utils/
│   │       └── api-response.utils.ts  # ApiResponseUtils (extractData, extractItem)
│   └── ecommerce/
│       ├── ecommerce.component.*      # Shell: router-outlet + responsive logic (OnPush)
│       ├── ecommerce.interface.ts     # Domain interfaces (ICart, IProduct, IOrder, IAuditLog,
│       │                              #   IKardexMovement, IMessage, IMailMessage, IShipment, etc.)
│       ├── services/                  # 14 services (categories, subcategories, references,
│       │                              #   products, stock, cart, cart-detail, order, users,
│       │                              #   audit-logs, kardex, messages, mails, shipments)
│       ├── categories/                # Admin CRUD
│       ├── subcategories/             # Admin CRUD
│       ├── references/                # Admin CRUD
│       ├── products/                  # Admin CRUD (delete disabled when stock ≠ 0)
│       ├── list-categories/           # Public browsing
│       ├── list-subcategories/        # Public browsing
│       ├── list-references/           # Public browsing
│       ├── list-products/             # Public browsing + cart actions
│       ├── carts/                     # Cart management (admin filtered, expandable details)
│       ├── cart-details/              # Cart details + total/price column styling + Stripe checkout
│       ├── orders/                    # User orders
│       ├── admin-orders/              # Admin orders
│       ├── users/                     # Admin user management
│       ├── audit-logs/                # Admin audit log viewer (role-based columns)
│       ├── kardex/                    # Stock movement tracking w/ New Movement dialog
│       ├── messages/                  # WhatsApp messages + QR session linking (admin)
│       ├── mails/                     # Email queue viewer (role-based columns)
│       ├── shipments/                 # Shipment tracking w/ progress bar + Leaflet map
│       ├── payment-success/           # Stripe success landing (ChangeDetectorRef for OnPush)
│       └── payment-cancel/            # Stripe cancel landing + order cancellation
├── environments/
│   ├── environment.ts                 # API URL, Stripe key (production)
│   └── environment.development.ts     # API URL, Stripe key (development)
```

## Setup & Installation

### Prerequisites
- Node.js 18+
- npm 9+
- Backend API running at `http://localhost:5160` (see TotalChainEcommerceApiNet)

### Installation

```bash
git clone <repo>
cd TotalChainEcommerceAngular
npm install
```

### Configuration

Edit `src/environments/environment.ts` and `src/environments/environment.development.ts`:

```typescript
export const environment = {
  urlAPI: "http://localhost:5160/api/",
  stripePublishableKey: "pk_test_..."
};
```

## Running

```bash
ng serve
```

Dev server starts at `http://localhost:4200`. The API must be running on port 5160.

## Screenshots

| | | |
| :---: | :---: | :---: |
| <kbd><img src="img/01.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_01"></kbd> | <kbd><img src="img/02.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_02"></kbd> | <kbd><img src="img/03.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_03"></kbd> |
| <kbd><img src="img/04.png" width="80%" height="90%" alt="TotalChainEcommerceAngular_04"></kbd> | <kbd><img src="img/05.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_05"></kbd> | <kbd><img src="img/06.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_06"></kbd> |
| <kbd><img src="img/07.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_07"></kbd> | <kbd><img src="img/08.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_08"></kbd> | <kbd><img src="img/09.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_09"></kbd> |
| <kbd><img src="img/10.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_10"></kbd> | <kbd><img src="img/11.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_11"></kbd> | <kbd><img src="img/12.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_12"></kbd> |
| <kbd><img src="img/13.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_13"></kbd> | <kbd><img src="img/14.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_14"></kbd> | <kbd><img src="img/15.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_15"></kbd> |
| <kbd><img src="img/16.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_16"></kbd> | <kbd><img src="img/17.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_17"></kbd> | <kbd><img src="img/18.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_18"></kbd> |
| <kbd><img src="img/19.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_19"></kbd> | <kbd><img src="img/20.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_20"></kbd> | <kbd><img src="img/21.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_21"></kbd> |
| <kbd><img src="img/22.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_22"></kbd> | <kbd><img src="img/23.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_23"></kbd> | <kbd><img src="img/24.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_24"></kbd> |
| <kbd><img src="img/25.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_25"></kbd> | <kbd><img src="img/26.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_26"></kbd> | <kbd><img src="img/27.png" width="60%" height="90%" alt="TotalChainEcommerceAngular_27"></kbd> |
| <kbd><img src="img/28.png" width="90%" height="90%" alt="TotalChainEcommerceAngular_28"></kbd> | 
 
[DeepWiki moraisLuismNet/TotalChainEcommerceAngular](https://deepwiki.com/moraisLuismNet/TotalChainEcommerceAngular)
