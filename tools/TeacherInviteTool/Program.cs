using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
var cs=Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
if(string.IsNullOrWhiteSpace(cs)){Console.Error.WriteLine("Set ConnectionStrings__DefaultConnection in your local secret environment.");return 2;}
var command=args.FirstOrDefault()?.ToLowerInvariant()??"help";
await using var connection=new SqlConnection(cs);await connection.OpenAsync();
switch(command) {
 case "create":
  var hours=72;if(args.Length>1&&(!int.TryParse(args[1],out hours)||hours<1||hours>720)){Console.Error.WriteLine("Expiry hours must be 1–720.");return 2;}
  var token=Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_');
  var hash=SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token));
  await using(var cmd=new SqlCommand("INSERT dbo.TeacherInvitations(TokenHash,CreatedAtUtc,ExpiresAtUtc) VALUES(@h,SYSUTCDATETIME(),DATEADD(hour,@hours,SYSUTCDATETIME()))",connection)){
   cmd.Parameters.Add("@h",System.Data.SqlDbType.Binary,32).Value=hash;cmd.Parameters.Add("@hours",System.Data.SqlDbType.Int).Value=hours;await cmd.ExecuteNonQueryAsync();
  }
  Console.WriteLine("ONE-TIME TEACHER INVITATION — copy and deliver securely now:");
  Console.WriteLine(token);Console.WriteLine($"Expires in {hours} hours. It will not be displayed again.");return 0;
 case "list":
  await using(var cmd=new SqlCommand("SELECT InvitationId,CreatedAtUtc,ExpiresAtUtc,ConsumedAtUtc,RevokedAtUtc FROM dbo.TeacherInvitations ORDER BY InvitationId DESC",connection))
  await using(var r=await cmd.ExecuteReaderAsync()){while(await r.ReadAsync())Console.WriteLine($"#{r.GetInt64(0)} created={r.GetDateTime(1):O} expires={r.GetDateTime(2):O} consumed={(r.IsDBNull(3)?"no":r.GetDateTime(3).ToString("O"))} revoked={(r.IsDBNull(4)?"no":r.GetDateTime(4).ToString("O"))}");}
  return 0;
 case "revoke":
  if(args.Length<2||!long.TryParse(args[1],out var id)){Console.Error.WriteLine("Usage: revoke <invitationId>");return 2;}
  await using(var cmd=new SqlCommand("UPDATE dbo.TeacherInvitations SET RevokedAtUtc=SYSUTCDATETIME() WHERE InvitationId=@id AND ConsumedAtUtc IS NULL AND RevokedAtUtc IS NULL",connection)){cmd.Parameters.Add("@id",System.Data.SqlDbType.BigInt).Value=id;Console.WriteLine(await cmd.ExecuteNonQueryAsync()==1?"Revoked.":"No revocable invitation found.");}
  return 0;
 default: Console.WriteLine("TeacherInviteTool create [expiryHours=72] | list | revoke <invitationId>");return 0;
}
