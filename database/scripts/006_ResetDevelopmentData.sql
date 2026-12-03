-- DESTRUCTIVE: LOCAL/TEST ONLY. Requires a clearly named disposable database.
IF DB_NAME() NOT LIKE '%Dev%' AND DB_NAME() NOT LIKE '%Test%' AND DB_NAME() NOT LIKE '%Local%'
 THROW 51000,'Refusing reset: database name must include Dev, Test or Local.',1;
DELETE FROM dbo.StudentRecords;
DELETE FROM dbo.TeacherInvitations;
DELETE FROM dbo.AppUsers;
