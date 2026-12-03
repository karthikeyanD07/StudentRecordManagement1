# Remaining Work — Increment 2

## 1. Code defects / implementation follow-up

- [ ] Complete the frontend package lockfile. Baseline `package-lock.json` contains no resolved package records. Regenerate in a network-enabled environment using the exact pinned `package.json`; inspect and commit the generated lockfile.
- [ ] Re-run and refine the new frontend specs. Source syntax passed, but Jasmine/Karma has not executed.
- [ ] Review the SQL Server CI service image's `sqlcmd` path and execute the workflow to validate readiness, schema mounting, schema application and test connection.
- [ ] Reconcile the full implementation against the original assignment brief when supplied, especially the stored-procedure question.

## 2. Missing / unexecuted tests

- [ ] Execute xUnit/Moq unit tests and record exact counts.
- [ ] Execute SQL-backed integration tests against a dedicated disposable database.
- [ ] Add/execute concurrent invitation consumption and rollback tests.
- [ ] Execute duplicate email/enrollment/StudentRecord, RowVersion conflict, Student ownership and Teacher direct-API authorization cases.
- [ ] Execute Jasmine/Karma frontend tests after `npm ci`.
- [ ] Complete frontend cases for API error/loading/empty states, 401 vs 403 behaviour, search/pagination, teacher create/update/delete failure/conflict, and role-based control visibility.
- [ ] Run clean-clone restore/build/test and publish.

## 3. Database verification

- [ ] Provision SQL Server Developer/Express locally or use CI's SQL Server service.
- [ ] Apply `002_CreateTablesAndConstraints.sql` and `003_CreateIndexes.sql` to a fresh test database.
- [ ] Execute all SQL integration tests.
- [ ] Verify invitation expiry/reuse/concurrency, transaction rollback, FK/unique constraints and RowVersion behaviour.

## 4. Frontend verification

- [ ] Generate and commit complete `tests/frontend/package-lock.json`.
- [ ] Run `npm ci`, `npm run vendor`, and `npm test` from a clean extraction.
- [ ] Confirm `wwwroot/lib/angular.min.js` and `angular-route.min.js` are generated.
- [ ] Run Release `dotnet publish`; verify both vendor assets and all CSS/JS/views are present in publish output.
- [ ] Verify no `localhost` production API references or browser console errors.
- [ ] Approve desktop and mobile layouts in a real browser.

## 5. IIS Express verification

- [ ] On Windows, install Visual Studio Community with ASP.NET/web workload and .NET 10 SDK.
- [ ] Configure local User Secrets and SQL Server.
- [ ] Open the solution, run with IIS Express/HTTPS, and execute Student registration, Teacher invitation registration, login, Teacher CRUD and Student own-record flows.

## 6. Deployment prerequisites

- [ ] Confirm the current MonsterASP.NET free tier supports the selected .NET runtime, SQL Server database, secure app settings and publish method.
- [ ] Provision only the free website/database; do not add payment details or paid services.
- [ ] Deploy and run the evaluator smoke test using synthetic data only.
- [ ] Record the public URL only after external verification.

## 7. Manual configuration

- [ ] Configure `ConnectionStrings__DefaultConnection`, `Jwt__Issuer`, `Jwt__Audience`, and a random `Jwt__SigningKey` in secure local/host settings.
- [ ] Generate Teacher invitations out-of-band; never commit invitation codes or evaluator passwords.
- [ ] Keep `.publishSettings` and all real credentials outside source control and ZIP archives.

## 8. External hosting / accepted limitations

- [ ] Public deployment is not verified.
- [ ] IIS Express is not verified.
- [ ] Provider-managed backups remain intentionally out of scope; schema and synthetic seed data cannot restore later live student records.
- [ ] AngularJS 1.8.x is end-of-life but retained because it is a fixed assignment decision.
