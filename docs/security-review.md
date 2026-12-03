# Security review and accepted risks

## Controls implemented in source
- Teacher registration requires a high-entropy one-time invitation; raw code is shown once by the maintenance CLI; SHA-256 hash only is stored; conditional consume and account insert share a SQL transaction.
- Passwords use ASP.NET Core PasswordHasher; 12–128 characters; no trim or arbitrary composition requirements; generic invalid login response.
- JWT: HS256, 256-bit minimum server-side key, issuer/audience/signature/lifetime/algorithm validation, 20-minute lifetime, `sub`, email, role, `iat`, `exp`, `jti`.
- `sessionStorage` only; no localStorage, cookie, refresh token or logout API. 401 clears session; 403 preserves it.
- Each authenticated request rechecks the account's active status and current designation against SQL; inactive accounts or stale role claims are rejected. Teacher-only APIs have role authorization. Student `/me` derives account ID from validated `sub`, not request data.
- SQL uses typed parameters; static query fields and ordering; unique constraints and foreign keys; RowVersion optimistic concurrency.
- Security headers: CSP, nosniff, Referrer-Policy, frame denial. Same-origin design; no wildcard CORS.
- Login rate limit target 5/IP/minute; registration 10/IP/minute.
- Generic server errors, correlation trace IDs, no request-body logging.
- Synthetic data only.

## Accepted limitations (not defects)
- AngularJS 1.8.x is end-of-life because the assignment explicitly requires it. Runtime assets are pinned and served locally.
- sessionStorage is readable by JavaScript; XSS could steal a token. Safe AngularJS text binding, no `ng-bind-html`, CSP and short expiry reduce but do not eliminate risk.
- Client logout clears browser state only. A copied token remains valid until its 20-minute expiry; no revocation/refresh mechanism is in scope.
- No email verification, password reset, email notifications, account editing or account deletion.
- Teacher invitation is delivered manually out-of-band.
- MonsterASP free tier may change limits/suspend inactive sites. Re-check actual control panel before deployment.
- No provider-managed backup is relied upon. Schema/seed scripts cannot restore later live changes; live data loss is explicitly accepted.
- Public hosting must contain synthetic evaluator data only.

## Deployment stop conditions
Stop if host cannot run the chosen .NET target, host SQL connection cannot be secured, secure host configuration for connection string/JWT key is unavailable, or a requirement needs paid activation. Do not switch providers or enable billing.
