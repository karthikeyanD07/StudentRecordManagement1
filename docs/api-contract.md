# API contract

Base path `/api`; JSON uses camelCase; timestamps are UTC ISO 8601. Protected requests use `Authorization: Bearer <access-token>`. Responses never include password hashes, invitation hashes, signing keys or internal exception details.

| Method | Route | Access | Behaviour |
|---|---|---|---|
| POST | `/api/auth/register` | Anonymous | Student registration; Teacher requires one-time `invitationCode`; returns 201; no auto-login |
| POST | `/api/auth/login` | Anonymous | Generic invalid credential response; returns 20-minute JWT |
| GET | `/api/auth/me` | Authenticated | Current identity from validated `sub` claim |
| GET | `/api/students?page=1&pageSize=20&search=` | Teacher | Paginated StudentRecord list |
| GET | `/api/students/eligible-accounts?page=1&pageSize=20&search=` | Teacher | Active Student accounts without records |
| GET | `/api/students/me` | Student | Own record or `{ "hasRecord": false, "record": null }` |
| GET | `/api/students/{studentRecordId}` | Teacher | Read one record |
| POST | `/api/students` | Teacher | Create record for eligible Student |
| PUT | `/api/students/{studentRecordId}` | Teacher | Update academic fields; requires Base64 `rowVersion` |
| DELETE | `/api/students/{studentRecordId}` | Teacher | Hard-delete StudentRecord only; returns 204 |

Pagination defaults to page 1 / pageSize 20; maximum pageSize 50. Search max length 100 and searches Student name, email and enrollment number. Stable order is normalized name then record ID. Response envelope: `items`, `page`, `pageSize`, `totalCount`, `totalPages`.

## Success statuses
- Registration: 201 Created.
- Login and current account: 200 OK.
- Teacher list/detail/eligible lookup: 200 OK.
- Student own-record lookup: 200 OK whether a record exists or not.
- StudentRecord create: 201 Created.
- StudentRecord update: 200 OK.
- StudentRecord delete: 204 No Content.

## Error shape
ProblemDetails-compatible JSON includes `type`, `title`, `status`, safe `detail`, `traceId`, and optional `errors`. Statuses: 400 validation/invitation, 401 missing/invalid/expired token or login, 403 wrong role, 404 missing record, 409 duplicate/stale rowversion, 429 rate limit, 500 generic server error (503 when SQL is unavailable).

## Registration
Student payload: `name`, `dateOfBirth`, `designation:"Student"`, `email`, `password`. Teacher payload additionally includes `invitationCode`. Student requests containing an invitation code are rejected. Teacher invitation failures use a generic message and do not disclose token existence.

## StudentRecord write bodies
Create: `studentUserId`, `enrollmentNumber`, `department`, `yearOfStudy`.
Update: `enrollmentNumber`, `department`, `yearOfStudy`, `rowVersion`. `studentUserId` cannot be changed during update.
