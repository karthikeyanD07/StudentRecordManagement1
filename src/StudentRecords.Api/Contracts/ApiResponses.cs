using StudentRecords.Application;
namespace StudentRecords.Api.Contracts;
public sealed record AuthUserResponse(long UserId,string Name,string Email,string Designation);
public sealed record RegistrationResponse(long UserId,string Name,DateOnly DateOfBirth,string Designation,string Email);
public sealed record LoginResponse(string AccessToken,string TokenType,DateTime ExpiresAtUtc,AuthUserResponse User);
public sealed record StudentRecordResponse(long StudentRecordId,long StudentUserId,string Name,string Email,string EnrollmentNumber,string Department,short YearOfStudy,DateTime CreatedAtUtc,DateTime UpdatedAtUtc,string RowVersion);
public sealed record EligibleStudentResponse(long UserId,string Name,string Email);
public sealed record PageResponse<T>(IReadOnlyList<T> Items,int Page,int PageSize,int TotalCount,int TotalPages);
public sealed record StudentMeResponseDto(bool HasRecord,StudentRecordResponse? Record);
public static class ApiResponseMapper {
 public static AuthUserResponse Map(AuthUser x)=>new(x.UserId,x.Name,x.Email,x.Designation);
 public static StudentRecordResponse Map(StudentRecord x)=>new(x.StudentRecordId,x.StudentUserId,x.Name,x.Email,x.EnrollmentNumber,x.Department,x.YearOfStudy,x.CreatedAtUtc,x.UpdatedAtUtc,Convert.ToBase64String(x.RowVersion));
 public static PageResponse<StudentRecordResponse> Map(PageResult<StudentRecord> x)=>new(x.Items.Select(Map).ToArray(),x.Page,x.PageSize,x.TotalCount,x.TotalPages);
 public static PageResponse<EligibleStudentResponse> Map(PageResult<EligibleStudent> x)=>new(x.Items.Select(u=>new EligibleStudentResponse(u.UserId,u.Name,u.Email)).ToArray(),x.Page,x.PageSize,x.TotalCount,x.TotalPages);
}
