# RequestsApi

A REST API for managing user requests, built with **ASP.NET Core (.NET 10)**,
Entity Framework Core and SQLite. It is a learning project where I am building
a backend step by step: CRUD, persistence, authentication and authorization.

## Current Status

- **CRUD & Persistence:** Implemented with ASP.NET Core (.NET 10), Entity Framework Core, and SQLite.
- **Authentication & Authorization:** `Register` and `Login` implemented with BCrypt password hashing and JWT bearer tokens (`Jwt:Key` stored in `user-secrets`). `/api/requests` endpoints are protected with `[Authorize]`.

### Planned Improvements
- Associate each request (`RequestItem`) with a `UserId` and enforce ownership / role-based access (`Admin`).
- Introduce request DTOs, input validation, and an enum for request statuses.
- Update API usage examples to include `Authorization: Bearer <token>`.
## Tech stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core Web API (.NET 10), controllers |
| Database | SQLite via Entity Framework Core (migrations) |
| Passwords | BCrypt.Net-Next |
| Auth (in progress) | JWT Bearer |

## API

Base URL (local): `http://localhost:5135`

### Requests

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/requests` | List all requests |
| GET | `/api/requests/{id}` | Get one request (404 if missing) |
| POST | `/api/requests` | Create a request |
| PATCH | `/api/requests/{id}/status` | Update the status (body: a JSON string) |
| DELETE | `/api/requests/{id}` | Delete a request (204, or 404 if missing) |

### Auth (in progress)

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Create a user (409 if the email exists) |
| POST | `/api/auth/login` | Return a JWT (planned) |

Example (PowerShell):

    Invoke-RestMethod -Method Post -Uri http://localhost:5135/api/requests `
      -ContentType "application/json" -Body '{"title":"First request"}'

    Invoke-RestMethod -Method Patch -Uri http://localhost:5135/api/requests/1/status `
      -ContentType "application/json" -Body '"Approved"'

## Getting started

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download) and the EF
tool (`dotnet tool install --global dotnet-ef`).

    git clone https://github.com/publicspider/RequestsApi.git
    cd RequestsApi/RequestsApi
    dotnet ef database update     # creates requests.db
    dotnet watch                  # runs on http://localhost:5135

When JWT is enabled, the signing key is stored outside the repository:

    dotnet user-secrets init
    dotnet user-secrets set "Jwt:Key" "<random string, at least 32 characters>"

## Project structure

    Controllers/   API endpoints (RequestsController, AuthController)
    Models/        Entities and request DTOs (RequestItem, User, records)
    Data/          AppDbContext (EF Core)
    Migrations/    Database schema history
    Program.cs     Services, middleware and configuration

## Design notes

- The `DbContext` is injected into controllers (dependency injection) instead of
  being created manually.
- All database calls are asynchronous, and changes are written with
  `SaveChangesAsync`.
- Passwords are stored only as BCrypt hashes and are never returned by the API.
- The JWT key is kept in user-secrets, not in source control.
- `requests.db` is excluded from Git.

## Author

Koren Bar Yosef | [LinkedIn](https://www.linkedin.com/in/koren-bar-yosef/) |
[GitHub](https://github.com/publicspider)
