namespace StudentRecords.Application;
public interface IUserRepository {
 Task<UserAccount?> FindByEmail(string normalizedEmail,CancellationToken ct);
 Task<UserAccount?> FindById(long id,CancellationToken ct);
 Task UpdatePasswordHash(long id,string hash,CancellationToken ct);
 Task<long> RegisterStudent(UserAccount user,CancellationToken ct);
 Task<long> RegisterTeacherWithInvitation(UserAccount user,byte[] invitationHash,CancellationToken ct);
}
public interface IStudentRepository {
 Task<PageResult<StudentRecord>> List(int page,int pageSize,string search,CancellationToken ct);
 Task<PageResult<EligibleStudent>> Eligible(int page,int pageSize,string search,CancellationToken ct);
 Task<StudentRecord?> Get(long id,CancellationToken ct);
 Task<StudentRecord?> GetForUser(long userId,CancellationToken ct);
 Task<StudentRecord> Create(long studentUserId,string enrollment,string department,short year,CancellationToken ct);
 Task<StudentRecord> Update(long id,string enrollment,string department,short year,byte[] rowVersion,CancellationToken ct);
 Task Delete(long id,CancellationToken ct);
}
public interface ITokenIssuer { LoginResult Issue(UserAccount user); }
public interface IClock { DateTime UtcNow {get;} }
