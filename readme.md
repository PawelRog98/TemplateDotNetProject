# TemplateDotNetProject

A full-stack starting point for products that need accounts, sessions, roles and
permissions — and nothing product-specific.

The template ships with:

- **.NET 10 minimal API** using vertical-slice features and MediatR.
- **PostgreSQL** schema managed by **FluentMigrator** (no EF migrations).
- **JWT access tokens** plus **opaque, rotating refresh tokens** stored only as
  SHA-256 hashes.
- **Email verification** with 6-digit, single-use codes.
- **Roles and granular permissions**, with implied permissions and a cached
  permission resolver.
- **Typed React 19 + TypeScript client** with Axios refresh queue, Zustand
  stores, protected routes and permission guards.
- **Docker Compose / Podman** stack with PostgreSQL, Redis (optional), the API,
  the web client and a one-shot migration job.
- **Unit and integration tests** (integration tests use Testcontainers and skip
  automatically when no Docker-compatible runtime is available).

---

## Repository layout

```
.
├── src/
│   ├── TemplateDotNetProject/            # ASP.NET Core API
│   │   ├── Configuration/                # env binding, CORS, JWT, OpenAPI
│   │   ├── Domain/                       # entities, permissions, interfaces
│   │   ├── Features/                     # vertical slices (Users, Common, Events)
│   │   ├── Infrastructure/               # services, middleware, Hangfire jobs
│   │   └── Shared/Response/              # consistent API envelope
│   ├── TemplateDotNetProject.Migrator/   # FluentMigrator console app
│   └── TemplateDotNetProject.Web/        # React + TypeScript client
├── tests/
│   ├── TemplateDotNetProject.UnitTests/
│   └── TemplateDotNetProject.IntegrationTests/
├── tools/                                # helper scripts
├── docker-compose.yml
├── Directory.Packages.props              # central NuGet versions
└── .env.example
```

---

## Quick start (Docker Compose / Podman)

```bash
cp .env.example .env

# Generate a strong JWT signing key and paste it into .env as JWT_KEY.
openssl rand -base64 48

docker compose up -d --build
```

With Podman, use the same command through `podman compose` (Podman 4.7+) or
the standalone `podman-compose` command:

```bash
podman compose up -d --build
```

If `podman compose` reports that it cannot connect to the Podman socket, start
the user socket first:

```bash
systemctl --user start podman.socket
```

`podman compose` backed by Docker Compose is recommended because it verifies
that the migrator exits successfully. Standalone `podman-compose` also runs the
same stack, but check the migrator logs if a migration fails.

The Compose file uses fully qualified image names, so Docker and Podman can
pull the same services.

The `migrator` service is a one-shot job built from
`src/TemplateDotNetProject.Migrator/Dockerfile`. Compose starts the database,
waits for its healthcheck, runs the migrator to completion, and only then starts
the API. The migrator also retries the initial database connection for up to
60 seconds, which covers PostgreSQL's first-start initialization. It runs inside
the Compose network, so its connection string uses `Host=db`; the service
overrides `SQL_CONN` automatically. No .NET SDK is required on the host, and
`--build` ensures migration changes are compiled into the image.

For manual migration operations, use the same service directly:

```bash
docker compose run --rm migrator rollback 1
# or with Podman:
podman compose run --rm migrator rollback 1
```

Open:

- Web app: <http://localhost:8081>
- API: <http://localhost:8080>
- API reference UI (Development only): <http://localhost:8080/scalar/v1>
- OpenAPI document (Development only): <http://localhost:8080/openapi/v1.json>
- Hangfire dashboard (Administrator only): <http://localhost:8080/hangfire>

The seeded administrator is created only when `SEED_DATA=true` and
`SEED_ADMIN_EMAIL` / `SEED_ADMIN_PASSWORD` are set. `.env.example` already sets
`SEED_DATA=true` and an admin email, so set `SEED_ADMIN_PASSWORD` before starting
the API if you want the account; otherwise seeding logs a warning and is
skipped. The account is created with the `Administrator` role, which is
automatically granted every active permission.

