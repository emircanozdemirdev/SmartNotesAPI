# SmartNotesAPI

A production-quality **ASP.NET Core 9 Web API** that provides secure user authentication and personal note management. Built with clean architecture principles, JWT-based authorization, and Entity Framework Core (SQLite).

> Designed as a portfolio project demonstrating real-world backend patterns: layered architecture, secure auth, proper error handling, and async-first design.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 9 |
| ORM | Entity Framework Core 9 + SQLite |
| Authentication | JWT Bearer (HS256) |
| Password Hashing | ASP.NET Core Identity `PasswordHasher<T>` |
| API Docs | Swagger / Swashbuckle 6 |
| Logging | Built-in `ILogger` + HTTP Logging Middleware |
| Health Check | `MapHealthChecks` |
| Container | Docker multi-stage image + optional Compose |

---

## Features

- **User Registration & Login** with secure bcrypt-style password hashing
- **JWT token generation** with configurable expiry, issuer, and audience validation
- **Full CRUD for Notes** — each note is scoped to its owner, users cannot access each other's notes
- **Paged note listing** — `GET /api/notes` supports `page`, `pageSize`, optional `q` (search), and `sort`; returns total count and page metadata
- **Global exception middleware** — consistent JSON error responses across all failures
- **EF Core Migrations** — schema is version-controlled, no `EnsureCreated()` hacks
- **Race-condition-safe** registration — database-level unique constraint + `DbUpdateException` handling
- **`AsNoTracking`** on read-only queries for better performance
- **Health endpoint** at `/health` for uptime monitoring
- **HTTP request/response logging** with configurable fields
- **Swagger UI** with JWT Bearer auth support (available in Development)
- **Docker** — multi-stage `Dockerfile` and `docker-compose.yml` with a named volume for persistent SQLite

---

## Project Structure

```
SmartNotesAPI/
├── Dockerfile                     # Multi-stage build, port 8080, SQLite under /data
├── docker-compose.yml             # api service + volume for smartnotes.db
├── .dockerignore
├── .env.example                   # Template for JWT_KEY (copy to .env; .env is gitignored)
├── SmartNotesAPI.Tests/           # xUnit integration tests (WebApplicationFactory)
├── Controllers/
│   ├── AuthController.cs          # POST /api/auth/register, /login
│   └── NotesController.cs         # GET/POST/PUT/DELETE /api/notes
│
├── Services/
│   ├── Interfaces/
│   │   ├── IAuthService.cs
│   │   ├── INoteService.cs
│   │   └── IJwtTokenService.cs
│   ├── AuthService.cs             # Register, Login, password verification
│   ├── NoteService.cs             # Business logic for notes
│   └── JwtTokenService.cs         # JWT generation
│
├── Repositories/
│   ├── Interfaces/
│   │   ├── IUserRepository.cs
│   │   └── INoteRepository.cs
│   ├── UserRepository.cs          # EF Core user queries
│   └── NoteRepository.cs          # EF Core note queries (with AsNoTracking)
│
├── Models/
│   ├── User.cs                    # User entity
│   ├── Note.cs                    # Note entity (UserId FK)
│   ├── NoteListSort.cs            # Sort options for note listing
│   └── Exceptions/
│       └── AppException.cs        # Custom exception with HTTP status code
│
├── DTOs/
│   ├── Auth/
│   │   ├── RegisterRequestDto.cs
│   │   ├── LoginRequestDto.cs
│   │   └── AuthResponseDto.cs
│   └── Notes/
│       ├── CreateNoteRequestDto.cs
│       ├── UpdateNoteRequestDto.cs
│       ├── NoteResponseDto.cs
│       ├── NoteListQueryDto.cs
│       └── PagedNotesResponseDto.cs
│
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext with model configuration
│
├── Middleware/
│   └── GlobalExceptionMiddleware.cs  # Centralized error handling
│
├── Migrations/                    # EF Core schema migrations
├── Properties/
│   └── launchSettings.json
├── appsettings.json
├── appsettings.Development.json
├── Program.cs                     # DI registration, middleware pipeline
└── SmartNotesAPI.csproj
```

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- No external database server needed (SQLite is file-based)

