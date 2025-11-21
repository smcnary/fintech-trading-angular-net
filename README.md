# Phoenix Trade

A retail and institutional trading platform built with .NET Core and Angular, designed for high-volume market data processing and low-latency order execution.

## 1. Overview

**System Name:** Phoenix Trade (placeholder)

**Domain:** Retail / Institutional Trading Platform

**Stack:**
- **Backend:** .NET Core (ASP.NET Core Web API)
- **Frontend:** Angular (SPA)
- **Database:** PostgreSQL

### Core Capabilities

- User onboarding & KYC integration
- Wallet/account management & balances
- Market data display (quotes, depth, OHLC)
- Order entry, modification, cancellation
- Trade execution & order book integration
- Risk checks (pre-trade & basic post-trade)
- Reporting & audit logs

---

## 2. Goals & Non-Goals

### Goals

- Support high-volume read traffic (market data, order books)
- Low-latency order submission (< 100–200 ms app-side under normal load)
- Strong security: auth, authorization, audit, encryption
- Modular, cloud-ready, containerized deployment

### Non-Goals (for v1)

- Full-fledged risk engine with complex VaR, Monte Carlo
- Multi-asset exotic products (focus on spot/equities/basic derivatives first)
- Internal matching engine (may integrate with broker/exchange APIs)

---

## 3. High-Level Architecture

```
[ Angular SPA ]  <---HTTPS--->  [ API Gateway / BFF (.NET Core) ]
                                        |
          --------------------------------------------------------
          |             |                 |            |         |
   [User & Auth]   [Trading API]    [Market Data]  [Risk]  [Reporting]
          |             |                 |            |         |
                            [ PostgreSQL Cluster ]
                                  |
                           [ Message Broker ]
                            (e.g. Kafka/RabbitMQ)
                                  |
                        [External Broker/Exchange APIs]
```

### Key Architectural Concepts

- **Backend:** Microservices or modular monolith (start modular monolith, ready to split into services)
- **Frontend:** Angular SPA using REST/SignalR/WebSockets for data
- **Database:** PostgreSQL as primary transactional store
- **Message Broker:** Optional for async processing (fills, risk calc, notifications)
- **External Integrations:**
  - Market data feeds
  - Execution/broker APIs (FIX/REST/other)

---

## 4. Technology Stack

### Backend (.NET Core)

- **Runtime:** .NET 8+ (ASP.NET Core Web API)
- **Style:** Clean Architecture / Hexagonal
- **ORM:** Entity Framework Core (with migrations)
- **Auth:** ASP.NET Core Identity + OpenIddict / IdentityServer or external IdP (OIDC / OAuth2)
- **Real-time:** SignalR for streaming orders/fills/market data
- **Validation:** FluentValidation or built-in data annotations
- **Testing:** xUnit / NUnit, FluentAssertions, integration tests via WebApplicationFactory

### Frontend (Angular)

- **Angular:** 16+
- **Language:** TypeScript
- **UI:** Angular Material / Tailwind / custom component lib
- **State:** NgRx / NGXS or simple services + RxJS initially
- **Routing:** Angular Router
- **Real-time:** SignalR or native WebSocket client for market streams
- **Testing:** Jasmine/Karma + Cypress/Playwright for E2E

### Database (PostgreSQL)

- **Version:** PostgreSQL 14+
- **Schema Management:** EF migrations + Flyway/Liquibase optional
- **Features:**
  - JSONB for flexible fields (e.g. external payloads)
  - Partitioning for high-volume tables (orders, trades, logs)
  - Row-level security if needed

### Infrastructure

- **Containerization:** Docker
- **Orchestration:** Kubernetes or Azure Kubernetes Service / AWS EKS
- **CI/CD:** GitHub Actions / Azure DevOps Pipelines / GitLab CI
- **Observability:**
  - **Logging:** Serilog -> Elasticsearch / Cloud native logs
  - **Metrics:** Prometheus + Grafana or cloud equivalent
  - **Tracing:** OpenTelemetry

---

## 5. Backend Services / Modules

These can be implemented as separate projects in a .NET solution or as separate microservices later.

### 1. Identity & Access Service

- User registration, login, logout
- MFA (TOTP/SMS/email)
- Roles & permissions (e.g. Admin, Trader, ReadOnly)
- Session management & token issuance (JWTs)

### 2. Customer & KYC Service

- Customer profiles
- KYC status, documents, verification results
- Integration with external KYC providers via REST

### 3. Account & Wallet Service

- Trading accounts and sub-accounts
- Balances per currency/instrument
- Deposit/withdrawal requests (integration with payment rails)

### 4. Market Data Service

- Subscribe to external feeds
- Normalize quotes, trades, OHLC
- Cache latest quotes in memory / Redis
- Push updates to frontend via SignalR

### 5. Order Management Service (OMS)

- Order creation, validation, routing
- **Order Types:** Market, Limit, Stop, Stop-Limit
- **Time in Force:** DAY, IOC, FOK, GTC
- **Order Lifecycle:** New → Partially Filled → Filled → Cancelled → Rejected
- Integrate with broker/exchange APIs (FIX/REST)