### Background jobs (Hangfire)

The API hosts Hangfire with PostgreSQL storage in the same database. Hangfire
creates its own `hangfire` schema on first start. The `token-cleanup` recurring
job removes expired or revoked refresh/auth tokens at the configured interval
and runs once at startup. `JOBS_TOKEN_CLEANUP_MINUTES` defaults to 60; values
below 60 run every N minutes, while larger values are rounded down to whole
hours or days. Set `JOBS_ENABLED=false` to disable the worker and the startup
run.

The dashboard at `/hangfire` requires the `Administrator` role. Log in with the
admin account, copy `accessToken` from the login response, then open:

```text
http://localhost:8080/hangfire?access_token=<accessToken>
```

The first visit stores the token in an HttpOnly cookie so dashboard navigation
keeps working; the cookie expires with the access token. API clients can send
`Authorization: Bearer <accessToken>` instead.

To get a ready-to-open link without copying the token by hand, use the helper
script:

```bash
./tools/hangfire-access-helper.sh
```

It reads `SEED_ADMIN_PASSWORD` from `.env`, logs in as
`admin@example.com`, and prints the dashboard URL with a fresh access token:

```text
http://localhost:8080/hangfire?access_token=<accessToken>
```

The link expires with the access token (`JWT_TIME_EXPIRE_MINUTES`, default 15
minutes), so rerun the script to get a new one. The script assumes the API is at
`http://localhost:8080` and requires `curl` and `python3`.

> Never commit `.env`. `.env.example` is the committed template.

---

## Local development

### Prerequisites

- .NET SDK 10
- Node.js 22+
- PostgreSQL 16 (or the Compose `db` service)
- Docker/Podman for integration tests (optional)

### 1. Configuration

```bash
cp .env.example .env
openssl rand -base64 48   # put the result in JWT_KEY
```

Start the backing services:

```bash
docker compose up -d db   # or: podman compose up -d db
```

### 2. Database

```bash
dotnet run --project src/TemplateDotNetProject.Migrator -- migrate
```

Other migrator commands:

```bash
dotnet run --project src/TemplateDotNetProject.Migrator -- rollback 1
dotnet run --project src/TemplateDotNetProject.Migrator -- rollbackall
```

Or use the helpers:

```bash
./tools/migrator-linux.sh         # interactive menu (Linux/macOS)
tools\migrator.bat                # interactive menu (Windows)
```

The interactive migrator scripts load `.env` when present (falling back to
`SQL_CONN` from the environment), so no credentials are stored in the scripts
themselves. They run the migrator from your working tree with the local .NET
SDK and expect the database to be reachable on `localhost` (the default
`.env.example` connection). After changing migrations, rerun the script;
`dotnet run` rebuilds the project automatically.

### 3. API

```bash
dotnet run --project src/TemplateDotNetProject --launch-profile LinuxLocal
```

`LinuxLocal` is the first launch profile, so plain
`dotnet run --project src/TemplateDotNetProject` uses it as well. The profile
sets `ASPNETCORE_ENVIRONMENT=Development` and binds:

- HTTP: <http://localhost:5000>
- HTTPS: <https://localhost:5001> (requires a trusted ASP.NET Core dev certificate)

The Vite dev proxy and the default `.env.example` values use the HTTP endpoint.
While the API runs in Development:

- API reference UI: <http://localhost:5000/scalar/v1>
- OpenAPI document: <http://localhost:5000/openapi/v1.json>
- Hangfire dashboard (Administrator only): <http://localhost:5000/hangfire>
- Health: <http://localhost:5000/health>

`tools/hangfire-access-helper.sh` targets the Compose API on port 8080. For this
local profile, log in and open `/hangfire?access_token=<accessToken>` on port
5000 manually.

### 4. Web

```bash
cd src/TemplateDotNetProject.Web
npm install
npm run dev
```

Vite proxies `/api` to <http://localhost:5000>, the `LinuxLocal` HTTP endpoint.
Copy `src/TemplateDotNetProject.Web/.env.example` to `.env` in that directory if
you want to override `VITE_API_URL`.

