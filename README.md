# CRM System API

A RESTful CRM backend built with **ASP.NET Core (.NET 10)**, **Entity Framework Core** and **SQL Server**. It manages companies, contacts, sales opportunities, interactions and tasks, with JWT authentication, role-based access and a dashboard with sales metrics.

> Part of a larger project: a Web (MVC) client will consume this API. *(coming soon)*

![Swagger overview](docs/images/swagger-overview.png)

## Features

- JWT authentication with two roles: **Gestor** (manager) and **Comercial** (sales rep)
- Role-based data access: managers see everything, sales reps see only their own data
- Full CRUD for Companies, Contacts, Opportunities, Interactions, Tasks, Areas and Stages
- Soft delete (`IsActive`) and an `includeInactive` filter restricted to managers
- Dashboard with KPIs, pipeline, closing-soon deals, tasks, recent activity and per-user performance
- User management (list, details, activate/deactivate) for managers
- Global exception-handling middleware with a consistent JSON error response
- DTOs with validation, CORS configuration and Swagger/OpenAPI documentation

## Tech stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core Web API (.NET 10) |
| Data access | Entity Framework Core (Code First, migrations) |
| Database | SQL Server |
| Auth | JWT Bearer, password hashing |
| Docs | Swagger / OpenAPI |

## Architecture

```
CRMSystem.API
├── Controllers      # HTTP endpoints
├── DTOs             # Request/response models (per feature)
├── Models           # EF Core entities
├── Data             # DbContext and migrations
└── Middleware       # Global exception handling
```

## Database

![Database overview](docs/images/database-overview.png)

```mermaid
erDiagram
    Roles ||--o{ Users : "RoleId"
    Areas ||--o{ Companies : "AreaId"
    Users ||--o{ Companies : "OwnerId"
    Companies ||--o{ Contacts : "CompanyId"
    Companies ||--o{ Opportunities : "CompanyId"
    Contacts |o--o{ Opportunities : "ContactId"
    Users ||--o{ Opportunities : "OwnerId"
    Stages ||--o{ Opportunities : "StageId"
    Companies ||--o{ Interactions : "CompanyId"
    Contacts |o--o{ Interactions : "ContactId"
    Opportunities |o--o{ Interactions : "OpportunityId"
    Users ||--o{ Interactions : "UserId"
    InteractionTypes ||--o{ Interactions : "InteractionTypeId"
    Users ||--o{ Tasks : "AssignedToId"
    Companies |o--o{ Tasks : "CompanyId"
    Opportunities |o--o{ Tasks : "OpportunityId"
```

Full column-level documentation: [docs/modelo-de-dados.md](docs/modelo-de-dados.md).

## API overview

| Controller | Purpose | Access |
|---|---|---|
| `Auth` | Login, returns a JWT | Public |
| `Companies` | Manage companies | Authenticated |
| `Contacts` | Manage contacts | Authenticated |
| `Opportunities` | Manage sales opportunities | Authenticated |
| `Interactions` | Log calls, meetings, emails | Authenticated |
| `InteractionTypes` | Interaction types | Authenticated |
| `Tasks` | Manage tasks | Authenticated |
| `Areas` | Business areas | Authenticated |
| `Stages` | Pipeline stages | Authenticated |
| `Users` | List users, change status | Gestor only |
| `Dashboard` | Sales metrics | Authenticated (`ByUser`: Gestor only) |

Open `/swagger` when the API is running for the full, interactive list of endpoints.

### Authentication

Call `POST /api/Auth/login`, copy the token and click **Authorize** in Swagger.

![Login](docs/images/swagger-login.jpeg)

### Access rules

- **Gestor**: sees all companies, opportunities, interactions and tasks.
- **Comercial**: sees only their own data.
- A manager cannot deactivate their own account.

### Dashboard

| Endpoint | Returns |
|---|---|
| `GET /api/Dashboard/KPIs` | Open amount, won amount, conversion rate, overdue tasks |
| `GET /api/Dashboard/Pipeline` | Count and total amount per stage |
| `GET /api/Dashboard/ClosingSoon` | Opportunities about to close |
| `GET /api/Dashboard/MyTasks` | Pending tasks |
| `GET /api/Dashboard/RecentActivity` | Latest 5 interactions |
| `GET /api/Dashboard/ByUser` | Performance per user (Gestor only) |

Conversion rate = won / (won + lost) × 100, rounded to 2 decimals.

![KPIs](docs/images/swagger-kpis.png)
![Pipeline](docs/images/swagger-pipeline.png)

### Error handling

Unhandled exceptions are caught by a global middleware, logged, and returned as:

```json
{ "message": "Ocorreu um erro inesperado. Tente novamente mais tarde." }
```

with HTTP status `500`.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (or SQL Server Express)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Setup

```bash
git clone https://github.com/gabrieldias008/crm-system.git
cd crm-system/CRMSystem
```

1. Set the connection string in `appsettings.json` (`ConnectionStrings`).
2. Store the JWT key with user secrets (never commit it):

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<a-long-random-secret>"
```

3. Create the database:

```bash
dotnet ef database update
```

4. Run the API:

```bash
dotnet run
```

Swagger is available at `https://localhost:7043/swagger`.

## Known limitations

- A deactivated user's JWT stays valid until it expires.
- Stage ids for "won" and "lost" are fixed values in the dashboard code.

## Roadmap

- [x] REST API with authentication and roles
- [x] Global error handling
- [x] Users management
- [x] Dashboard
- [ ] Web (MVC) client
- [ ] Pagination
- [ ] Service layer refactor
- [ ] Unit tests (xUnit)

## Author

**Gabriel Dias** — diaspessoal08@gmail.com
