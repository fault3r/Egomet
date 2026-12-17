# Egomet

Egomet is a .NET 10 user API structured around DDD and Clean Architecture.

## Project boundaries

- `Egomet.Core` contains the user aggregate, value objects, domain events, and repository contract.
- `Egomet.Application` contains MediatR use cases, validation, and ports for authentication and persistence.
- `Egomet.Infrastructure` implements PostgreSQL, JWT, password hashing, refresh-token sessions, and the transactional outbox.
- `Egomet.Api` hosts minimal API endpoints, authentication/authorization, and HTTP middleware.

Dependencies point inward: Application references Core; Infrastructure implements Application/Core contracts; Api composes Application and Infrastructure.

## Configure and run

Set the JWT key outside source control. It must contain at least 32 UTF-8 bytes:

```text
JwtSettings__SigningKey=<secret-from-your-secret-store>
```

For local development, use .NET user-secrets for the JWT key and database credentials:

```text
dotnet user-secrets set "JwtSettings:SigningKey" "<32+ byte secret>" --project src/Egomet.Api
dotnet user-secrets set "PostgresSettings:Username" "<database-user>" --project src/Egomet.Api
dotnet user-secrets set "PostgresSettings:Password" "<database-password>" --project src/Egomet.Api
```

`PostgresSettings:Host`, `Port`, and `Database` default to `localhost`, `5432`, and `EgometDb`.

Create/update the PostgreSQL schema after setting `EGOMET_CONNECTION_STRING`:

```bash
export EGOMET_CONNECTION_STRING='Host=localhost;Port=5432;Username=<database-user>;Password=<database-password>;Database=EgometDb'
dotnet ef database update \
  --project src/Egomet.Infrastructure \
  --startup-project src/Egomet.Api
```

The design-time context factory uses `EGOMET_CONNECTION_STRING`; do not commit database credentials or JWT keys.

Run the API with `dotnet run --project src/Egomet.Api`. In Development, OpenAPI is available at `/openapi/v1.json`. The HTTP examples are in [Egomet.Api.http](./src/Egomet.Api/Egomet.Api.http).

## API flows

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register` | Anonymous; creates a Pending user |
| POST | `/api/auth/login` | Anonymous; active users only |
| POST | `/api/auth/refresh` | Anonymous; rotates a refresh token |
| POST | `/api/auth/logout` | Authenticated; invalidates the current session |
| GET | `/api/users/me` | Authenticated |
| PUT | `/api/users/me` | Authenticated; changes full name |
| GET | `/api/admin/users?skip=0&take=50` | Admin |
| GET | `/api/admin/users/{userId}` | Admin |
| PUT | `/api/admin/users/{userId}/role` | Admin |
| PUT | `/api/admin/users/{userId}/status` | Admin; `active` or `locked` |

Requests are validated in the Application MediatR pipeline. Errors use Problem Details. The API accepts/returns `X-Correlation-ID`; a valid GUID supplied by the caller is propagated, otherwise a new ID is generated.

New accounts remain Pending until activated by an administrator. To bootstrap the first admin, create an account, then promote and activate it through a controlled PostgreSQL session:

```sql
UPDATE "Users"
SET "Role" = 101, "Status" = 3
WHERE "Email" = 'admin@example.com';
```

`Role = 101` is Admin and `Status = 3` is Active. Keep this database operation restricted to trusted operators. No unauthenticated admin/bootstrap endpoint is exposed.

## Docker Compose

Compose expects `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB`, `POSTGRES_PORT`, and `JWT_SIGNING_KEY` from the environment or an untracked `.env` file. `JWT_SIGNING_KEY` must be at least 32 bytes. The API listens on host port `5012`.
