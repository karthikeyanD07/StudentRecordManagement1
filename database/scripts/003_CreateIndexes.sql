-- Idempotent index creation is included with the table script. This file is reserved for future versioned indexes.
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_AppUsers_Designation_Active' AND object_id=OBJECT_ID('dbo.AppUsers'))
 CREATE INDEX IX_AppUsers_Designation_Active ON dbo.AppUsers(Designation,IsActive,Name);
GO
