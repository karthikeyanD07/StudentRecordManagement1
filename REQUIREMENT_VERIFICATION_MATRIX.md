# Requirement Verification Matrix — Increment 2

Statuses reflect inspected source and evidence actually executed. A source file's existence alone is not a PASS.

| Requirement | Implementation file(s) | Test/evidence | Status | Remaining work |
|---|---|---|---|---|
| API/Application/Infrastructure separation | `src/StudentRecords.Api`, `src/StudentRecords.Application`, `src/StudentRecords.Infrastructure` | Solution structure inspection | PARTIAL | Build and dependency-direction verification |
| ASP.NET Core / .NET 10 | API `.csproj`, solution | Project XML parses; .NET CLI unavailable | PARTIAL | Restore/build with .NET 10 |
| Direct ADO.NET; no ORM replacement | `Infrastructure/SqlRepositories.cs`, project references | Source inspection | PARTIAL | Compile and execute SQL integration tests |
| SQL Server schema, keys, indexes, constraints | `database/scripts/002_*`, `003_*` | SQL integration tests exist; SQL Server unavailable | PARTIAL | Apply to clean SQL Server and execute tests |
| Registration fields and Student/Teacher role rules | `AuthController.cs`, `Application/Services.cs`, `AuthService` | Existing unit tests/source inspection | PARTIAL | Execute unit/API tests; confirm all validation boundaries |
| Password hashing | `Application/Services.cs`, API DI | Source inspection | PARTIAL | Execute password hash/verification tests |
| Teacher invitation single-use and expiry | `Infrastructure/SqlRepositories.cs`, `TeacherInviteTool` | Transactional conditional consume inspected | PARTIAL | Execute expired/reused/rollback/concurrent-consumption SQL tests |
| JWT issuer/audience/signature/lifetime/role | `Security/JwtTokenIssuer.cs`, `Program.cs` | Source inspection; authorization tests present | PARTIAL | Execute token validation matrix |
| 20-minute token; sessionStorage; no refresh token | `auth.service.js`, `auth.interceptor.js` | Added JWT lifecycle tests; JS syntax passed | PARTIAL | Run Karma; browser session/expiry verification |
| JWT expiry helper defect | `auth.service.js` | `node --check`; new valid/expired/malformed/missing-exp tests authored | PARTIAL | Execute Jasmine/Karma tests |
| Student own-record ownership | `StudentsController.cs`, `StudentService`, SQL repository | Endpoint derives user from `sub`; test authored | PARTIAL | Execute direct API ownership tests with database |
| Teacher CRUD/search/pagination | `StudentsController.cs`, `StudentService`, SQL repository, AngularJS controllers | CRUD HTTP tests authored; source inspection | PARTIAL | Execute frontend and SQL-backed workflow tests |
| RowVersion concurrency | SQL schema/repository/update DTO | Source inspection; test expectations documented | PARTIAL | Execute stale-update and concurrent-modification integration tests |
| SQL integration tests do not silently pass when DB missing | `SqlSchemaIntegrationTests.cs` | Static inspection confirms required connection throws | PARTIAL | Compile and run against SQL Server |
| Integration test compilation defect | `SqlSchemaIntegrationTests.cs` | `output` reference removed; .NET unavailable | PARTIAL | Confirm compilation in CI |
| CI provisions real SQL Server | `.github/workflows/ci.yml` | YAML parses; SQL service and schema steps inspected | PARTIAL | Run workflow; confirm container sqlcmd path and database setup |
| Authorization tests independent of DB | `AuthorizationPipelineTests.cs`, `SrmsFactory` | Test source inspected | PARTIAL | Run integration/API pipeline tests |
| AngularJS runtime dependencies | `package.json`, vendor script, `index.html`, API `.csproj` | Vendor script syntax passed; publish target added | PARTIAL | Generate complete lockfile; npm ci; publish and verify assets |
| Complete reproducible npm lockfile | `tests/frontend/package-lock.json` | npm lock generation attempted; registry unreachable | FAIL | Regenerate full lockfile online, commit, verify clean `npm ci` |
| Jasmine/Karma minimum two AngularJS controllers/services | `tests/frontend/spec/auth.interceptor.spec.js`, `karma.conf.js` | 14 frontend specs authored; JS syntax passed | PARTIAL | Restore dependencies and run Karma; add/adjust cases from actual failures |
| Frontend auth/register/student/teacher workflows | AngularJS controllers/services and spec | Tests authored for auth lifecycle, registration, own record, teacher list and CRUD | PARTIAL | Execute tests and cover 401/403, error/loading, search/pagination outcomes |
| API response contract/status codes | API controllers/contracts/middleware | Source inspection and API contract docs | PARTIAL | Execute HTTP contract and error-path tests |
| Error handling, logs, redaction, safe responses | `SafeExceptionMiddleware.cs`, `Program.cs` | Source inspection | PARTIAL | Runtime negative tests and log inspection |
| Japanese editorial UI and responsive design | `wwwroot/index.html`, `views`, `css/app.css` | Source files retained; no browser available | PARTIAL | Desktop/mobile browser visual review |
| Stable `data-testid` inventory | `docs/test-id-inventory.md`, AngularJS views | Documentation/source inspection | PARTIAL | Automated DOM assertion / manual evaluator review |
| TeacherInviteTool and synthetic seeding | `tools/TeacherInviteTool`, `tools/SyntheticSeedTool` | Source files retained | PARTIAL | Compile and run against disposable SQL database |
| Unit tests xUnit/Moq | `tests/StudentRecords.UnitTests` | Test sources retained; .NET unavailable | PARTIAL | Run and record actual pass/fail counts |
| Local Visual Studio / IIS Express | solution, `launchSettings.json`, README | Environment unavailable | BLOCKED | Verify on Windows with Visual Studio and HTTPS |
| MonsterASP.NET free-only deployment | `docs/deployment-runbook.md` | Runbook retained; no external access | BLOCKED | Verify actual free control panel, deploy, smoke test, record URL |
| No secrets / no real student data in ZIP | `.gitignore`, example config, synthetic seed | Static file inspection required at final clean packaging | PARTIAL | Run secret scan and full archive audit |
| Documentation matches implementation | README and `docs/*` | Documentation updated for known lockfile blocker | PARTIAL | Reconcile after runtime tests and final deployment |
| Original stored-procedure requirement | `database/scripts/004_CreateStoredProcedures.sql`; original brief absent | Master specification has no stored-procedure wording | BLOCKED | Obtain original assignment brief and verify exact requirement |
| Final clean-clone build/publish | Repository and CI | Not executable here | BLOCKED | Complete after lockfile, SDK, SQL and browser prerequisites |

## Status definitions

- **PASS** — implemented and verified by executed evidence.
- **PARTIAL** — source exists or was corrected, but behaviour/build/runtime verification remains incomplete.
- **FAIL** — a confirmed missing or defective requirement remains.
- **BLOCKED** — environment or missing source prevents verification.
- **NOT APPLICABLE** — supported by the authoritative specification.
