# Local and MonsterASP.NET deployment runbook

## Local prerequisites
- Windows + Visual Studio Community with ASP.NET/web workload and .NET 10 SDK.
- SQL Server Developer or Express and SSMS/equivalent.
- Git for Windows; Node.js LTS; supported browser.
- Install the pinned frontend dependencies from `tests/frontend` and run `npm run vendor` to populate local AngularJS files under `wwwroot/lib`.

## Local setup
1. Create a local SQL Server database and execute scripts `001` through `003` in order. `005` documents the framework-aware synthetic seeder tool; run that tool only against a local/test database. `006` is destructive and guarded for development/test only.
2. Set User Secrets for the API project: `ConnectionStrings:DefaultConnection`, `Jwt:Issuer`, `Jwt:Audience`, and `Jwt:SigningKey`. Generate a random signing key with at least 32 random bytes. Never commit secrets.
3. Open `StudentRecordsManagement.sln` in compatible Visual Studio Community, set `StudentRecords.Api` as startup project and choose IIS Express.
4. Run API and browser smoke tests. Register a Student. Create a Teacher invitation with `TeacherInviteTool` and register a Teacher.
5. Run backend unit tests, SQL integration tests against a dedicated disposable database, and Jasmine/Karma tests. Record actual results; do not infer success from source files.

## Synthetic demo data
For a local/dedicated test database only, run `dotnet run --project tools/SyntheticSeedTool`. It creates a synthetic Student and linked StudentRecord, hashes a generated password with ASP.NET Core PasswordHasher and prints the generated email/password once. Store the credentials securely; do not commit them. The `005` SQL script documents this framework-aware seed tool.

## Teacher invitation tool
Set `ConnectionStrings__DefaultConnection` in the local process environment (or secure local secret store), then run:
- `dotnet run --project tools/TeacherInviteTool -- create` (72 hours)
- `dotnet run --project tools/TeacherInviteTool -- create 24`
- `dotnet run --project tools/TeacherInviteTool -- list`
- `dotnet run --project tools/TeacherInviteTool -- revoke <invitationId>`
The raw token is printed once and must be delivered privately. Never paste it into Git, chat logs, CI or screenshots.

## MonsterASP.NET free-only deployment
1. User manually creates/activates one free website and one free SQL Server database without entering payment details or activating paid features.
2. Verify current .NET runtime, SQL Server version, free storage/RAM/traffic and deployment features in the actual provider panel.
3. Provision database through provider-supported tools and apply schema scripts. Do not run development reset/seed scripts against the public database.
4. Configure hosted connection string, JWT issuer, audience and signing key using secure host configuration. If secure configuration is unavailable, STOP.
5. Use the provider's application/local connection string for hosted website-to-database traffic. Remote SQL access, if needed for provisioning, must be temporary and restricted to the operator IP; disable it afterward.
6. Publish the ASP.NET Core app in Release mode using the provider-supported Web Deploy route. Keep `.publishSettings` private and outside Git.
7. Verify from an external/private browser: Student signup/login, Teacher invite registration/login, Teacher CRUD, Student own record, direct Student denial, 401/403 behaviour and HTTPS.
8. Record the public URL only after external verification. This package contains no claimed live URL and does not claim deployment has occurred.

No Azure, alternative host, custom domain, email account, paid plan, paid add-on, paid runner, backup service or billing setup is permitted.
