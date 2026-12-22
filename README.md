# VisitFlow

A full-stack web application for requesting and approving prison visits, built with **ASP.NET Core**, **React**, **SQL Server** and **MongoDB**.

Visitors request a visit slot; officers approve or reject requests from a dashboard. The API enforces the business rules, protects every route with JWT and roles, and keeps an audit trail of every decision.

> Demo project built for learning and portfolio purposes. All data is fictional. It is not affiliated with any prison service or government body.

## Screenshots

| Login | Visitor |
| --- | --- |
| ![Login](docs/screenshots/login.png) | ![Visitor](docs/screenshots/visitor.png) |

| Officer dashboard | Mobile view |
| --- | --- |
| ![Officer](docs/screenshots/officer.png) | ![Mobile](docs/screenshots/mobile.png) |

## Features

- **Visitors** choose an inmate, a date and a time slot, and submit a visit request.
- **Officers** see all requests, filter them by status, and approve or reject them.
- **Business rules** enforced by the server:
  - the inmate and the visitor must exist;
  - the visitor must be approved;
  - the date cannot be in the past;
  - one visit per inmate per time slot;
  - a daily visit quota per prison (e.g. 3 visits per day).
- **Audit log**: every approval or rejection is recorded in MongoDB with the officer's identity and a UTC timestamp.
- **Responsive UI**: usable on desktop and mobile.

## Tech stack

| Layer | Technology |
| --- | --- |
| Frontend | React, Vite, ESLint |
| Backend | C#, .NET 10, ASP.NET Core Web API |
| Relational database | SQL Server 2025 Express, Entity Framework Core 10 |
| Document database | MongoDB 9 (audit log) |
| Security | JWT Bearer authentication, role-based authorization, ASP.NET Core PasswordHasher, user-secrets |
| Tools | VS Code, Git, REST Client |

## Architecture

```text
React (localhost:5173)
   │  HTTP + JSON, Authorization: Bearer <JWT>
   ▼
ASP.NET Core API (localhost:5192)
   │  Controllers  →  HTTP only (status codes, routing)
   │  Services     →  business rules (VisitService, AuditService, TokenService)
   ├──► SQL Server  (prisons, inmates, visitors, visits, users)  via EF Core
   └──► MongoDB     (auditLogs collection)
```

- Controllers handle HTTP; services hold the business logic (Single Responsibility).
- Services are injected through interfaces (`IVisitService`, `IAuditService`) with ASP.NET Core dependency injection.
- The server never trusts the client: visit status, business rules and user identity are decided server-side.

## Security highlights

- Passwords are stored as salted hashes (PBKDF2 via `PasswordHasher`), never in plain text.
- JWTs are signed with HMAC-SHA256 and validated for issuer, audience, lifetime and signature.
- `401` for unauthenticated requests, `403` for authenticated users without the required role.
- The visitor's identity is read from the signed token, never from the request body (prevents **Broken Access Control**, OWASP A01).
- Request DTOs prevent over-posting (a client cannot set a visit's status).
- The same error message for unknown emails and wrong passwords prevents user enumeration.
- The JWT signing key is kept out of the repository with .NET user-secrets.
- CORS allows only the frontend's origin.

## API endpoints

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | public | Log in, returns a JWT and the role |
| GET | `/api/inmates` | authenticated | List inmates |
| GET | `/api/visits` | Officer | List all visits with inmate and visitor |
| GET | `/api/visits/{id}` | authenticated | Get one visit |
| POST | `/api/visits` | Visitor | Request a visit (business rules applied) |
| PATCH | `/api/visits/{id}/approve` | Officer | Approve a pending visit (audited) |
| PATCH | `/api/visits/{id}/reject` | Officer | Reject a pending visit (audited) |
| GET | `/api/visits/{id}/audit` | Officer | Audit history of a visit |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) (LTS)
- SQL Server Express (instance `SQLEXPRESS`)
- MongoDB Community Server, running on `localhost:27017`

### 1. Run the API

```bash
cd VisitFlow.Api
dotnet tool install --global dotnet-ef --version 10.*
dotnet user-secrets set "Jwt:Key" "<a random string of at least 32 characters>"
dotnet ef database update
dotnet run
```

The API listens on `http://localhost:5192`. Test accounts are created automatically on first start.

### 2. Run the frontend

```bash
cd visitflow-web
npm install
npm run dev
```

Open `http://localhost:5173`.

### Test accounts

| Role | Email | Password |
| --- | --- | --- |
| Officer | officer@visitflow.test | Officer123! |
| Visitor | visitor@visitflow.test | Visitor123! |

These are local demo accounts with fictional data.

## Project structure

```text
visitflow/
├── VisitFlow.Api/      ASP.NET Core Web API (Controllers, Services, Models, Data, Migrations)
├── visitflow-web/      React frontend (Vite)
└── docs/screenshots/   README images
```

## Project management

User stories and sprints are tracked on the [VisitFlow project board](https://github.com/users/Le-Dave/projects/1).

## Roadmap

- Response DTOs instead of returning EF entities
- Unique database index on (inmate, date, slot)
- Unit tests for `VisitService` (xUnit)
- CI pipeline (build and test on every push)
- Pagination on the visits list
- Deployment to Azure