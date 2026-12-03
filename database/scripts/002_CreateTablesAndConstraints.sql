SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.AppUsers',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.AppUsers(
  UserId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppUsers PRIMARY KEY,
  Name nvarchar(100) NOT NULL,
  DateOfBirth date NOT NULL,
  Designation varchar(10) NOT NULL CONSTRAINT CK_AppUsers_Designation CHECK(Designation IN ('Student','Teacher')),
  Email nvarchar(254) NOT NULL,
  NormalizedEmail nvarchar(254) NOT NULL,
  PasswordHash nvarchar(512) NOT NULL,
  CreatedAtUtc datetime2(0) NOT NULL,
  UpdatedAtUtc datetime2(0) NOT NULL,
  IsActive bit NOT NULL CONSTRAINT DF_AppUsers_IsActive DEFAULT(1)
 );
 CREATE UNIQUE INDEX UX_AppUsers_NormalizedEmail ON dbo.AppUsers(NormalizedEmail);
END;
IF OBJECT_ID(N'dbo.StudentRecords',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.StudentRecords(
  StudentRecordId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudentRecords PRIMARY KEY,
  UserId bigint NOT NULL,
  EnrollmentNumber nvarchar(30) NOT NULL,
  NormalizedEnrollmentNumber nvarchar(30) NOT NULL,
  Department nvarchar(100) NOT NULL,
  YearOfStudy smallint NOT NULL CONSTRAINT CK_StudentRecords_Year CHECK(YearOfStudy>0),
  CreatedAtUtc datetime2(0) NOT NULL,
  UpdatedAtUtc datetime2(0) NOT NULL,
  RowVersion rowversion NOT NULL,
  CONSTRAINT FK_StudentRecords_AppUsers FOREIGN KEY(UserId) REFERENCES dbo.AppUsers(UserId)
 );
 CREATE UNIQUE INDEX UX_StudentRecords_UserId ON dbo.StudentRecords(UserId);
 CREATE UNIQUE INDEX UX_StudentRecords_NormalizedEnrollmentNumber ON dbo.StudentRecords(NormalizedEnrollmentNumber);
 CREATE INDEX IX_StudentRecords_UpdatedAt ON dbo.StudentRecords(UpdatedAtUtc,StudentRecordId);
END;
IF OBJECT_ID(N'dbo.TeacherInvitations',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.TeacherInvitations(
  InvitationId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_TeacherInvitations PRIMARY KEY,
  TokenHash binary(32) NOT NULL,
  CreatedAtUtc datetime2(0) NOT NULL,
  ExpiresAtUtc datetime2(0) NOT NULL,
  ConsumedAtUtc datetime2(0) NULL,
  RevokedAtUtc datetime2(0) NULL,
  CONSTRAINT UQ_TeacherInvitations_TokenHash UNIQUE(TokenHash)
 );
END;
COMMIT;
GO
