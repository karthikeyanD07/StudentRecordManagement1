namespace StudentRecords.Application;
public sealed record UserAccount(long UserId,string Name,DateOnly DateOfBirth,string Designation,string Email,string PasswordHash,bool IsActive);
public sealed record StudentRecord(long StudentRecordId,long StudentUserId,string Name,string Email,string EnrollmentNumber,string Department,short YearOfStudy,DateTime CreatedAtUtc,DateTime UpdatedAtUtc,byte[] RowVersion);
public sealed record EligibleStudent(long UserId,string Name,string Email);
public sealed record PageResult<T>(IReadOnlyList<T> Items,int Page,int PageSize,int TotalCount,int TotalPages);
public sealed record RegisterRequest(string? Name,DateOnly? DateOfBirth,string? Designation,string? Email,string? Password,string? InvitationCode);
public sealed record LoginRequest(string? Email,string? Password);
public sealed record CreateStudentRequest(long StudentUserId,string? EnrollmentNumber,string? Department,int YearOfStudy);
public sealed record UpdateStudentRequest(string? EnrollmentNumber,string? Department,int YearOfStudy,string? RowVersion);
public sealed record AuthUser(long UserId,string Name,string Email,string Designation);
public sealed record RegistrationResult(long UserId,string Name,DateOnly DateOfBirth,string Designation,string Email);
public sealed record LoginResult(string AccessToken,string TokenType,DateTime ExpiresAtUtc,AuthUser User);
public sealed record StudentMeResponse(bool HasRecord,StudentRecord? Record);
public sealed class DomainException(string message,int status=400,string? code=null):Exception(message) { public int Status {get;}=status; public string? Code {get;}=code; }
