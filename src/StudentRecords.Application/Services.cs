using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace StudentRecords.Application;
public sealed class SystemClock : IClock { public DateTime UtcNow => DateTime.UtcNow; }
public sealed class AuthService(IUserRepository users,IPasswordHasher<UserAccount> hasher,ITokenIssuer tokens,IClock clock) {
 public async Task<RegistrationResult> Register(RegisterRequest r,CancellationToken ct) {
  var name=(r.Name??"").Trim(); var email=(r.Email??"").Trim(); var role=(r.Designation??"").Trim();
  if(name.Length is <1 or >100 || name.Any(char.IsControl)) throw new DomainException("Name must be 1–100 characters.");
  if(r.DateOfBirth is null || r.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue)>clock.UtcNow.Date) throw new DomainException("A valid date of birth not in the future is required.");
  if(role is not ("Student" or "Teacher")) throw new DomainException("Designation must be Student or Teacher.");
  if(email.Length>254 || !System.Net.Mail.MailAddress.TryCreate(email,out var parsed) || parsed.Address!=email) throw new DomainException("A valid email address is required.");
  if((r.Password??"").Length is <12 or >128) throw new DomainException("Password must be 12–128 characters.");
  if(role=="Teacher" && (string.IsNullOrWhiteSpace(r.InvitationCode) || r.InvitationCode.Length!=43 || r.InvitationCode.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='-'&&c!='_'))) throw new DomainException("A valid invitation code is required.");
  if(role=="Student" && !string.IsNullOrEmpty(r.InvitationCode)) throw new DomainException("Student registration does not accept an invitation code.");
  var normalized=email.ToLowerInvariant();
  if(await users.FindByEmail(normalized,ct) is not null) throw new DomainException("An account with this email already exists.",409);
  var draft=new UserAccount(0,name,r.DateOfBirth.Value,role,email,"",true);
  var hash=hasher.HashPassword(draft,r.Password!);
  var user=draft with {PasswordHash=hash};
  long id=role=="Teacher"
    ? await users.RegisterTeacherWithInvitation(user,SHA256.HashData(Encoding.UTF8.GetBytes(r.InvitationCode!)),ct)
    : await users.RegisterStudent(user,ct);
  return new RegistrationResult(id,name,r.DateOfBirth.Value,role,email);
 }
 public async Task<LoginResult> Login(LoginRequest r,CancellationToken ct) {
  var email=(r.Email??"").Trim().ToLowerInvariant();
  var user=await users.FindByEmail(email,ct);
  if(user is null || !user.IsActive || string.IsNullOrEmpty(r.Password)) throw new DomainException("Invalid email or password.",401);
  var result=hasher.VerifyHashedPassword(user,user.PasswordHash,r.Password);
  if(result==PasswordVerificationResult.Failed) throw new DomainException("Invalid email or password.",401);
  if(result==PasswordVerificationResult.SuccessRehashNeeded) await users.UpdatePasswordHash(user.UserId,hasher.HashPassword(user,r.Password),ct);
  return tokens.Issue(user);
 }
 public async Task<AuthUser> Me(long id,CancellationToken ct) {
  var u=await users.FindById(id,ct) ?? throw new DomainException("Account not found.",401);
  if(!u.IsActive) throw new DomainException("Account is inactive.",401);
  return new AuthUser(u.UserId,u.Name,u.Email,u.Designation);
 }
}
public sealed class StudentService(IStudentRepository repo) {
 public Task<PageResult<StudentRecord>> List(int p,int s,string? q,CancellationToken ct)=>repo.List(p,s,(q??"").Trim(),ct);
 public Task<PageResult<EligibleStudent>> Eligible(int p,int s,string? q,CancellationToken ct)=>repo.Eligible(p,s,(q??"").Trim(),ct);
 public async Task<StudentRecord> Get(long id,CancellationToken ct)=>await repo.Get(id,ct)??throw new DomainException("Student record not found.",404);
 public async Task<StudentMeResponse> Mine(long id,CancellationToken ct) { var record=await repo.GetForUser(id,ct); return new(record is not null,record); }
 public Task<StudentRecord> Create(CreateStudentRequest r,CancellationToken ct) {
  var e=(r.EnrollmentNumber??"").Trim(); var d=(r.Department??"").Trim();
  if(r.StudentUserId<=0 || e.Length is <1 or >30 || e.Any(char.IsControl) || d.Length is <1 or >100 || d.Any(char.IsControl) || r.YearOfStudy is <1 or >short.MaxValue) throw new DomainException("Student record fields are invalid.");
  return repo.Create(r.StudentUserId,e,d,(short)r.YearOfStudy,ct);
 }
 public Task<StudentRecord> Update(long id,UpdateStudentRequest r,CancellationToken ct) {
  var e=(r.EnrollmentNumber??"").Trim(); var d=(r.Department??"").Trim();
  if(e.Length is <1 or >30 || e.Any(char.IsControl) || d.Length is <1 or >100 || d.Any(char.IsControl) || r.YearOfStudy is <1 or >short.MaxValue) throw new DomainException("Student record fields are invalid.");
  byte[] rv; try { rv=Convert.FromBase64String(r.RowVersion??""); } catch { throw new DomainException("A valid rowVersion is required."); }
  if(rv.Length!=8) throw new DomainException("A valid rowVersion is required.");
  return repo.Update(id,e,d,(short)r.YearOfStudy,rv,ct);
 }
 public Task Delete(long id,CancellationToken ct)=>repo.Delete(id,ct);
}
