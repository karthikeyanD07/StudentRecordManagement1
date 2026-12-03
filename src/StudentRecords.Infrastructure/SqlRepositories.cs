using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using StudentRecords.Application;

namespace StudentRecords.Infrastructure;
public sealed class SqlConnectionFactory(IConfiguration config) {
 public SqlConnection Create() => new(config.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required."));
}
public sealed class SqlUserRepository(SqlConnectionFactory factory) : IUserRepository {
 public async Task<UserAccount?> FindByEmail(string email,CancellationToken ct) {
  await using var c=factory.Create(); await c.OpenAsync(ct);
  await using var cmd=SqlCommands.Create("SELECT UserId,Name,DateOfBirth,Designation,Email,PasswordHash,IsActive FROM dbo.AppUsers WHERE NormalizedEmail=@email",c);
  cmd.Parameters.Add("@email",SqlDbType.NVarChar,254).Value=email;
  await using var r=await cmd.ExecuteReaderAsync(ct);
  return await r.ReadAsync(ct)? Map(r):null;
 }
 public async Task<UserAccount?> FindById(long id,CancellationToken ct) {
  await using var c=factory.Create(); await c.OpenAsync(ct);
  await using var cmd=SqlCommands.Create("SELECT UserId,Name,DateOfBirth,Designation,Email,PasswordHash,IsActive FROM dbo.AppUsers WHERE UserId=@id",c);
  cmd.Parameters.Add("@id",SqlDbType.BigInt).Value=id;
  await using var r=await cmd.ExecuteReaderAsync(ct);
  return await r.ReadAsync(ct)?Map(r):null;
 }
 static UserAccount Map(SqlDataReader r)=>new(r.GetInt64(0),r.GetString(1),DateOnly.FromDateTime(r.GetDateTime(2)),r.GetString(3),r.GetString(4),r.GetString(5),r.GetBoolean(6));
 public async Task UpdatePasswordHash(long id,string hash,CancellationToken ct) {
  await using var c=factory.Create();await c.OpenAsync(ct);
  await using var cmd=SqlCommands.Create("UPDATE dbo.AppUsers SET PasswordHash=@p,UpdatedAtUtc=SYSUTCDATETIME() WHERE UserId=@id",c);
  cmd.Parameters.Add("@p",SqlDbType.NVarChar,512).Value=hash;cmd.Parameters.Add("@id",SqlDbType.BigInt).Value=id;await cmd.ExecuteNonQueryAsync(ct);
 }
 public async Task<long> RegisterStudent(UserAccount u,CancellationToken ct) {
  try {
   await using var c=factory.Create(); await c.OpenAsync(ct);
   await using var cmd=SqlCommands.Create(@"INSERT dbo.AppUsers(Name,DateOfBirth,Designation,Email,NormalizedEmail,PasswordHash,CreatedAtUtc,UpdatedAtUtc,IsActive)
   OUTPUT INSERTED.UserId VALUES(@n,@dob,'Student',@e,@ne,@p,SYSUTCDATETIME(),SYSUTCDATETIME(),1)",c);
   AddUser(cmd,u); return Convert.ToInt64(await cmd.ExecuteScalarAsync(ct));
  } catch(SqlException ex) when(ex.Number is 2601 or 2627) { throw new DomainException("An account with this email already exists.",409); }
 }
 public async Task<long> RegisterTeacherWithInvitation(UserAccount u,byte[] hash,CancellationToken ct) {
  try {
   await using var c=factory.Create(); await c.OpenAsync(ct); await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,ct);
   await using var consume=SqlCommands.Create(@"UPDATE dbo.TeacherInvitations WITH (UPDLOCK, ROWLOCK) SET ConsumedAtUtc=SYSUTCDATETIME()
    WHERE TokenHash=@h AND ConsumedAtUtc IS NULL AND RevokedAtUtc IS NULL AND ExpiresAtUtc>SYSUTCDATETIME()",c,tx);
   consume.Parameters.Add("@h",SqlDbType.Binary,32).Value=hash;
   if(await consume.ExecuteNonQueryAsync(ct)!=1) throw new DomainException("A valid invitation code is required.");
   await using var insert=SqlCommands.Create(@"INSERT dbo.AppUsers(Name,DateOfBirth,Designation,Email,NormalizedEmail,PasswordHash,CreatedAtUtc,UpdatedAtUtc,IsActive)
    OUTPUT INSERTED.UserId VALUES(@n,@dob,'Teacher',@e,@ne,@p,SYSUTCDATETIME(),SYSUTCDATETIME(),1)",c,tx);
   AddUser(insert,u); var id=Convert.ToInt64(await insert.ExecuteScalarAsync(ct)); await tx.CommitAsync(ct); return id;
  } catch(SqlException ex) when(ex.Number is 2601 or 2627) { throw new DomainException("An account with this email already exists.",409); }
 }
 static void AddUser(SqlCommand cmd,UserAccount u) {
  cmd.Parameters.Add("@n",SqlDbType.NVarChar,100).Value=u.Name;
  cmd.Parameters.Add("@dob",SqlDbType.Date).Value=u.DateOfBirth.ToDateTime(TimeOnly.MinValue);
  cmd.Parameters.Add("@e",SqlDbType.NVarChar,254).Value=u.Email;
  cmd.Parameters.Add("@ne",SqlDbType.NVarChar,254).Value=u.Email.ToLowerInvariant();
  cmd.Parameters.Add("@p",SqlDbType.NVarChar,512).Value=u.PasswordHash;
 }
}
public sealed class SqlStudentRepository(SqlConnectionFactory factory) : IStudentRepository {
 static StudentRecord Map(SqlDataReader r)=>new(r.GetInt64(0),r.GetInt64(1),r.GetString(2),r.GetString(3),r.GetString(4),r.GetString(5),r.GetInt16(6),DateTime.SpecifyKind(r.GetDateTime(7),DateTimeKind.Utc),DateTime.SpecifyKind(r.GetDateTime(8),DateTimeKind.Utc),(byte[])r[9]);
 const string Columns="sr.StudentRecordId,u.UserId,u.Name,u.Email,sr.EnrollmentNumber,sr.Department,sr.YearOfStudy,sr.CreatedAtUtc,sr.UpdatedAtUtc,sr.RowVersion";
 public async Task<PageResult<StudentRecord>> List(int page,int size,string search,CancellationToken ct) {
  page=Math.Max(1,page); size=Math.Clamp(size,1,50);
  await using var c=factory.Create(); await c.OpenAsync(ct);
  var pattern="%"+search.Replace("[","[[]").Replace("%","[%]").Replace("_","[_]")+"%";
  await using var count=SqlCommands.Create(@"SELECT COUNT(*) FROM dbo.StudentRecords sr JOIN dbo.AppUsers u ON u.UserId=sr.UserId WHERE u.Designation='Student' AND (@q='' OR u.Name LIKE @p OR u.Email LIKE @p OR sr.EnrollmentNumber LIKE @p)",c);
  count.Parameters.Add("@q",SqlDbType.NVarChar,100).Value=search; count.Parameters.Add("@p",SqlDbType.NVarChar,302).Value=pattern;
  var total=Convert.ToInt32(await count.ExecuteScalarAsync(ct));
  // Required bounded disconnected DataAdapter demonstration.
  await using var cmd=SqlCommands.Create($@"SELECT {Columns} FROM dbo.StudentRecords sr JOIN dbo.AppUsers u ON u.UserId=sr.UserId
   WHERE u.Designation='Student' AND (@q='' OR u.Name LIKE @p OR u.Email LIKE @p OR sr.EnrollmentNumber LIKE @p)
   ORDER BY u.Name,sr.StudentRecordId OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY",c);
  cmd.Parameters.Add("@q",SqlDbType.NVarChar,100).Value=search; cmd.Parameters.Add("@p",SqlDbType.NVarChar,302).Value=pattern;
  cmd.Parameters.Add("@skip",SqlDbType.Int).Value=(page-1)*size; cmd.Parameters.Add("@take",SqlDbType.Int).Value=size;
  using var adapter=new SqlDataAdapter(cmd); var table=new DataTable(); adapter.Fill(table);
  var items=table.Rows.Cast<DataRow>().Select(x=>new StudentRecord(Convert.ToInt64(x[0]),Convert.ToInt64(x[1]),Convert.ToString(x[2])!,Convert.ToString(x[3])!,Convert.ToString(x[4])!,Convert.ToString(x[5])!,Convert.ToInt16(x[6]),DateTime.SpecifyKind(Convert.ToDateTime(x[7]),DateTimeKind.Utc),DateTime.SpecifyKind(Convert.ToDateTime(x[8]),DateTimeKind.Utc),(byte[])x[9])).ToList();
  return new(items,page,size,total,(int)Math.Ceiling(total/(double)size));
 }
 public async Task<PageResult<EligibleStudent>> Eligible(int page,int size,string search,CancellationToken ct) {
  page=Math.Max(1,page);size=Math.Clamp(size,1,50);
  await using var c=factory.Create();await c.OpenAsync(ct);
  const string where="u.Designation='Student' AND u.IsActive=1 AND NOT EXISTS(SELECT 1 FROM dbo.StudentRecords sr WHERE sr.UserId=u.UserId) AND (@q='' OR u.Name LIKE @p OR u.Email LIKE @p)";
  var pat="%"+search.Replace("[","[[]").Replace("%","[%]").Replace("_","[_]")+"%";
  await using var count=SqlCommands.Create("SELECT COUNT(*) FROM dbo.AppUsers u WHERE "+where,c);
  count.Parameters.Add("@q",SqlDbType.NVarChar,100).Value=search;count.Parameters.Add("@p",SqlDbType.NVarChar,302).Value=pat;
  var total=Convert.ToInt32(await count.ExecuteScalarAsync(ct));
  await using var cmd=SqlCommands.Create("SELECT u.UserId,u.Name,u.Email FROM dbo.AppUsers u WHERE "+where+" ORDER BY u.Name,u.UserId OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY",c);
  cmd.Parameters.Add("@q",SqlDbType.NVarChar,100).Value=search;cmd.Parameters.Add("@p",SqlDbType.NVarChar,302).Value=pat;cmd.Parameters.Add("@skip",SqlDbType.Int).Value=(page-1)*size;cmd.Parameters.Add("@take",SqlDbType.Int).Value=size;
  var items=new List<EligibleStudent>();await using var r=await cmd.ExecuteReaderAsync(ct);while(await r.ReadAsync(ct))items.Add(new(r.GetInt64(0),r.GetString(1),r.GetString(2)));
  return new(items,page,size,total,(int)Math.Ceiling(total/(double)size));
 }
 public async Task<StudentRecord?> Get(long id,CancellationToken ct) {
  await using var c=factory.Create();await c.OpenAsync(ct);await using var cmd=SqlCommands.Create($"SELECT {Columns} FROM dbo.StudentRecords sr JOIN dbo.AppUsers u ON u.UserId=sr.UserId WHERE sr.StudentRecordId=@id AND u.Designation='Student'",c);
  cmd.Parameters.Add("@id",SqlDbType.BigInt).Value=id;await using var r=await cmd.ExecuteReaderAsync(ct);return await r.ReadAsync(ct)?Map(r):null;
 }
 public async Task<StudentRecord?> GetForUser(long id,CancellationToken ct) {
  await using var c=factory.Create();await c.OpenAsync(ct);await using var cmd=SqlCommands.Create($"SELECT {Columns} FROM dbo.StudentRecords sr JOIN dbo.AppUsers u ON u.UserId=sr.UserId WHERE u.UserId=@id AND u.Designation='Student'",c);
  cmd.Parameters.Add("@id",SqlDbType.BigInt).Value=id;await using var r=await cmd.ExecuteReaderAsync(ct);return await r.ReadAsync(ct)?Map(r):null;
 }
 public async Task<StudentRecord> Create(long userId,string enrollment,string dept,short year,CancellationToken ct) {
  try {
   await using var c=factory.Create();await c.OpenAsync(ct);await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,ct);
   await using var check=SqlCommands.Create("SELECT Designation,IsActive FROM dbo.AppUsers WITH (UPDLOCK,HOLDLOCK) WHERE UserId=@id",c,tx);check.Parameters.Add("@id",SqlDbType.BigInt).Value=userId;
   await using var r=await check.ExecuteReaderAsync(ct);if(!await r.ReadAsync(ct))throw new DomainException("Student account not found.",404);
   var role=r.GetString(0);var active=r.GetBoolean(1);await r.CloseAsync();
   if(role!="Student"||!active)throw new DomainException("Only an active Student account can receive a record.");
   await using var cmd=SqlCommands.Create(@"INSERT dbo.StudentRecords(UserId,EnrollmentNumber,NormalizedEnrollmentNumber,Department,YearOfStudy,CreatedAtUtc,UpdatedAtUtc)
    VALUES(@u,@e,@ne,@d,@y,SYSUTCDATETIME(),SYSUTCDATETIME()); SELECT CAST(SCOPE_IDENTITY() AS bigint)",c,tx);
   cmd.Parameters.Add("@u",SqlDbType.BigInt).Value=userId;cmd.Parameters.Add("@e",SqlDbType.NVarChar,30).Value=enrollment;cmd.Parameters.Add("@ne",SqlDbType.NVarChar,30).Value=enrollment.ToUpperInvariant();cmd.Parameters.Add("@d",SqlDbType.NVarChar,100).Value=dept;cmd.Parameters.Add("@y",SqlDbType.SmallInt).Value=year;
   var id=Convert.ToInt64(await cmd.ExecuteScalarAsync(ct));await tx.CommitAsync(ct);return await Get(id,ct)??throw new InvalidOperationException("Created record could not be read.");
  } catch(SqlException ex) when(ex.Number is 2601 or 2627) { throw new DomainException("The Student already has a record or the enrollment number is already used.",409); }
 }
 public async Task<StudentRecord> Update(long id,string enrollment,string dept,short year,byte[] rv,CancellationToken ct) {
  try {
   await using var c=factory.Create();await c.OpenAsync(ct);await using var cmd=SqlCommands.Create(@"UPDATE dbo.StudentRecords SET EnrollmentNumber=@e,NormalizedEnrollmentNumber=@ne,Department=@d,YearOfStudy=@y,UpdatedAtUtc=SYSUTCDATETIME()
    WHERE StudentRecordId=@id AND RowVersion=@rv",c);
   cmd.Parameters.Add("@e",SqlDbType.NVarChar,30).Value=enrollment;cmd.Parameters.Add("@ne",SqlDbType.NVarChar,30).Value=enrollment.ToUpperInvariant();cmd.Parameters.Add("@d",SqlDbType.NVarChar,100).Value=dept;cmd.Parameters.Add("@y",SqlDbType.SmallInt).Value=year;cmd.Parameters.Add("@id",SqlDbType.BigInt).Value=id;cmd.Parameters.Add("@rv",SqlDbType.Timestamp,8).Value=rv;
   if(await cmd.ExecuteNonQueryAsync(ct)==0) { if(await Get(id,ct) is null)throw new DomainException("Student record not found.",404);throw new DomainException("This record changed elsewhere. Reload the latest version.",409); }
   return await Get(id,ct)??throw new DomainException("Student record not found.",404);
  } catch(SqlException ex) when(ex.Number is 2601 or 2627) { throw new DomainException("Enrollment number is already used.",409); }
 }
 public async Task Delete(long id,CancellationToken ct) {
  await using var c=factory.Create();await c.OpenAsync(ct);await using var cmd=SqlCommands.Create("DELETE dbo.StudentRecords WHERE StudentRecordId=@id",c);cmd.Parameters.Add("@id",SqlDbType.BigInt).Value=id;
  if(await cmd.ExecuteNonQueryAsync(ct)==0)throw new DomainException("Student record not found.",404);
 }
}

public static class SqlCommands {
 public static SqlCommand Create(string text,SqlConnection connection,SqlTransaction? transaction=null)
  => new(text,connection,transaction){CommandTimeout=30};
}