---

## Environment variables

| Variable | Purpose | `.env.example` |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Development` |
| `SQL_CONN` | PostgreSQL connection string (required) | `Host=localhost;Port=5432;Database=templatedotnetproject;Username=postgres;Password=change_me` |
| `JWT_KEY` | HMAC signing key, **at least 32 bytes** (required) | empty — set it |
| `JWT_ISSUER` | JWT issuer | `http://localhost:5000` |
| `JWT_AUDIENCE` | JWT audience | `templatedotnetproject-web` |
| `JWT_TIME_EXPIRE_MINUTES` | Access-token lifetime | `15` |
| `JWT_REFRESH_DAYS` | Refresh-token lifetime | `30` |
| `CORS_URLS` | Comma-separated allowed origins | `http://localhost:5173,http://127.0.0.1:5173,http://localhost:8081` |
| `API_URL` | Public API URL exposed to clients | `http://localhost:5000` |
| `REDIS_CONN` | Redis connection (reserved/optional) | `localhost:6379,abortConnect=false` |
| `SEED_DATA` | Create the administrator account | `true` |
| `SEED_ADMIN_EMAIL` | Administrator email | `admin@example.com` |
| `SEED_ADMIN_PASSWORD` | Administrator password | empty — set it when seeding |
| `JOBS_ENABLED` | Enable background cleanup | `true` |
| `JOBS_TOKEN_CLEANUP_MINUTES` | Cleanup interval | `60` |
| `EMAIL_ENABLED` | Send email through SMTP | `false` |
| `EMAIL_HOST` / `EMAIL_PORT` | SMTP server and port | `smtp.ethereal.email` / `587` |
| `EMAIL_USERNAME` / `EMAIL_PASSWORD` | SMTP credentials | empty |
| `EMAIL` / `EMAIL_FROMNAME` | From address and name | `noreply@example.com` / `TemplateDotNetProject` |
| `VITE_API_URL` | Frontend API base URL | `/api` |

Docker Compose or Podman also reads `POSTGRES_USER`, `POSTGRES_PASSWORD` and
`POSTGRES_DB` from `.env` to configure its `db` service. The `api` and `migrator`
services override `SQL_CONN` (and the API overrides `REDIS_CONN`) to use the
Compose service names, so the local values in `.env` remain usable for host runs.

When `EMAIL_ENABLED=false`, verification codes are written to the API log
instead of being sent. This is the local fallback until SMTP credentials are
configured.

### Email / SMTP

Email is sent through an external SMTP provider. Set the following in `.env`:

```dotenv
EMAIL_ENABLED=true
EMAIL_HOST=smtp.example.com
EMAIL_PORT=587
EMAIL_USERNAME=your-username
EMAIL_PASSWORD=your-password
EMAIL=noreply@example.com
EMAIL_FROMNAME=TemplateDotNetProject
```

- `EMAIL_PORT=587` uses STARTTLS; `465` uses implicit TLS. MailKit selects the
  correct mode automatically based on the port.
- Authentication is skipped when `EMAIL_USERNAME` is empty, which supports
  unauthenticated local relays.
- `EMAIL` must be an address the provider allows you to send from. For Gmail,
  `EMAIL`/`EMAIL_USERNAME` is the full Gmail address and `EMAIL_PASSWORD` must be
  an app password. For SendGrid, use username `apikey`. For Mailgun, use the
  domain's postmaster address and SMTP credentials.
- The API container reads these values from `.env`; no Compose-specific email
  host override is needed, so a public provider such as Gmail, SendGrid,
  Mailgun or Ethereal works both on the host and in Docker Compose or Podman.

Use `EMAIL_ENABLED=false` while developing without SMTP credentials; the
verification code is then printed in the API log.

For a free test inbox, use Ethereal:

