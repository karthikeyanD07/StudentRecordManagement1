# Requirement-to-test traceability

The current evidence-based status and remaining actions are maintained in the root `REQUIREMENT_VERIFICATION_MATRIX.md`. This file remains the compact architecture-level map.

| Requirement | Implementation artifacts | Verification evidence |
|---|---|---|
| AR-01 Windows/Visual Studio | solution, csproj, launchSettings, README | BLOCKED: Windows/Visual Studio not available in this execution |
| AR-02 ASP.NET Core Web API | API controllers, middleware, DI | PARTIAL: source inspected; .NET build/runtime not executed |
| AR-03 ADO.NET, no ORM | Infrastructure repositories, SQL scripts | PARTIAL: source inspected; SQL tests not executed |
| AR-04 AngularJS | wwwroot app, `$http` services/interceptor | PARTIAL: JavaScript syntax passed; Karma not run |
| AR-05 IIS Express | launchSettings | BLOCKED: IIS Express/Windows unavailable |
| AR-06 Git/GitHub | repo layout, workflow, .gitignore | PARTIAL: workflow YAML parses; CI not run |
| AR-07 JWT | JwtTokenIssuer, JwtBearer config, AuthService | PARTIAL: JWT expiry helper corrected; Jasmine/.NET tests not run |
| AR-08 registration fields | RegisterRequest/AuthService/AppUsers | PARTIAL: source inspection; runtime validation not executed |
| AR-09 password hashing | PasswordHasher<UserAccount> | PARTIAL: source inspection; tests not executed |
| AR-10 role/ownership | controller policies, JWT subject resolution | PARTIAL: source inspection; direct API tests not run |
| AR-11 xUnit/Moq | UnitTests project | BLOCKED: .NET CLI unavailable |
| AR-12 Jasmine/Karma | tests/frontend | PARTIAL: 14 specs authored; dependency restore and Karma execution blocked |
| AR-13 errors/validation | DomainException/middleware/services | PARTIAL: source inspection; runtime tests not run |
| AR-14 SQL/ERD/OOP | scripts, ERD, docs, JOIN and NOT EXISTS queries | PARTIAL: source inspection; SQL Server unavailable |
| FR-001–FR-016 | Auth/Student controllers, AngularJS views, services | PARTIAL: inspect root verification matrix for details |
| Invitation lifecycle | TeacherInviteTool + transactional repository | PARTIAL: source inspected; concurrency/rollback tests not run |
| Session lifecycle | AuthService/interceptor | PARTIAL: JWT expiry handling corrected; Karma not run |
| Responsive/editorial UI | app.css and screen templates | PARTIAL: design preserved; browser visual review unavailable |
| Deployment | deployment runbook | BLOCKED: MonsterASP.NET external verification not performed |
