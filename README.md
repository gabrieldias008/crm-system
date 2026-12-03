# \# CRM System API

# &#x20;

# A RESTful CRM backend built with \*\*ASP.NET Core (.NET 10)\*\*, \*\*Entity Framework Core\*\* and \*\*SQL Server\*\*. It manages companies, contacts, sales opportunities, interactions and tasks, with JWT authentication, role-based access and a dashboard with sales metrics.

# &#x20;

# > Part of a larger project: a Web (MVC) client will consume this API. \*(coming soon)\*

# &#x20;

# !\[Swagger overview](docs/images/swagger-overview.png)

# &#x20;

# \## Features

# &#x20;

# \- JWT authentication with two roles: \*\*Gestor\*\* (manager) and \*\*Comercial\*\* (sales rep)

# \- Role-based data access: managers see everything, sales reps see only their own data

# \- Full CRUD for Companies, Contacts, Opportunities, Interactions, Tasks, Areas and Stages

# \- Soft delete (`IsActive`) and an `includeInactive` filter restricted to managers

# \- Dashboard with KPIs, pipeline, closing-soon deals, tasks, recent activity and per-user performance

# \- User management (list, details, activate/deactivate) for managers

# \- Global exception-handling middleware with a consistent JSON error response

# \- DTOs with validation, CORS configuration and Swagger/OpenAPI documentation

# &#x20;

# \## Tech stack

# &#x20;

# | Area | Technology |

# |---|---|

# | Framework | ASP.NET Core Web API (.NET 10) |

# | Data access | Entity Framework Core (Code First, migrations) |

# | Database | SQL Server |

# | Auth | JWT Bearer, password hashing |

# | Docs | Swagger / OpenAPI |

# &#x20;

# \## Architecture

# &#x20;

# ```

# CRMSystem.API

# ├── Controllers      # HTTP endpoints

# ├── DTOs             # Request/response models (per feature)

# ├── Models           # EF Core entities

# ├── Data             # DbContext and migrations

# └── Middleware       # Global exception handling

# ```

# &#x20;

# \## Database

# &#x20;

# !\[Database overview](docs/images/database-overview.png)

# &#x20;

# ```mermaid

# erDiagram

# &#x20;   Roles ||--o{ Users : "RoleId"

# &#x20;   Areas ||--o{ Companies : "AreaId"

# &#x20;   Users ||--o{ Companies : "OwnerId"

# &#x20;   Companies ||--o{ Contacts : "CompanyId"

# &#x20;   Companies ||--o{ Opportunities : "CompanyId"

# &#x20;   Contacts |o--o{ Opportunities : "ContactId"

# &#x20;   Users ||--o{ Opportunities : "OwnerId"

# &#x20;   Stages ||--o{ Opportunities : "StageId"

# &#x20;   Companies ||--o{ Interactions : "CompanyId"

# &#x20;   Contacts |o--o{ Interactions : "ContactId"

# &#x20;   Opportunities |o--o{ Interactions : "OpportunityId"

# &#x20;   Users ||--o{ Interactions : "UserId"

# &#x20;   InteractionTypes ||--o{ Interactions : "InteractionTypeId"

# &#x20;   Users ||--o{ Tasks : "AssignedToId"

# &#x20;   Companies |o--o{ Tasks : "CompanyId"

# &#x20;   Opportunities |o--o{ Tasks : "OpportunityId"

# ```

# &#x20;

# Full column-level documentation: \[docs/modelo-de-dados.md](docs/modelo-de-dados.md).

# &#x20;

# \## API overview

# &#x20;

# | Controller | Purpose | Access |

# |---|---|---|

# | `Auth` | Login, returns a JWT | Public |

# | `Companies` | Manage companies | Authenticated |

# | `Contacts` | Manage contacts | Authenticated |

# | `Opportunities` | Manage sales opportunities | Authenticated |

# | `Interactions` | Log calls, meetings, emails | Authenticated |

