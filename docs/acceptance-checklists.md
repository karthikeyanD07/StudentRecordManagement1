# Assignment acceptance and adversarial review checklists

These are gates, not claims of completion. Check an item only after recording evidence.

## Functional acceptance
- [ ] Student can self-register with Name, DOB, Email and Password.
- [ ] Teacher registration requires a valid one-time invitation.
- [ ] Invitation is cryptographically random, hashed at rest, single-use and expires.
- [ ] Concurrent reuse of one invitation cannot create two Teacher accounts.
- [ ] Passwords are adaptive-hashed and never returned or logged.
- [ ] Login returns a valid 20-minute JWT with correct role claims.
- [ ] sessionStorage persists token across same-tab refresh and clears on logout/expiry.
- [ ] Teacher can list all StudentRecords with pagination/search.
- [ ] Teacher can list eligible Student accounts with no record.
- [ ] Teacher can create, read, update and delete StudentRecords.
- [ ] Student can read only own linked record.
- [ ] Student sees a clear no-record state when unassigned.
- [ ] Student cannot list all records or call Teacher CRUD APIs.
- [ ] Teacher delete removes StudentRecord only, not AppUser.
- [ ] Duplicate email, enrollment and StudentRecord links are rejected.
- [ ] Stale rowversion update returns 409 and is handled in UI.
- [ ] Client and server validation are consistent; server remains authoritative.
- [ ] Loading, empty, success, validation, error, 401, 403 and 409 states work.
- [ ] Stable test IDs exist for important interactive controls.
- [ ] Light Japanese editorial design is consistent, responsive and accessible.

## Repository and build verification
- [ ] Solution contains API, Application, Infrastructure, tools and test projects with correct dependency direction.
- [ ] No ORM or micro-ORM has replaced ADO.NET.
- [ ] SqlConnection, SqlCommand, SqlDataReader and SqlDataAdapter are demonstrably used appropriately.
- [ ] SQL uses typed parameters; dynamic identifiers are allowlisted.
- [ ] Database scripts create all tables, keys, indexes and constraints.
- [ ] ERD and data dictionary match actual schema.
- [ ] TeacherInviteTool creates one-time hashed invitations without logging raw codes.
- [ ] appsettings.example.json contains placeholders only.
- [ ] Real connection strings, JWT signing keys, invitations and publish profiles are absent from Git.
- [ ] xUnit/Moq minimum five backend unit tests pass.
- [ ] Jasmine/Karma minimum two AngularJS controllers/services are tested and pass.
- [ ] Integration tests use a dedicated test database.
- [ ] GitHub Actions restores, builds and runs backend/frontend tests.
- [ ] Clean clone can restore/build/test using documented steps.
- [ ] IIS Express local run is verified.
- [ ] MonsterASP free-tier publish is verified without payment or paid activation.
- [ ] README and supporting docs explain setup, tests, API, database, security and deployment.

## Devil's-advocate security and edge cases
- [ ] Can anyone register as Teacher without an invitation?
- [ ] Can a Student change Designation in a request, JWT or profile payload?
- [ ] Can invitation codes leak through logs, browser history, telemetry or source control?
- [ ] Can an inactive account still log in or use a previously issued JWT?
- [ ] Can an expired, unsigned, wrong-algorithm, wrong-issuer or wrong-audience JWT be accepted?
- [ ] Can a Student change a record ID or user ID to read another Student's data?
- [ ] Can a Student call Teacher endpoints directly with a forged role claim?
- [ ] Can a client mass-assign UserId, Designation, PasswordHash or internal fields?
- [ ] Can SQL injection be attempted through search or any field?
- [ ] Can duplicate email/enrollment or duplicate record race past validation?
- [ ] Can a StudentRecord reference a Teacher or nonexistent AppUser?
- [ ] Can deleting a StudentRecord accidentally delete the Student account?
- [ ] Can two Teachers overwrite each other's changes without a 409?
- [ ] Can a database exception expose SQL, server, stack trace or credentials?
- [ ] Can passwords, JWTs, invitation codes or connection strings appear in logs?
- [ ] Can XSS execute through any rendered user-controlled field?
- [ ] Does CSP allow unsafe script execution unnecessarily?
- [ ] Can rate limiting be bypassed trivially or block normal shared-IP users?
- [ ] Does 401 clear the session once without redirect loops?
- [ ] Does 403 preserve the session and show forbidden state?
- [ ] Does logout clear all user state while documenting that a copied JWT remains valid until expiry?
- [ ] Does sessionStorage behave correctly on refresh, tab close and new tab?
- [ ] Can frontend API configuration accidentally retain localhost in production?
- [ ] Can deployment publish secrets or .publishSettings?
- [ ] Does the free plan exceed RAM, database, storage or traffic limits?
- [ ] Is any paid feature, custom domain, email account or backup service accidentally required?
- [ ] Can the database schema and synthetic baseline be recreated from Git?
- [ ] Is the accepted live-data-loss risk clearly disclosed?
- [ ] Does the public app work outside the developer's machine?

## Local IIS Express gate
- [ ] Solution restores/builds in compatible Visual Studio Community.
- [ ] SQL schema and synthetic data apply cleanly to a fresh local database.
- [ ] IIS Express starts the application with HTTPS.
- [ ] AngularJS index loads from ASP.NET Core.
- [ ] API calls use same-origin `/api`.
- [ ] Student registration/login and Teacher invitation registration/login work.
- [ ] Teacher CRUD and Student own-record view work.
- [ ] Direct Student API write attempts are denied.
- [ ] No browser console errors, unhandled promise rejections or broken routes.

## MonsterASP.NET deployment gate
- [ ] Free account/site/database created without payment details or paid activation.
- [ ] Published app runs on free subdomain over HTTPS.
- [ ] Hosted .NET runtime matches target.
- [ ] Hosted SQL Server connection works from application.
- [ ] Host configuration contains secrets; published files do not.
- [ ] Frontend uses hosted same-origin `/api`, never localhost.
- [ ] Teacher invitation, Student registration and login work.
- [ ] Teacher CRUD and Student ownership restrictions work externally.
- [ ] Free-tier limitations and no-backup risk are documented.
- [ ] Public URL recorded only after external verification.

## Test evidence record template
Record test name, category, environment, command, date/time, pass/fail, log/artifact reference, requirement IDs and defect reference. A source file existing is not evidence that a test passed.
