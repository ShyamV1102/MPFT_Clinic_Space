# MPFT Clinic Space

A small internal web application for requesting clinical space across MPFT sites. Requesters submit a request for a building and time slot. Administrators review each request and accept or reject it, and the requester is notified by email.

Built for the MPFT Applications Developer (Band 6) practical exercise.

## Tech stack

| Layer | Technology |
|---|---|
| Frontend | Angular 22 (NgModule setup, reactive forms, signals) |
| API | ASP.NET Core Web API (.NET 10) |
| Data access | Entity Framework Core 10, code-first migrations |
| Database | SQL Server LocalDB |
| Authentication | JWT bearer tokens, passwords hashed with ASP.NET Core `PasswordHasher` |
| Tests | xUnit and Moq |

The team's stack uses React. I used Angular because it is the frontend framework I have used in production, so I can explain and support every part of this code. Both are component-based TypeScript frameworks, so the structure would carry across.

## Prerequisites

- Windows with Visual Studio 2026 (ASP.NET and web development workload), or the .NET 10 SDK
- SQL Server LocalDB (installed with Visual Studio)
- Node.js LTS and npm

## Running locally

### 1. Clone and install frontend packages

```
git clone https://github.com/ShyamV1102/MPFT_Clinic_Space.git
cd MPFT_Clinic_Space/mpft_clinic_space.client
npm install
```

### 2. Set the JWT signing key

The signing key is not stored in the repository. Set it with User Secrets (any random string of at least 32 characters):

```
cd ../MPFT_Clinic_Space.Server
dotnet user-secrets set "Jwt:Key" "replace-with-a-random-string-of-at-least-32-characters"
```

The app stops at startup with a clear message if the key is missing or too short.

### 3. Create the database

The connection string in `MPFT_Clinic_Space.Server/appsettings.json` points to `(localdb)\MSSQLLocalDB` with a database called `MPFT_Clinic_Space`.

In Visual Studio Package Manager Console:

```
Update-Database -Project MPFT_Clinic_Space.Data -StartupProject MPFT_Clinic_Space.Server
```

Or from the solution folder with the EF Core CLI (`dotnet tool install --global dotnet-ef` if not installed):

```
dotnet ef database update --project MPFT_Clinic_Space.Data --startup-project MPFT_Clinic_Space.Server
```

Migrations:

| Migration | What it does |
|---|---|
| `InitialCreate` | Users, Regions, Sites, Buildings and ClinicalSpaceRequests tables with foreign keys |
| `AddConstraints` | Unique indexes on region, site and building names, and a length limit on `PasswordHash` |

### 4. Run the application

Open `MPFT_Clinic_Space.slnx` in Visual Studio, set `MPFT_Clinic_Space.Server` as the startup project and press F5. The Angular dev server starts automatically through the SPA proxy.

- App: https://localhost:55179
- API: https://localhost:7226

### Seed data

On first startup the app seeds the data supplied with the exercise from `MPFT_Clinic_Space.Data/SeedData`:

- 11 regions, 22 sites and 44 buildings (`locations.json`)
- 14 users, 4 administrators and 10 requesters (`users.json`)

Passwords are hashed as they are seeded. Only the hashes are stored in the database. Seeding only runs when the tables are empty, so restarting the app does not create duplicates.

Demo accounts:

| Role | Email | Password |
|---|---|---|
| Administrator | pat.jones@example.nhs.uk | AdminPass!23 |
| Requester | riley.green@example.nhs.uk | Password123! |
| Requester | morgan.wood@example.nhs.uk | Password123! |

All users in `users.json` can sign in.

## Running the tests

From the solution folder:

```
dotnet test
```

Or use Test Explorer in Visual Studio. There are 13 unit tests on the service layer. The data layer and email service are replaced with Moq fakes, so the tests need no database.

| Area | What is tested |
|---|---|
| Creating a request | Terms not accepted, end before start, start in the past, building that does not exist, valid request saved as Submitted with the requester ID from the token |
| Processing a request | Status other than Accepted or Rejected, request already processed, email sent to the requester, approval still succeeds if the email fails |
| Viewing a request | Request not found |
| Login | Unknown email and wrong password return the same message, valid login returns a token with the correct claims |

## Email notifications

When an administrator accepts or rejects a request, the requester receives an email.

For local development the email is written as a `.eml` file to an `EmailOutbox` folder (`Email:OutputDirectory` in `appsettings.json`). When run from Visual Studio this folder is created inside `MPFT_Clinic_Space.Server`. A `.eml` file opens in Outlook or Windows Mail as a normal email.

To verify:

1. Sign in as a requester and submit a request.
2. Sign out, sign in as `pat.jones@example.nhs.uk` and accept or reject the request.
3. Open the newest file in `EmailOutbox`.

Sending is behind an `IEmailService` interface. Switching to real email means adding an SMTP implementation and changing one line of dependency injection. If sending fails, the error is logged and the approval still succeeds, because the decision is already saved.

## Architecture

The backend uses an n-tier structure, the same layering I used in production at Bajaj Finserv.

