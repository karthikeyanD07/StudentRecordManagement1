# Test Execution Report — Increment 2

## Environment

- JavaScript runtime: Node.js available.
- npm: available, but npm registry DNS was unavailable and the npm cache was empty.
- .NET SDK/CLI: unavailable/not executable.
- SQL Server / `sqlcmd`: unavailable.
- Windows / IIS Express: unavailable.
- Chrome/Karma dependencies: not restored.

## Executed checks

| Suite/check | Exact command | Result | Evidence |
|---|---|---|---|
| JavaScript syntax | `node --check <file>` for every `*.js` in the project | PASS — 13 files, 0 syntax failures | Executed individually after edits |
| API project XML | Python `xml.etree.ElementTree.parse` on `src/StudentRecords.Api/StudentRecords.Api.csproj` | PASS | Project XML parsed |
| CI workflow YAML | Python `yaml.safe_load` on `.github/workflows/ci.yml` | PASS | Parsed `backend` and `frontend` jobs |
| npm dependency lock generation | `npm install --package-lock-only --ignore-scripts --fetch-retries=0 --fetch-timeout=15000` | BLOCKED | `EAI_AGAIN` resolving `registry.npmjs.org` |
| Frontend dependency restore | `npm ci --ignore-scripts --offline` | BLOCKED/FAIL | `ENOTCACHED`; no cached Angular package |
| Jasmine/Karma | `npm test -- --single-run` | NOT RUN | Karma executable unavailable/permission denied because dependencies were not installed |
| .NET environment | `dotnet --info` | BLOCKED | `dotnet` CLI unavailable/not executable |
| .NET restore | `dotnet restore StudentRecordsManagement.sln` | NOT RUN | Blocked by missing .NET CLI |
| .NET build | `dotnet build StudentRecordsManagement.sln --configuration Release --no-restore` | NOT RUN | Blocked by missing .NET CLI |
| xUnit/Moq and SQL integration | `dotnet test StudentRecordsManagement.sln --configuration Release` | NOT RUN | Blocked by missing .NET CLI and SQL Server |
| SQL schema | Apply `002_CreateTablesAndConstraints.sql` and `003_CreateIndexes.sql` to dedicated SQL Server test DB | NOT RUN | No SQL Server or `sqlcmd` available |
| IIS Express | Run API via Visual Studio IIS Express/HTTPS | NOT RUN | Windows/IIS Express unavailable |
| MonsterASP.NET | Deploy and execute external smoke test | NOT RUN | No hosting account/control-panel access in this execution |

## Interpretation

A syntax check is not a frontend test. YAML/XML parsing is not a CI execution. The source-level corrections have been made, but no .NET build, xUnit run, Karma run, SQL integration run, IIS Express smoke test, or public deployment is claimed as passed.

The SQL integration tests now require `SRMS_TEST_CONNECTION`; they no longer convert missing database configuration into a passing assertion. CI is configured to provision a dedicated SQL Server service and apply the schema, but the workflow itself has not run in this environment.
