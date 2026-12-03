using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
var cs=Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
if(string.IsNullOrWhiteSpace(cs)){Console.Error.WriteLine("Set ConnectionStrings__DefaultConnection in a local secret environment.");return 2;}
var password=Convert.ToBase64String(RandomNumberGenerator.GetBytes(18)).Replace("=","");
var email="demo.student."+Guid.NewGuid().ToString("N")[..8]+"@example.test";
var hasher=new PasswordHasher<object>();var hash=hasher.HashPassword(new object(),password);
await using var c=new SqlConnection(cs);await c.OpenAsync();
var database=c.Database;
if(!database.Contains("Dev",StringComparison.OrdinalIgnoreCase)&&!database.Contains("Test",StringComparison.OrdinalIgnoreCase)&&!database.Contains("Local",StringComparison.OrdinalIgnoreCase)){
 Console.Error.WriteLine("Refusing to seed: database name must include Dev, Test or Local.");return 2;
}
await using var tx=await c.BeginTransactionAsync();
try {
 await using var insert=new SqlCommand(@"INSERT dbo.AppUsers(Name,DateOfBirth,Designation,Email,NormalizedEmail,PasswordHash,CreatedAtUtc,UpdatedAtUtc,IsActive)
 OUTPUT INSERTED.UserId VALUES(N'Demo Student','2004-05-14','Student',@e,@ne,@p,SYSUTCDATETIME(),SYSUTCDATETIME(),1)",c,(SqlTransaction)tx);
 insert.Parameters.Add("@e",System.Data.SqlDbType.NVarChar,254).Value=email;insert.Parameters.Add("@ne",System.Data.SqlDbType.NVarChar,254).Value=email.ToLowerInvariant();insert.Parameters.Add("@p",System.Data.SqlDbType.NVarChar,512).Value=hash;
 var userId=Convert.ToInt64(await insert.ExecuteScalarAsync());
 await using var record=new SqlCommand(@"INSERT dbo.StudentRecords(UserId,EnrollmentNumber,NormalizedEnrollmentNumber,Department,YearOfStudy,CreatedAtUtc,UpdatedAtUtc)
 VALUES(@u,@e,@ne,N'Computer Science and Engineering',2,SYSUTCDATETIME(),SYSUTCDATETIME())",c,(SqlTransaction)tx);
 var enrollment="DEMO"+Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();record.Parameters.Add("@u",System.Data.SqlDbType.BigInt).Value=userId;record.Parameters.Add("@e",System.Data.SqlDbType.NVarChar,30).Value=enrollment;record.Parameters.Add("@ne",System.Data.SqlDbType.NVarChar,30).Value=enrollment;await record.ExecuteNonQueryAsync();
 await tx.CommitAsync();
 Console.WriteLine("Synthetic Student created. Store these credentials securely; password is shown once.");
 Console.WriteLine($"Email: {email}");Console.WriteLine($"Password: {password}");Console.WriteLine($"Enrollment: {enrollment}");
} catch { await tx.RollbackAsync();throw; }
return 0;
