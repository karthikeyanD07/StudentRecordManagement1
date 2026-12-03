using Microsoft.Data.SqlClient;
using Xunit;
public sealed class SqlSchemaIntegrationTests {
 static string Connection => Environment.GetEnvironmentVariable("SRMS_TEST_CONNECTION")
  ?? throw new InvalidOperationException("SRMS_TEST_CONNECTION is required. Configure a dedicated SQL Server test database; integration tests must not silently pass or skip.");
 [Fact] public async Task RequiredTablesIndexesAndRowVersionExist() {
  await using var c=new SqlConnection(Connection);await c.OpenAsync();
  await using var cmd=new SqlCommand(@"SELECT COUNT(*) FROM sys.tables WHERE name IN ('AppUsers','StudentRecords','TeacherInvitations')",c);
  Assert.Equal(3,Convert.ToInt32(await cmd.ExecuteScalarAsync()));
  await using var indexes=new SqlCommand(@"SELECT COUNT(*) FROM sys.indexes WHERE is_unique=1 AND ((object_id=OBJECT_ID('dbo.AppUsers') AND name='UX_AppUsers_NormalizedEmail') OR (object_id=OBJECT_ID('dbo.StudentRecords') AND name IN ('UX_StudentRecords_UserId','UX_StudentRecords_NormalizedEnrollmentNumber')) OR (object_id=OBJECT_ID('dbo.TeacherInvitations') AND name='UQ_TeacherInvitations_TokenHash'))",c);
  Assert.Equal(4,Convert.ToInt32(await indexes.ExecuteScalarAsync()));
  await using var rowversion=new SqlCommand(@"SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('dbo.StudentRecords') AND name='RowVersion' AND system_type_id=189",c);
  Assert.Equal(1,Convert.ToInt32(await rowversion.ExecuteScalarAsync()));
 }
 [Fact] public async Task NormalizedEmailAndStudentRecordUserConstraintsRejectDuplicates() {
  await using var c=new SqlConnection(Connection);await c.OpenAsync();await using var tx=await c.BeginTransactionAsync();
  var email="integration."+Guid.NewGuid().ToString("N")+"@example.test";long userId;
  await using(var insert=new SqlCommand(@"INSERT dbo.AppUsers(Name,DateOfBirth,Designation,Email,NormalizedEmail,PasswordHash,CreatedAtUtc,UpdatedAtUtc,IsActive)
   OUTPUT INSERTED.UserId VALUES(N'Integration Student','2002-01-01','Student',@e,@ne,N'test-hash',SYSUTCDATETIME(),SYSUTCDATETIME(),1)",c,(SqlTransaction)tx)){
   insert.Parameters.Add("@e",System.Data.SqlDbType.NVarChar,254).Value=email;insert.Parameters.Add("@ne",System.Data.SqlDbType.NVarChar,254).Value=email.ToLowerInvariant();userId=Convert.ToInt64(await insert.ExecuteScalarAsync());
  }
  await using(var duplicate=new SqlCommand(@"INSERT dbo.AppUsers(Name,DateOfBirth,Designation,Email,NormalizedEmail,PasswordHash,CreatedAtUtc,UpdatedAtUtc,IsActive)
   VALUES(N'Duplicate','2002-01-01','Student',@e,@ne,N'test-hash',SYSUTCDATETIME(),SYSUTCDATETIME(),1)",c,(SqlTransaction)tx)){
   duplicate.Parameters.Add("@e",System.Data.SqlDbType.NVarChar,254).Value=email.ToUpperInvariant();duplicate.Parameters.Add("@ne",System.Data.SqlDbType.NVarChar,254).Value=email.ToLowerInvariant();
   await Assert.ThrowsAsync<SqlException>(()=>duplicate.ExecuteNonQueryAsync());
  }
  var enrollment="IT"+Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
  await using(var record=new SqlCommand(@"INSERT dbo.StudentRecords(UserId,EnrollmentNumber,NormalizedEnrollmentNumber,Department,YearOfStudy,CreatedAtUtc,UpdatedAtUtc)
   VALUES(@u,@e,@ne,N'Integration',1,SYSUTCDATETIME(),SYSUTCDATETIME())",c,(SqlTransaction)tx)){
   record.Parameters.Add("@u",System.Data.SqlDbType.BigInt).Value=userId;record.Parameters.Add("@e",System.Data.SqlDbType.NVarChar,30).Value=enrollment;record.Parameters.Add("@ne",System.Data.SqlDbType.NVarChar,30).Value=enrollment;await record.ExecuteNonQueryAsync();
  }
  await using(var duplicateRecord=new SqlCommand(@"INSERT dbo.StudentRecords(UserId,EnrollmentNumber,NormalizedEnrollmentNumber,Department,YearOfStudy,CreatedAtUtc,UpdatedAtUtc)
   VALUES(@u,@e,@ne,N'Integration',1,SYSUTCDATETIME(),SYSUTCDATETIME())",c,(SqlTransaction)tx)){
   duplicateRecord.Parameters.Add("@u",System.Data.SqlDbType.BigInt).Value=userId;duplicateRecord.Parameters.Add("@e",System.Data.SqlDbType.NVarChar,30).Value=enrollment+"X";duplicateRecord.Parameters.Add("@ne",System.Data.SqlDbType.NVarChar,30).Value=enrollment+"X";
   await Assert.ThrowsAsync<SqlException>(()=>duplicateRecord.ExecuteNonQueryAsync());
  }
  await tx.RollbackAsync();
 }
}
