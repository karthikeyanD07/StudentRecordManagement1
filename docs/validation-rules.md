# Validation and query rules

All validation is repeated on the server; database constraints enforce uniqueness and referential integrity.

| Field | Rule |
|---|---|
| Name | Required, trim, 1–100 chars, reject control characters |
| DateOfBirth | Required valid date; not future; SQL `date` |
| Designation | Exact `Student` or `Teacher`; never arbitrary roles |
| Email | Required, trim, valid format, max 254, normalized consistently, unique |
| Password | Required, 12–128 chars, allow spaces, never trim, adaptive hash |
| InvitationCode | Teacher only; high-entropy, single-use, unexpired, unrevoked; never logged |
| EnrollmentNumber | Required, trim, 1–30, normalized unique, reject control chars |
| Department | Required, trim, 1–100, reject control chars |
| YearOfStudy | Positive whole number representable by `smallint`; no degree maximum assumption |
| Page | Integer >= 1; default 1 |
| PageSize | 1–50; default 20 |
| Search | Optional, trim, max 100, parameterized |
| RowVersion | Required on update; Base64 for exactly 8 bytes |

## Required relational query patterns

### JOIN for Teacher record listing/detail
```sql
SELECT sr.StudentRecordId, u.UserId, u.Name, u.Email,
       sr.EnrollmentNumber, sr.Department, sr.YearOfStudy,
       sr.UpdatedAtUtc, sr.RowVersion
FROM dbo.StudentRecords AS sr
INNER JOIN dbo.AppUsers AS u ON u.UserId = sr.UserId
WHERE u.Designation = @StudentRole
ORDER BY u.Name, sr.StudentRecordId;
```

### NOT EXISTS for eligible Student accounts
```sql
SELECT u.UserId, u.Name, u.Email
FROM dbo.AppUsers AS u
WHERE u.Designation = @StudentRole
  AND u.IsActive = 1
  AND NOT EXISTS (
    SELECT 1 FROM dbo.StudentRecords AS sr WHERE sr.UserId = u.UserId
  )
ORDER BY u.Name;
```
