# Data dictionary

## AppUsers
| Column | Type | Rule |
|---|---|---|
| UserId | bigint identity PK | JWT `sub` is invariant string |
| Name | nvarchar(100) | Required, trimmed, reject control characters |
| DateOfBirth | date | Valid and not future |
| Designation | varchar(10) | CHECK Student or Teacher |
| Email | nvarchar(254) | Display/canonical email |
| NormalizedEmail | nvarchar(254) UNIQUE | Trimmed lowercase invariant |
| PasswordHash | nvarchar(512) | ASP.NET Core PasswordHasher output; never returned |
| CreatedAtUtc / UpdatedAtUtc | datetime2(0) | UTC |
| IsActive | bit | Default 1; inactive accounts cannot log in |

## StudentRecords
| Column | Type | Rule |
|---|---|---|
| StudentRecordId | bigint identity PK | Teacher route identifier |
| UserId | bigint FK UNIQUE | One record maximum per AppUser; service verifies active Student role |
| EnrollmentNumber | nvarchar(30) | Required trimmed display value |
| NormalizedEnrollmentNumber | nvarchar(30) UNIQUE | Uppercase invariant |
| Department | nvarchar(100) | Required trimmed value |
| YearOfStudy | smallint | CHECK > 0; no assumed degree maximum |
| CreatedAtUtc / UpdatedAtUtc | datetime2(0) | UTC |
| RowVersion | rowversion | Base64 API value; optimistic concurrency |

## TeacherInvitations
| Column | Type | Rule |
|---|---|---|
| InvitationId | bigint identity PK | Internal |
| TokenHash | binary(32) UNIQUE | SHA-256 of 256-bit random token |
| CreatedAtUtc / ExpiresAtUtc | datetime2(0) | UTC; default 72-hour lifetime |
| ConsumedAtUtc / RevokedAtUtc | datetime2(0) NULL | Atomic single-use consumption / controlled revocation |

Name, DOB and email are stored only in AppUsers and joined for display. No phone, address, marks, grades, attendance, courses or unrelated fields are part of StudentRecord.
