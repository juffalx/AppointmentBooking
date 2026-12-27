# Appointment Booking API

Backend API for booking appointments. Built with C# and ASP.NET Core Web API,
PostgreSQL, Entity Framework Core, ASP.NET Core Identity and JWT.

## Roles

- **Customer**: searches services, sees free slots, books and cancels appointments.
- **Provider**: manages own services, working hours, blocked times, and confirms or rejects appointments.
- **Admin**: seeded role, platform management is planned.

## How to run

1. Install .NET 10 SDK and PostgreSQL.
2. Set secrets (from the repo root):

```
dotnet user-secrets init --project src/AppointmentBooking.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=appointment_booking;Username=postgres;Password=YOUR_PASSWORD" --project src/AppointmentBooking.Api
dotnet user-secrets set "Jwt:Key" "A-LONG-RANDOM-TEXT-OF-AT-LEAST-32-CHARACTERS" --project src/AppointmentBooking.Api
dotnet user-secrets set "Jwt:Issuer" "AppointmentBooking" --project src/AppointmentBooking.Api
dotnet user-secrets set "Jwt:Audience" "AppointmentBookingUsers" --project src/AppointmentBooking.Api
```

3. Create the database: `dotnet ef database update --project src/AppointmentBooking.Infrastructure --startup-project src/AppointmentBooking.Api`
4. Run: `dotnet run --project src/AppointmentBooking.Api`
5. Open Swagger at `/swagger`.

## Structure

Clean Architecture: `Domain` (entities), `Application` (contracts and DTOs),
`Infrastructure` (database, Identity, services), `Api` (controllers, middleware).

## Main endpoints

| Area         | Endpoint                                                                                                               |
| ------------ | ---------------------------------------------------------------------------------------------------------------------- |
| Auth         | `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/auth/me`                                                  |
| Categories   | `GET /api/categories`                                                                                                  |
| Services     | `GET /api/services` (search, paging), provider: `POST`, `PUT`, `DELETE`, `GET /mine`                                   |
| Availability | provider: `/api/availability/working-hours`, `/api/availability/blocked-times`                                         |
| Appointments | `GET /api/services/{id}/slots?date=`, `POST /api/appointments`, `GET /mine`, `PUT /{id}/confirm`, `/reject`, `/cancel` |

## Design decisions

- Times are stored in UTC. Working hours are in the provider's local time zone and converted to UTC when slots are made.
- A working day can have many periods, so a break is just the gap between two periods.
- Slots start every 30 minutes and last as long as the service.
- A Pending or Confirmed appointment blocks the slot.
- Booking checks availability again inside a database transaction with a per-provider lock, so two customers cannot take the same slot.
- A provider cannot block a time that has active appointments. He must cancel or reject them first.
- A user can only change his own data. Other people's data returns 404.
- Register does not return a token. The user logs in to get one.
- Security: JWT, roles, rate limit on auth endpoints, CORS policy, global error handling, Serilog logging.

## Not done yet

Email verification, password reset, reschedule,
AI assistant, file upload, real-time, Docker.

## Added later
| Area | Endpoint |
|---|---|
| Auth | `POST /api/auth/refresh`, `POST /api/auth/logout` (refresh token rotation) |
| Providers | `GET/PUT /api/providers/me`, `GET /api/providers/{id}` |
| Appointments | `PUT /api/appointments/{id}/complete` (provider, only after the end time) |
| Reviews | `POST /api/appointments/{id}/review` (customer, completed only, once), `GET /api/providers/{id}/reviews` |
| Notifications | `GET /api/notifications`, `PUT /api/notifications/{id}/read`, `PUT /api/notifications/read-all` |
| Admin | `GET /api/admin/users`, `PUT /api/admin/users/{id}/disable`, `PUT /api/admin/users/{id}/enable` |

An admin account is created at start from the secrets `Admin:Email` and `Admin:Password`.
Disabled users cannot log in or refresh their token. Tests use an in-memory database.

## Frontend
A Next.js app in the `frontend` folder. See `frontend/README.md`.
1. Start the API.
2. `cd frontend`, copy `.env.example` to `.env.local` and set `API_URL`.
3. `npm install` then `npm run dev`, and open http://localhost:3000
It talks to the API through a server-side proxy, and keeps the login tokens in httpOnly cookies.