| Project | Responsibility |
|---|---|
| `MPFT_Clinic_Space.Server` | Controllers. Read the request, take the user ID and role from the token, return the HTTP response. |
| `MPFT_Clinic_Space.Services` | Business rules and validation, JWT generation, email |
| `MPFT_Clinic_Space.Data` | EF Core DbContext, entities, DTOs, data access classes, migrations and seeding |
| `MPFT_Clinic_Space.Tests` | xUnit tests for the service layer |
| `mpft_clinic_space.client` | Angular frontend |

Each layer depends on interfaces, registered with dependency injection. This is what lets the tests replace the data layer with fakes.

### API endpoints

| Method | Endpoint | Role |
|---|---|---|
| POST | `/api/Auth/login` | Anyone |
| GET | `/api/Location/GetRegionList` | Requester |
| GET | `/api/Location/GetSiteList/{regionId}` | Requester |
| GET | `/api/Location/GetBuildingList/{siteId}` | Requester |
| POST | `/api/ClinicSpaceRequest/CreateRequest` | Requester |
| GET | `/api/ClinicSpaceRequest/GetRequestList` | Requester (own requests), Administrator (all requests) |
| GET | `/api/ClinicSpaceRequest/GetRequestById/{requestId}` | Requester (own requests only), Administrator |
| POST | `/api/ClinicSpaceRequest/RequestApproval` | Administrator |

### Data model

- `Region` has many `Site`, and `Site` has many `Building`
- `ClinicalSpaceRequest` links to the `Building`, the requesting `User` and the `User` who processed it
- Status is stored as text (Submitted, Accepted, Rejected) so the table can be read without the code
- Deleting a user or building with requests is blocked, so request history cannot be lost
- Unique indexes on user email and on location names prevent duplicates at database level

## Security decisions

- **Password storage.** Passwords are hashed with `PasswordHasher` (PBKDF2 with a salt). Plain text passwords are never stored.
- **Login responses.** An unknown email and a wrong password return the same message, so the response does not reveal which accounts exist.
- **Identity from the token.** The requester ID always comes from the validated token, never from the request body, so a user cannot submit a request in someone else's name.
- **Object-level access.** A requester who asks for another user's request gets a 404. The ownership check is part of the database query, and a 404 does not confirm the request exists.
- **Role-based access.** Endpoints use `[Authorize(Roles = ...)]`. The Angular route guard only decides what to show. The API enforces access on every call.
- **Input DTOs.** The API accepts DTOs, not entities, so a client cannot set fields such as status, requester or timestamps.
- **Server-side validation.** Every rule checked in the form is checked again on the server, because client validation can be bypassed.
- **No double processing.** Accept and reject run as one conditional update (`WHERE Id = @id AND Status = 'Submitted'`). If two administrators act at the same time, only one succeeds.
- **Secrets.** The JWT key is kept in User Secrets, outside the repository.
- **Errors.** Unhandled exceptions return a ProblemDetails response without a stack trace.

## Assumptions

- Cost code has no defined format, so any text up to 50 characters is accepted.
- Requested start and end times are UK local time, since all sites are in England. A request cannot start in the past, and the end must be after the start.
- Created, updated and processed timestamps are stored in UTC. The frontend displays them as UK time, which is correct in winter. Supporting British Summer Time would need UTC-aware serialisation.
- The terms and conditions are a placeholder. The time they were accepted is stored with the request.
- Only requests with status Submitted can be accepted or rejected. A decision is final.
- Users land on their request list after signing in, since that is their most frequent task.

## Trade-offs

- **JWT in session storage.** Simple for the exercise, and cleared when the tab closes. JavaScript can read it, so an XSS bug could expose it. An HttpOnly cookie would avoid that. In production, sign-in would use Microsoft Entra.
- **Three location endpoints.** The dropdowns load sites and buildings on demand. With this small data set, one endpoint returning the whole tree would also work.
- **File-based email.** Easy to run and check locally, but nothing is actually delivered.
- **Service-layer tests only.** Business rules are covered. There are no controller, integration or frontend tests yet.

## With more time

- Microsoft Entra sign-in in place of local passwords
- Integration tests against a test database, and Angular component tests
- Filtering and sorting on the administrator request list
- A reason field when rejecting a request
- Clash detection so the same building cannot be booked twice for overlapping times
- UTC-aware date handling throughout
- Real email delivery through SMTP or Microsoft Graph

## Screenshots

Screenshots are in `docs/screenshots`:

1. Login page
2. Login with incorrect details
3. New request form, including validation messages
4. My Requests with request statuses
5. Request detail as a requester
6. Administrator request list
7. Administrator accepting a request
8. Email notification (`.eml` file)
9. A requester trying to open another user's request (404)

## Use of AI tools

I used Claude (Anthropic) as a reviewer and pair programmer. I chose the architecture and wrote the backend controllers, services and data access myself. Claude reviewed each stage, flagged issues and supplied code for specific parts, including the EF Core configuration, seeding, JWT setup, the email service and much of the Angular frontend. I reviewed every suggestion before using it, asked why when something was unclear, and adapted it to the design. I checked the generated SQL with `Script-Migration`, tested every endpoint in Postman including invalid and unauthorised requests, walked through each user journey in the browser, and wrote most of the unit tests myself.