```dotenv
EMAIL_ENABLED=true
EMAIL_HOST=smtp.ethereal.email
EMAIL_PORT=587
EMAIL_USERNAME=your-ethereal-username
EMAIL_PASSWORD=your-ethereal-password
EMAIL=noreply@example.com
EMAIL_FROMNAME=TemplateDotNetProject
```

---

## API

All endpoints return a consistent envelope:

```json
{
  "data": {},
  "success": true,
  "message": "Request succeeded",
  "errors": null,
  "metaData": null
}
```

### Endpoints

| Method | Path | Auth | Description |
| --- | --- | --- | --- |
| `POST` | `/api/users/register` | anonymous | Create an account and send a verification code |
| `POST` | `/api/users/login` | anonymous | Sign in (requires a verified email) |
| `POST` | `/api/users/refresh` | anonymous | Rotate a refresh token and issue a new access token |
| `POST` | `/api/users/logout` | bearer | Revoke all refresh tokens for the user |
| `POST` | `/api/users/activate-account` | anonymous | Verify an email with a 6-digit code |
| `POST` | `/api/users/create-verification-token` | anonymous | Resend a verification code (no account enumeration) |
| `GET` | `/api/users/me` | bearer | Current user profile |
| `PUT` | `/api/users/me` | bearer | Update nick, first name and last name |
| `GET` | `/api/users/permissions` | bearer | Effective permission codes |
| `GET` | `/health` | anonymous | Liveness probe |

### Token model

- **Access token** — short-lived JWT carrying the subject (`sub`), user id
  (`nameid`), nick (`unique_name`), `role`, `public_id` and `jti`. Permissions
  are deliberately **not** embedded, so grants take effect without waiting for
  token expiry.
- **Refresh token** — random 512-bit opaque value. Only its SHA-256 hash is
  stored. Every refresh rotates the token; reusing a rotated token revokes all
  of the user's active refresh tokens (theft detection).
- **Verification code** — 6 digits, SHA-256 hashed at rest, 10-minute TTL,
  single use. Requesting a new code consumes all previous active codes.

### Permissions

Permissions are code-defined in `Domain/Permissions/Permissions.cs`:

| Code | Name | Implies |
| --- | --- | --- |
| `users.view` | View users | — |
| `users.manage` | Manage users | `users.view` |

The registry discovers definitions by reflection, validates implications, and
expands them when resolving a user's effective set. The `Administrator` role is
granted every active permission whenever the registry is synchronized on
startup, even when `SEED_DATA=false`. Migrations must run before the API starts.

To add a permission:

1. Add a `PermissionDefinition` field under `Domain/Permissions`.
2. Add its code to `Permissions.All` (used by unit tests).
3. Declare it on endpoints with `.RequireAuthorization(Permissions.Your.Code)`.
4. Restart the API; the startup synchronizer inserts the permission and grants
   it to the `Administrator` role.

---

## Database migrations

Migrations live in `src/TemplateDotNetProject.Migrator/Migrations`:

| Version | Migration | Purpose |
| --- | --- | --- |
| `202612011100` | `CreateAuthSchema` | Roles, users, refresh tokens, auth tokens |
| `202612011200` | `CreatePermissions` | Permissions, role grants, user grants |
| `202612011300` | `SeedDefaultRoles` | Baseline `Administrator` and `User` roles |

Baseline roles are created by the `SeedDefaultRoles` migration. `DbSeeder` does
not create roles; it only creates the optional administrator and synchronizes
the code-defined permission catalogue.

The API does **not** run migrations automatically. In Docker Compose/Podman, the
separate `migrator` service runs before the API. For host runs and deployments,
run the migrator explicitly so schema changes are observable.

### Execution paths

The migrator is a separate console app, so it can run directly from source or
from a built image. Both paths execute the same FluentMigrator migrations; only
the execution environment differs.

| Context | Command | Database host | Requires .NET SDK |
| --- | --- | --- | --- |
| Local development (interactive) | `./tools/migrator-linux.sh` / `tools\migrator.bat` | `localhost` | Yes |
| Local development (one-shot) | `dotnet run --project src/TemplateDotNetProject.Migrator -- migrate` | `localhost` | Yes |
| Docker Compose / Podman (automatic) | `docker compose up -d --build` / `podman compose up -d --build` | `db` | No |
| CI/CD or deployment | Built migrator image | Injected `SQL_CONN` | No |

