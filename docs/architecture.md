# Architecture and design decisions

## Runtime topology
One ASP.NET Core .NET 10 Web API application serves both the AngularJS 1.8.x static application (`wwwroot`) and `/api` endpoints from one origin. Local hosting uses IIS Express. Public hosting is restricted to MonsterASP.NET's free tier, subject to live compatibility checks.

## Dependency direction
- `StudentRecords.Api`: controllers, middleware, authentication, DI and static-file hosting.
- `StudentRecords.Application`: use cases, validation, DTO/domain models and repository/token abstractions.
- `StudentRecords.Infrastructure`: Microsoft.Data.SqlClient connection factory, parameterized repositories, transactions and SQL mapping.
- `tools/TeacherInviteTool`: local maintenance console for secure invitation creation/list/revocation.
- `tests`: xUnit/Moq unit tests, SQL Server integration checks, Jasmine/Karma frontend tests.

Application does not reference Infrastructure. API is the composition root. No ORM or micro-ORM is used.

## Identity and data ownership
`AppUsers` is the authentication identity source. `StudentRecords` stores only EnrollmentNumber, Department and YearOfStudy. One Student account can have zero or one StudentRecord. Teacher identity is never eligible for a StudentRecord. Student ownership is resolved from the signed JWT `sub` claim. Authenticated requests also re-check the account's active state and role against SQL.

## Security model
Passwords use ASP.NET Core PasswordHasher. Teacher invitations are 256-bit random values; SHA-256 hashes are stored and atomically consumed with Teacher account creation. JWTs use HS256, 20-minute expiry and sessionStorage. There is no refresh endpoint and no server-side token revocation; copied tokens remain usable until expiry. See `security-review.md`.

## ADO.NET evidence
The SQL repositories use SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter/DataTable (bounded Teacher list page, maximum 50 rows), and SqlTransaction. User values are typed parameters. Search fields are fixed and ORDER BY clauses are server-authored.