### 6. Risk & Limits Service

- **Pre-trade Checks:**
  - Max order size, max daily volume
  - Position/Exposure limits per symbol/account
  - Simple margin calculations (if leveraged products)
  - Logging of risk check reasons

### 7. Reporting & Audit Service

- Trade confirms & account statements
- Activity logs (login, order, config changes)
- CSV/Excel exports
- APIs for BI tools

---

## 6. Data Model (Core Tables)

High-level overview, not exhaustive.

### 6.1 Users & Security

#### `users`
- `id` (UUID, PK)
- `username` (unique)
- `email`
- `password_hash`
- `status` (Active, Locked, PendingKyc)
- `created_at`, `updated_at`

#### `roles`
- `id` (PK)
- `name` (Admin, Trader, ReadOnly)

#### `user_roles`
- `user_id` (FK users)
- `role_id` (FK roles)

#### `audit_logs`
- `id` (PK)
- `user_id` (nullable)
- `action_type` (Login, PlaceOrder, UpdateProfile, etc.)
- `entity_type` (Order, Account, User, etc.)
- `entity_id`
- `details` (JSONB)
- `created_at`

### 6.2 Customers & Accounts

#### `customers`
- `id` (PK)
- `user_id` (FK users)
- `first_name`, `last_name`
- `date_of_birth`
- `country`
- `kyc_status` (Pending, Approved, Rejected)
- `created_at`, `updated_at`

#### `accounts`
- `id` (PK)
- `customer_id` (FK customers)
- `account_number` (unique)
- `base_currency` (e.g. USD)
- `status` (Active, Suspended, Closed)
- `created_at`, `updated_at`

#### `balances`
- `id` (PK)
- `account_id` (FK accounts)
- `currency`
- `available`
- `locked`
- `updated_at`

### 6.3 Instruments & Market Data

#### `instruments`
- `id` (PK)
- `symbol` (e.g. AAPL, BTCUSD)
- `name`
- `type` (Equity, FX, Crypto, Derivative)
- `tick_size`
- `lot_size`
- `status` (Active/Inactive)

#### `quotes`
- `id` (PK)
- `instrument_id` (FK instruments)
- `bid_price`, `bid_size`
- `ask_price`, `ask_size`
- `last_trade_price`
- `last_update` (timestamp)

*Optionally, historical market data tables, often partitioned.*

### 6.4 Orders & Trades

#### `orders`
- `id` (PK)
- `external_order_id` (nullable, from broker)
- `account_id` (FK accounts)
- `instrument_id` (FK instruments)
- `side` (Buy/Sell)
- `type` (Market/Limit/Stop/etc.)
- `price` (nullable for Market)
- `quantity`
- `filled_quantity`
- `status` (New, PartiallyFilled, Filled, Cancelled, Rejected)
- `time_in_force`
- `created_at`, `updated_at`
- `reject_reason` (nullable)
- `metadata` (JSONB)

#### `trades`
- `id` (PK)
- `order_id` (FK orders)
- `external_trade_id` (nullable)
- `instrument_id`
- `account_id`
- `side`
- `price`
- `quantity`
- `trade_time`

#### `risk_limits`
- `id` (PK)
- `account_id` (FK accounts)
- `instrument_id` (nullable)
- `max_notional`
- `max_position_size`
- `max_daily_volume`
- `is_active`

---

## 7. API Design (Sample Endpoints)

**Base URL:** `/api/v1`

### 7.1 Auth

- `POST /auth/register`
- `POST /auth/login`
- `POST /auth/refresh`
- `POST /auth/logout`
- `POST /auth/mfa/verify`

**Example:** `POST /auth/login`

### 7.2 Accounts & Balances

- `GET /accounts` (current user's accounts)
- `GET /accounts/{id}`
- `GET /accounts/{id}/balances`
- `GET /accounts/{id}/positions`
- `POST /accounts/{id}/deposit-requests`
- `POST /accounts/{id}/withdrawal-requests`

### 7.3 Market Data

- `GET /instruments`
- `GET /instruments/{id}`
- `GET /instruments/{id}/quote`
- `GET /instruments/{id}/ohlc?from=&to=&interval=1m`

**Real-time:**
- **SignalR Hub:** `/hubs/market`
- **Method:** `SubscribeInstrument(symbol)`
- **Server pushes:** `QuoteUpdate` messages

### 7.4 Orders

- `GET /orders?accountId=&status=&instrument=&from=&to=`
- `GET /orders/{id}`
- `POST /orders`
- `PUT /orders/{id}` (amend allowed fields)
- `DELETE /orders/{id}` (cancel)

---

## Getting Started

### Prerequisites

- .NET 8 SDK or later
- Node.js 18+ and npm/yarn
- PostgreSQL 14+
- Docker (optional, for containerized deployment)

### Installation

*Installation instructions will be added as the project is developed.*

### Development

*Development setup instructions will be added as the project is developed.*

---

## License

*License information to be added.*

---

## Contributing

*Contributing guidelines to be added.*

