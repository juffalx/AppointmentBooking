# Appointment Booking - Frontend

Next.js (App Router), TypeScript and Tailwind. It talks to the ASP.NET Core API.

## Run
1. Start the API (`dotnet run --project src/AppointmentBooking.Api` from the repo root).
2. Copy `.env.example` to `.env.local` and set `API_URL` to the API address.
3. `npm install` then `npm run dev`, and open http://localhost:3000

## How it works
- The browser never talks to the API directly. It calls `/api/bff/...` on the Next.js server.
- The login tokens are saved in httpOnly cookies, so JavaScript in the page cannot read them.
- The proxy adds the token to each call, and renews it with the refresh token when it has expired.
- Pages for a signed-in role check the cookie on the server and redirect to the login page when it is missing.
  The API still checks every permission itself.

## Pages
| Page | Who |
|---|---|
| `/services`, `/services/[id]` | Everyone (booking needs a customer account) |
| `/login`, `/register` | Everyone |
| `/dashboard`, `/notifications` | Any signed-in user |
| `/appointments` | Customer, Provider |
| `/provider` | Provider: profile, services, working hours, days off |
| `/admin` | Admin: users |

## Limits
- The token renewal lock works in one server process only.
- `NODE_TLS_REJECT_UNAUTHORIZED=0` in `.env.local` is for local development only.
