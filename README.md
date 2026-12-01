# BookADoc API

Backend for BookADoc, a doctor appointment booking app. Doctors publish availability slots, patients book them, and doctors or admins manage the appointment lifecycle.

> **About this project:** it is a practice project for building APIs in .NET: error handling, security, authentication, and tokens. The Angular frontend ([BookADoc Web](https://github.com/aze-olarte/BookADoc.Web)) is a supplement. Most of the tests and styling were generated with AI.

## Tech Stack

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 10 with PostgreSQL (Npgsql)
- JWT bearer authentication with rotating refresh tokens
- FluentValidation, BCrypt.Net-Next
- QuestPDF (PDF reports)
- OpenAPI + Scalar for API docs

## Getting Started

**Prerequisites:** .NET 10 SDK, PostgreSQL, and the EF Core CLI (`dotnet tool install --global dotnet-ef`).

1. Create `appsettings.Development.json`:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=bookadoc;Username=...;Password=..."
     },
     "Jwt": {
       "Secret": "a-long-random-secret-of-at-least-32-characters",
       "Issuer": "BookADoc",
       "Audience": "BookADocClient",
       "AccessTokenMinutes": 15,
       "RefreshTokenDays": 7
     }
   }
   ```

2. Apply migrations and run:

   ```bash
   dotnet ef database update
   dotnet run
   ```

The API runs on `http://localhost:5083`. In development, interactive API docs are served by Scalar (open the Scalar route shown in the console output or the OpenAPI document at `/openapi/v1.json`).

### Demo accounts

Seed data creates these accounts, all with the password `P@ssw0rd`. They are for local development only.

| Role | Email |
|---|---|
| Admin | admin@bookadoc.com |
| Doctor | doctor1@bookadoc.com |
| Doctor | doctor2@bookadoc.com |
| Patient | patient1@bookadoc.com |
| Patient | patient2@bookadoc.com |

## Roles

| Role | Can do |
|---|---|
| Patient | Book appointments, cancel their own until completed |
| Doctor | Publish availability slots, confirm, complete, or cancel appointments, add notes |
| Admin | See all doctor, patient, availability, and appointments data, as well as handling doctor specializations and generating reports |

Role policies: `AdminOnly`, `DoctorOnly`, `PatientOnly`, `DoctorOrAdmin`. The JWT carries the user ID, email, role, and the doctor or patient profile ID.

## Appointment Lifecycle

```
Pending ──► Confirmed ──► Completed
   │            │
   └────────────┴──► Cancelled
```

1. A patient books a slot. The appointment starts as **Pending**.
2. A patient can cancel at any point until the appointment is **Completed**.
3. A doctor moves **Pending → Confirmed**, then **Confirmed → Completed** or **Confirmed → Cancelled**.
4. Once an appointment is **Completed**, the doctor can add notes.

| Status | Meaning |
|---|---|
| Pending | Booked by the patient, awaiting the doctor |
| Confirmed | Accepted by the doctor |
| Completed | Visit done (notes can be added) |
| Cancelled | Cancelled, and the slot becomes bookable again |

### Booking rules

- A slot can have only one active (non-cancelled) appointment. This is enforced by a filtered unique index.
- A patient cannot hold overlapping appointments, even with different doctors. Back-to-back slots are allowed.
- A slot that has already started can't be booked.
- Booking a slot that doesn't exist, has already started, or is already taken returns `409 Conflict`.

## Authentication

- **Access token:** a short-lived JWT, sent as `Authorization: Bearer <token>`.
- **Refresh token:** a random value stored hashed in the database and sent as an HttpOnly, Secure, `SameSite=Lax` cookie scoped to `/api/auth`.
- **Rotation:** every refresh revokes the used token and issues a new one. Reusing a revoked token revokes all of that user's tokens.
- A background service deletes old refresh token rows daily.

| Method | Route | Description |
|---|---|---|
| POST | `/api/auth/register` | Create an account |
| POST | `/api/auth/login` | Log in, sets the refresh cookie |
| POST | `/api/auth/refresh` | New access token from the refresh cookie |
| POST | `/api/auth/logout` | Revoke the refresh token, clear the cookie |
| GET | `/api/auth/me` | Current user (requires auth) |

The remaining endpoints (doctors, slots, appointments, patients, reports) are documented in Scalar.

## Error Handling

Services throw typed exceptions (`ConflictException`, `UnauthorizedException`, `ValidationException`), and `ErrorHandleMiddleware` converts them into consistent HTTP error responses.

## Live Demo
 
- **App:** https://bookadoc-medibook.netlify.app/
- **API:** https://bookadoc-6drv.onrender.com
The demo runs entirely on free tiers, so **the first request after a period of inactivity can take a minute or more** while the API and database wake up. If the app shows the login page or an error on the first visit, wait a moment and reload.
 
## Deployment
 
| Piece | Host |
|---|---|
| Database | Neon (PostgreSQL) |
| API | Render (Docker web service) |
| Frontend | Netlify, which forwards `/api/*` to the API |
 
- **Docker:** the API is built from the `Dockerfile` in the repo root and run as a container on Render.
- **Configuration:** all settings and secrets are environment variables on Render, not files in the repo. Nested keys use a double underscore:
  | Variable | Purpose |
  |---|---|
  | `ConnectionStrings__DefaultConnection` | Neon connection string |
  | `Jwt__Secret` | Signing key for access tokens |
  | `Jwt__Issuer`, `Jwt__Audience` | Token issuer and audience |
  | `Jwt__AccessTokenMinutes`, `Jwt__RefreshTokenDays` | Token lifetimes |
  | `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | Trust the host's HTTPS proxy headers |
  | `ASPNETCORE_HTTP_PORTS` | Port the app listens on |
- **Database migrations** are applied manually: `dotnet ef database update --connection "<connection string>"`.
- **Same-site cookies:** the refresh cookie is `SameSite=Lax`, so the browser must see the frontend and API as one site. Netlify forwards `/api/*` to Render, which keeps requests on the frontend's own origin and avoids CORS in production.

## Frontend Integration Notes
 
- CORS allows `http://localhost:4200` with credentials for local development.
- Keep the JWT secret out of source control (environment variable or secret manager).

## Roadmap

- **Logging:** structured logging with Serilog is to follow.
- **Tests:** automated tests are to follow (mostly AI-generated, like the frontend's).