### 1. Clone the repository

```bash
git clone https://github.com/your-username/SmartNotesAPI.git
cd SmartNotesAPI
```

### 2. Configure JWT settings

Open `appsettings.json` and update the JWT key, or (recommended) override via environment variables:

```json
{
  "Jwt": {
    "Key": "YOUR_SECRET_KEY_MIN_32_CHARS",
    "Issuer": "SmartNotesAPI",
    "Audience": "SmartNotesAPI.Client",
    "ExpiresInMinutes": "120"
  }
}
```

> **Security:** Never commit a real production key. Use environment variables or .NET User Secrets instead (see [Configuration](#configuration)).

### 3. Apply database migrations

Migrations are already generated. The app applies them automatically on startup via `Database.Migrate()`.

To manually run them:

```bash
dotnet ef database update
```

### 4. Run the application

```bash
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5152`
- HTTPS: `https://localhost:7095`

Swagger UI (Development only): `https://localhost:7095/swagger`

Health check: `https://localhost:7095/health`

### 5. Run tests

```bash
dotnet test SmartNotesAPI.sln
```

Integration tests use `WebApplicationFactory` with an isolated temporary SQLite file per test host instance.

### 6. Run with Docker

Prerequisites: [Docker](https://docs.docker.com/get-docker/) with Compose v2.

1. Copy [`.env.example`](.env.example) to `.env` in the repository root and set **`JWT_KEY`** to a secret of at least 32 characters (the file is gitignored).
2. Build and start:

```bash
docker compose up --build
```

3. The API listens on **http://localhost:8080** (container port `8080`, mapped in [`docker-compose.yml`](docker-compose.yml)).
   - Health: `http://localhost:8080/health`
   - `ASPNETCORE_ENVIRONMENT` is **Production** in Compose, so **Swagger UI is not enabled** inside the container.

SQLite is stored at `/data/smartnotes.db` in the container, backed by the **`smartnotes-data`** named volume so data survives container restarts.

To build the image only:

```bash
docker build -t smartnotes-api:local .
```

---

## Configuration

### Environment Variables (Production)

Override any `appsettings.json` value with environment variables using the `__` separator:

```bash
# JWT
Jwt__Key=YourSuperSecretProductionKeyHere_AtLeast32Characters
Jwt__Issuer=SmartNotesAPI
Jwt__Audience=SmartNotesAPI.Client
Jwt__ExpiresInMinutes=60

# Database
ConnectionStrings__DefaultConnection=Data Source=/data/smartnotes.db
```

### .NET User Secrets (Local Development)

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YourLocalDevelopmentSecretKey_MinLength32"
```

---

## API Reference

All note endpoints require a valid JWT token in the `Authorization: Bearer <token>` header.

### Authentication

#### Register

```
POST /api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass123!"
}
```

**Response `200 OK`:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAtUtc": "2026-04-06T22:00:00Z"
}
```

**Error responses:**
- `400 Bad Request` — validation failed (missing/invalid fields)
- `409 Conflict` — email already registered

---

#### Login

```
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass123!"
}
```

**Response `200 OK`:** same as Register

**Error responses:**
- `400 Bad Request` — validation failed
- `401 Unauthorized` — invalid credentials

---

### Notes

All endpoints below require: `Authorization: Bearer <token>`

#### List notes (paged)

```
GET /api/notes?page=1&pageSize=20&sort=createdAt_desc&q=optional+search
Authorization: Bearer <token>
```

**Query parameters:**

| Name | Default | Description |
|------|---------|-------------|
| `page` | `1` | 1-based page index (minimum `1`) |
| `pageSize` | `20` | Items per page (minimum `1`, maximum `100`) |
| `sort` | `createdAt_desc` | `createdAt_desc`, `createdAt_asc`, `updatedAt_desc`, `title_asc`, `title_desc` (unknown values fall back to `createdAt_desc`) |
| `q` | — | Optional search term matched against title and content |

**Response `200 OK`:**
```json
{
  "items": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "title": "My first note",
      "content": "This is a secure note.",
      "createdAtUtc": "2026-04-06T10:00:00Z",
      "updatedAtUtc": null
    }
  ],
  "totalCount": 1,
  "page": 1,
  "pageSize": 20,
  "totalPages": 1
}
```

**Error responses:**
- `400 Bad Request` — invalid `page` or `pageSize`

---

#### Get a single note

```
GET /api/notes/{id}
```

**Response `200 OK`:** single note object

**Error responses:**
- `404 Not Found` — note does not exist or belongs to another user

---

#### Create a note

```
POST /api/notes
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "Meeting notes",
  "content": "Discussed Q2 roadmap and sprint planning."
}
```

**Response `201 Created`:** created note object with `Location` header

**Validation:**
- `title` — required, max 200 characters
- `content` — required, max 5000 characters

---

#### Update a note

```
PUT /api/notes/{id}
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "Updated title",
  "content": "Updated content."
}
```

**Response `200 OK`:** updated note object

**Error responses:**
- `404 Not Found` — note does not exist or belongs to another user

---

#### Delete a note

```
DELETE /api/notes/{id}
Authorization: Bearer <token>
```

**Response `204 No Content`**

**Error responses:**
- `404 Not Found` — note does not exist or belongs to another user

---

### Error Response Format

All errors return a consistent JSON body:

```json
{
  "message": "Note not found.",
  "statusCode": 404,
  "traceId": "0HMVS3A2FQG37:00000001",
  "timestampUtc": "2026-04-06T12:34:56.789Z"
}
```

---

## Architecture Overview

```
Request
   │
   ▼
Controller          ← thin layer, no business logic
   │
   ▼
Service             ← all business rules live here
   │
   ▼
Repository          ← data access only, uses EF Core
   │
   ▼
AppDbContext        ← SQLite via Entity Framework Core
```

**Key design decisions:**

- **Controllers** only parse input, call services, and return results. Zero business logic.
- **Services** are the source of truth for rules (ownership, validation, conflict detection).
- **Repositories** abstract the database. Swapping SQLite for PostgreSQL requires only `AddDbContext` change.
- **DTOs** keep the API contract independent of domain models.
- **`AppException`** carries an HTTP status code so the middleware can render the correct response without coupling the service layer to HTTP concepts.
- **`AsNoTracking()`** is applied on list/read queries to avoid unnecessary change-tracking overhead.

---

## Security Notes

| Concern | Implementation |
|---|---|
| Password storage | `PasswordHasher<T>` (PBKDF2 + salt) |
| Token signing | HMAC-SHA256 with minimum 32-char key |
| Token validation | Issuer, audience, signature, lifetime all validated |
| Clock skew | Set to `TimeSpan.Zero` — tokens expire exactly on time |
| Ownership | All note queries filter by `UserId` from JWT claim |
| Weak key guard | Startup throws if key is placeholder or shorter than 32 chars |
| Race condition | DB unique index on email + `DbUpdateException` catch |

> In production, rotate JWT keys regularly and consider adding refresh tokens and rate limiting on auth endpoints.

---

## Running Migrations

Create a new migration after model changes:

```bash
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

Roll back to a previous migration:

```bash
dotnet ef database update <PreviousMigrationName>
```

---

## Roadmap

- [ ] Refresh token support
- [ ] Rate limiting on `/register` and `/login`
- [ ] Unit tests (xUnit + Moq)
- [ ] Integration tests (WebApplicationFactory)
- [ ] Docker support
- [ ] API versioning (`/api/v1/...`)
- [ ] Structured logging (Serilog + Seq)

---

## License

This project is open source and available under the [MIT License](LICENSE).
