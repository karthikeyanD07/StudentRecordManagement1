# Student Records Management System

A Windows web application for Assignment 1, implemented to the Master Implementation Specification v2.0. The original 34-page specification is included under `specification/`. The product is a Student/Teacher registry: Students self-register and read only their own linked record; Teachers register with a one-time invitation and manage StudentRecord CRUD.

## Locked stack
- .NET 10 LTS / ASP.NET Core Web API / C#
- Microsoft SQL Server and direct `Microsoft.Data.SqlClient` ADO.NET (no ORM or micro-ORM)
- AngularJS 1.8.x, served locally from the API origin
- IIS Express local hosting
- xUnit + Moq backend unit tests; SQL Server integration tests
- Jasmine + Karma frontend tests
- MonsterASP.NET free tier only for public hosting; no Azure, alternative provider, billing, paid add-ons or payment method

## Features
- Open Student registration; Teacher registration requires a cryptographically random, single-use invitation expiring after 72 hours by default.
- ASP.NET Core adaptive password hashing; generic invalid login; role integrity.
- 20-minute HS256 JWT; `sessionStorage`; no refresh token. Logout clears local state only; a copied JWT remains valid until expiry.
- Teacher list, eligible Student lookup, create/read/update/delete; pagination (20 default, 50 max), search and RowVersion 409 conflict handling.
- Student `/api/students/me` reads only the authenticated Student's own record; explicit not-yet-assigned state.
- Responsive light Japanese editorial visual system, semantic controls, keyboard focus and stable `data-testid` attributes.
- Typed ADO.NET parameters, SqlDataReader, bounded SqlDataAdapter/DataTable Teacher list, SQL transactions and SQL constraints.

## Repository map
- `src/StudentRecords.Api` — Web API, security middleware, JWT and AngularJS `wwwroot`.
- `src/StudentRecords.Application` — use cases, validation, contracts and abstractions.
- `src/StudentRecords.Infrastructure` — SQL Server ADO.NET repositories.
- `tools/TeacherInviteTool` — local invitation maintenance utility.
- `tools/SyntheticSeedTool` — creates one synthetic Student + linked StudentRecord with a generated password printed once.
- `tests/StudentRecords.UnitTests` — xUnit/Moq unit tests.
- `tests/StudentRecords.IntegrationTests` — dedicated SQL Server test-database checks.
- `tests/frontend` — Jasmine/Karma tests and AngularJS vendor script.
- `database/scripts` and `database/diagrams` — schema lifecycle and ERD.
- `docs` — architecture, API, data dictionary, traceability, security, test IDs and deployment runbook.

## Prerequisites
Windows, compatible Visual Studio Community with ASP.NET/web workload and .NET 10 SDK, SQL Server Developer/Express, SSMS or equivalent, Git for Windows, Node.js LTS and Chrome/Chromium for Karma. The execution environment used to assemble this ZIP did not contain the .NET SDK, SQL Server or Chrome, so builds, SQL integration, IIS Express and browser tests are **not claimed as executed**.

## Local setup
1. Create a local SQL Server database. Run `database/scripts/001_CreateDatabaseOrSchema.sql` only if local database creation is permitted, then run `002_CreateTablesAndConstraints.sql` and `003_CreateIndexes.sql` against that database. `005` documents the framework-aware synthetic seeder; run `dotnet run --project tools/SyntheticSeedTool` only against a local/test database. `006` is destructive and local/test-only.
2. Set API User Secrets (from the repository root; replace the local connection string and generate a fresh random signing key):
   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=StudentRecordsManagement_Dev;..." --project src/StudentRecords.Api
   dotnet user-secrets set "Jwt:Issuer" "StudentRecordsManagement" --project src/StudentRecords.Api
   dotnet user-secrets set "Jwt:Audience" "StudentRecordsManagement.Web" --project src/StudentRecords.Api
   dotnet user-secrets set "Jwt:SigningKey" "<random-secret-at-least-32-bytes>" --project src/StudentRecords.Api
   ```
   The expected settings are:
   - `ConnectionStrings:DefaultConnection`
   - `Jwt:Issuer`
   - `Jwt:Audience`
   - `Jwt:SigningKey` — cryptographically random secret, minimum 32 bytes.
3. In `tests/frontend`, restore dependencies with `npm ci`, then run `npm run vendor` and `npm test`. The package manifest pins AngularJS and angular-route 1.8.3. The supplied baseline lockfile was incomplete and could not be regenerated here because the npm registry was unreachable and the npm cache was empty. Before relying on reproducible frontend builds, run `npm install --package-lock-only` in a network-enabled environment, inspect and commit the complete generated lockfile, then confirm `npm ci` succeeds from a clean extraction. Do not use `npm install` as an unrecorded CI fallback. `npm run vendor` copies the runtime into `wwwroot/lib`; no public CDN is used.
4. Open `StudentRecordsManagement.sln`, set `StudentRecords.Api` as startup project, select IIS Express and run over HTTPS.
5. Register a Student. Generate a Teacher invitation with the local tool and register a Teacher.
6. Run backend tests and SQL integration tests only against a dedicated disposable test database.

## Invitation tool
Set `ConnectionStrings__DefaultConnection` in the process environment or secure local secret store:
- `dotnet run --project tools/TeacherInviteTool -- create`
- `dotnet run --project tools/TeacherInviteTool -- create 24`
- `dotnet run --project tools/TeacherInviteTool -- list`
- `dotnet run --project tools/TeacherInviteTool -- revoke <invitationId>`

The raw token is printed once. Deliver it out-of-band. Never commit or log it.

## Verification commands
```powershell
dotnet restore StudentRecordsManagement.sln
dotnet build StudentRecordsManagement.sln -c Release
dotnet test StudentRecordsManagement.sln -c Release
cd tests/frontend
npm install
npm ci
npm run vendor
npm test
```
Set `SRMS_TEST_CONNECTION` to a dedicated SQL Server test database before integration tests. The integration test reports an explicit unconfigured skip message if it is absent; that is not proof of SQL integration.

## Deployment
Follow `docs/deployment-runbook.md`. Public hosting is limited to MonsterASP.NET free tier. The user must verify current runtime, free-tier quotas, database, HTTPS and secure host configuration in the actual provider control panel. This ZIP does not contain a publish profile, credentials, invitation code or verified public URL. Deployment is not claimed complete.

## Scope boundaries
No attendance, marks, grades, courses, subjects, fees, timetable, analytics, Admin role, parent accounts, email verification, password reset, email notifications, payment, mobile app, microservices, distributed cache, message broker, refresh token, social login, profile editing, email/password change or public account deletion.

## Accepted limitations
AngularJS is legacy/EOL but required by the assignment. `sessionStorage` is JavaScript-readable. A copied JWT is not revoked by logout and remains valid until expiry. No provider-managed backups are relied upon; loss of live hosted data is accepted. Use synthetic evaluator data only.

## Completion status
This is a generated implementation source package, not a certified production release. The .NET SDK/SQL Server/Chrome/Visual Studio/MonsterASP control panel were unavailable in the assembly environment. Run the verification matrix and complete the visual review, integration tests, clean-clone build, local IIS Express verification and externally verified MonsterASP free-tier deployment before calling the assignment complete.
