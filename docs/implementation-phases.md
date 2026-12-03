# Implementation phases and gates

| Phase | Work | Gate |
|---|---|---|
| 0 — Specification intake | Read v2.0, inspect repository/environment | Readiness report lists facts, prerequisites and compatibility risks |
| 1 — Environment compatibility | Verify Visual Studio Community, .NET 10 SDK, SQL Server/SSMS, Node/Git and MonsterASP free plan | Selected versions build, test and run locally/hosted |
| 2 — Skeleton/design freeze | Solution/projects, dependency direction, routes, design tokens, DTOs and SQL model | No conflicting boundaries or unresolved decisions |
| 3 — Database foundation | Schema, constraints, indexes, invitation table, synthetic seed, ERD/data dictionary | Clean initialization and integrity tests pass |
| 4 — ADO.NET infrastructure | Connection factory, repositories, reader/adapter, transactions and mapping | Real SQL integration tests pass |
| 5 — Authentication/invitation | Password hashing, Student registration, Teacher invite, login, JWT and session | Role elevation, invite reuse and token tests pass |
| 6 — StudentRecord API | Teacher list/eligible/CRUD, Student own-record, pagination and concurrency | API contract and authorization matrix pass |
| 7 — Backend tests | xUnit/Moq and SQL/API integration tests | Assignment minimums pass and evidence is saved |
| 8 — AngularJS application | Routes, services, interceptor, forms, dashboards, test IDs and editorial design | Teacher/Student workflows work against real API |
| 9 — Frontend tests | Jasmine/Karma service/controller/role/session tests | Assignment frontend minimums pass |
| 10 — Defensive regression | End-to-end, direct API attacks, concurrency, invalid inputs, DB outage and regression | No unresolved critical/high issue without explicit acceptance |
| 11 — Local IIS Express | Clean local setup, database initialization, auth and role workflows | Local acceptance checklist passes |
| 12 — Public free-tier deployment | MonsterASP only, secure secrets, SQL connectivity and external workflows | Externally verified public app; no billing |
| 13 — Final audit/handover | Clean clone, full tests, traceability, security, docs and evaluator guide | Every mandatory requirement has evidence or explicit limitation |