**Local scripts**

Use these for day-to-day development. They run `dotnet run` from the working
tree, read `.env`, and expect the database to be reachable on `localhost`.
After editing migrations, simply rerun the script.

**Docker Compose / Podman**

The Compose stack runs migrations automatically. `docker compose up -d --build`
or `podman compose up -d --build` starts the database, waits for its healthcheck,
runs the migrator to completion and then starts the API. The service builds
`src/TemplateDotNetProject.Migrator/Dockerfile`, joins the Compose network and
overrides `SQL_CONN` to use `Host=db`.

For manual operations, use the same service:

```bash
docker compose run --rm migrator rollback 1
# or with Podman:
podman compose run --rm migrator rollback 1
```

**CI/CD and deployments**

Build and push the image from the same commit as the API, then run it as a
one-shot job before deploying the API:

```bash
docker build \
  -f src/TemplateDotNetProject.Migrator/Dockerfile \
  -t registry.example.com/team/template-migrator:${GIT_SHA} .

docker push registry.example.com/team/template-migrator:${GIT_SHA}

docker run --rm \
  -e SQL_CONN="Host=db;Port=5432;Database=templatedotnetproject;Username=...;Password=..." \
  registry.example.com/team/template-migrator:${GIT_SHA}
```

If the database is only reachable on a private network, add
`--network <network>` to `docker run`.

Podman users can replace `docker` with `podman` in the build, push and run
commands above.

The image entrypoint defaults to `migrate`, and arguments after the image name
are appended to it. Rollbacks therefore use the same image:

```bash
docker run --rm -e SQL_CONN="..." \
  registry.example.com/team/template-migrator:${GIT_SHA} rollback 1

docker run --rm -e SQL_CONN="..." \
  registry.example.com/team/template-migrator:${GIT_SHA} rollbackall
```

Use the release image that contains the migration's `Down()` implementation
when rolling back, and keep the previous release image available.

---

## Tests

```bash
dotnet test TemplateDotNetProject.slnx
```

- Unit tests cover validators, token hashing and the permission registry.
- Integration tests spin up PostgreSQL with Testcontainers, run the migrations,
  and exercise register → verify → login → refresh → logout, profile updates,
  permission resolution and refresh-token reuse detection.
- If no Docker-compatible runtime is available, integration tests are
  **skipped** rather than failed.

Frontend checks:

```bash
cd src/TemplateDotNetProject.Web
npm run build
npm run lint
```

Or run the full suite with the helper:

```bash
./tools/test.sh
```

---

## Extending the template

- **Add a feature** — create a folder under `Features/<Area>` with a command or
  query, a FluentValidation validator and a MediatR handler. Map endpoints in an
  `Endpoints.cs` file.
- **Add an entity** — place it under `Domain/Entities`, add an
  `IEntityTypeConfiguration`, a `DbSet`, and a new FluentMigrator migration.
- **Protect an endpoint** — `.RequireAuthorization(Permissions.Users.View.Code)`.
- **Protect a route** — wrap it in
  `<RequirePermission permission={Permissions.Users.View}>`.
- **Change the token lifecycle** — adjust `JWTAuth` settings; no code changes are
  required.

---

## Security notes

- Use a unique, random `JWT_KEY` per environment. The API refuses to start with
  a key shorter than 32 bytes.
- Refresh tokens and verification codes are never stored in plaintext.
- Login returns the same error for unknown emails and wrong passwords.
- `create-verification-token` always returns the same message, preventing
  account enumeration.
- CORS origins must be explicit outside Development.
- The template terminates TLS at the reverse proxy. Configure HTTPS at your
  ingress/load balancer in production.
- LocalStorage is used for the demo client. For higher-risk applications,
  consider an httpOnly-cookie-based session or additional XSS hardening.