# | `InteractionTypes` | Interaction types | Authenticated |

# | `Tasks` | Manage tasks | Authenticated |

# | `Areas` | Business areas | Authenticated |

# | `Stages` | Pipeline stages | Authenticated |

# | `Users` | List users, change status | Gestor only |

# | `Dashboard` | Sales metrics | Authenticated (`ByUser`: Gestor only) |

# &#x20;

# Open `/swagger` when the API is running for the full, interactive list of endpoints.

# &#x20;

# \### Authentication

# &#x20;

# Call `POST /api/Auth/login`, copy the token and click \*\*Authorize\*\* in Swagger.

# &#x20;

# !\[Login](docs/images/swagger-login.jpeg)

# &#x20;

# \### Access rules

# &#x20;

# \- \*\*Gestor\*\*: sees all companies, opportunities, interactions and tasks.

# \- \*\*Comercial\*\*: sees only their own data.

# \- A manager cannot deactivate their own account.

# &#x20;

# \### Dashboard

# &#x20;

# | Endpoint | Returns |

# |---|---|

# | `GET /api/Dashboard/KPIs` | Open amount, won amount, conversion rate, overdue tasks |

# | `GET /api/Dashboard/Pipeline` | Count and total amount per stage |

# | `GET /api/Dashboard/ClosingSoon` | Opportunities about to close |

# | `GET /api/Dashboard/MyTasks` | Pending tasks |

# | `GET /api/Dashboard/RecentActivity` | Latest 5 interactions |

# | `GET /api/Dashboard/ByUser` | Performance per user (Gestor only) |

# &#x20;

# Conversion rate = won / (won + lost) × 100, rounded to 2 decimals.

# &#x20;

# !\[KPIs](docs/images/swagger-kpis.png)

# !\[Pipeline](docs/images/swagger-pipeline.png)

# &#x20;

# \### Error handling

# &#x20;

# Unhandled exceptions are caught by a global middleware, logged, and returned as:

# &#x20;

# ```json

# { "message": "Ocorreu um erro inesperado. Tente novamente mais tarde." }

# ```

# &#x20;

# with HTTP status `500`.

# &#x20;

# \## Getting started

# &#x20;

# \### Prerequisites

# &#x20;

# \- \[.NET 10 SDK](https://dotnet.microsoft.com/download)

# \- SQL Server (or SQL Server Express)

# \- EF Core CLI: `dotnet tool install --global dotnet-ef`

# &#x20;

# \### Setup

# &#x20;

# ```bash

# git clone https://github.com/gabrieldias008/crm-system.git

# cd crm-system/CRMSystem

# ```

# &#x20;

# 1\. Set the connection string in `appsettings.json` (`ConnectionStrings`).

# 2\. Store the JWT key with user secrets (never commit it):

# &#x20;

# ```bash

# dotnet user-secrets init

# dotnet user-secrets set "Jwt:Key" "<a-long-random-secret>"

# ```

# &#x20;

# 3\. Create the database:

# &#x20;

# ```bash

# dotnet ef database update

# ```

# &#x20;

# 4\. Run the API:

# &#x20;

# ```bash

# dotnet run

# ```

# &#x20;

# Swagger is available at `https://localhost:7043/swagger`.

# &#x20;

# \## Known limitations

# &#x20;

# \- A deactivated user's JWT stays valid until it expires.

# \- Stage ids for "won" and "lost" are fixed values in the dashboard code.

# &#x20;

# \## Roadmap

# &#x20;

# \- \[x] REST API with authentication and roles

# \- \[x] Global error handling

# \- \[x] Users management

# \- \[x] Dashboard

# \- \[ ] Web (MVC) client

# \- \[ ] Pagination

# \- \[ ] Service layer refactor

# \- \[ ] Unit tests (xUnit)

# &#x20;

# \## Author

# &#x20;

# \*\*Gabriel Dias\*\* — diaspessoal08@gmail.com

# &#x20;

