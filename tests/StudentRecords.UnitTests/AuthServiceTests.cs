using Microsoft.AspNetCore.Identity;
using Moq;
using StudentRecords.Application;
using Xunit;
public sealed class AuthServiceTests {
 readonly Mock<IUserRepository> users=new();readonly Mock<ITokenIssuer> tokens=new();readonly Mock<IClock> clock=new();
 readonly PasswordHasher<UserAccount> hasher=new();
 AuthService Create()=>new(users.Object,hasher,tokens.Object,clock.Object);
 [Fact] public async Task StudentRegistrationDoesNotRequireInvitation(){clock.SetupGet(x=>x.UtcNow).Returns(new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc));users.Setup(x=>x.FindByEmail(It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync((UserAccount?)null);users.Setup(x=>x.RegisterStudent(It.IsAny<UserAccount>(),It.IsAny<CancellationToken>())).ReturnsAsync(12);var result=await Create().Register(new("Asha",new DateOnly(2003,4,12),"Student","asha@example.test","long passphrase 123",null),default);Assert.Equal(12,result.UserId);Assert.Equal("Student",result.Designation);Assert.Equal(new DateOnly(2003,4,12),result.DateOfBirth);}
 [Fact] public async Task TeacherRegistrationRequiresInvitation(){clock.SetupGet(x=>x.UtcNow).Returns(DateTime.UtcNow);await Assert.ThrowsAsync<DomainException>(()=>Create().Register(new("Ravi",new DateOnly(1990,8,20),"Teacher","ravi@example.test","long passphrase 123",null),default));}
 [Fact] public async Task RegistrationRejectsShortPassword(){clock.SetupGet(x=>x.UtcNow).Returns(DateTime.UtcNow);await Assert.ThrowsAsync<DomainException>(()=>Create().Register(new("Asha",new DateOnly(2003,4,12),"Student","asha@example.test","short",null),default));}
 [Fact] public async Task RegistrationRejectsFutureBirthDate(){clock.SetupGet(x=>x.UtcNow).Returns(new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc));await Assert.ThrowsAsync<DomainException>(()=>Create().Register(new("Asha",new DateOnly(2027,1,1),"Student","asha@example.test","long passphrase 123",null),default));}
 [Fact] public async Task DuplicateEmailIsRejected(){clock.SetupGet(x=>x.UtcNow).Returns(DateTime.UtcNow);users.Setup(x=>x.FindByEmail("asha@example.test",It.IsAny<CancellationToken>())).ReturnsAsync(new UserAccount(1,"Asha",new DateOnly(2003,1,1),"Student","asha@example.test","hash",true));var ex=await Assert.ThrowsAsync<DomainException>(()=>Create().Register(new("Asha",new DateOnly(2003,1,1),"Student","asha@example.test","long passphrase 123",null),default));Assert.Equal(409,ex.Status);}
 [Fact] public async Task LoginUsesGenericFailureForUnknownAccount(){users.Setup(x=>x.FindByEmail(It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync((UserAccount?)null);var ex=await Assert.ThrowsAsync<DomainException>(()=>Create().Login(new("unknown@example.test","not-a-password"),default));Assert.Equal(401,ex.Status);Assert.Equal("Invalid email or password.",ex.Message);}

 [Fact] public async Task ValidTeacherInvitationUsesTransactionalRepositoryPath(){
  clock.SetupGet(x=>x.UtcNow).Returns(DateTime.UtcNow);
  users.Setup(x=>x.FindByEmail(It.IsAny<string>(),It.IsAny<CancellationToken>())).ReturnsAsync((UserAccount?)null);
  users.Setup(x=>x.RegisterTeacherWithInvitation(It.IsAny<UserAccount>(),It.Is<byte[]>(h=>h.Length==32),It.IsAny<CancellationToken>())).ReturnsAsync(19);
  var result=await Create().Register(new("Ravi",new DateOnly(1990,8,20),"Teacher","ravi@example.test","another long passphrase",new string('A',43)),default);
  Assert.Equal(19,result.UserId);Assert.Equal("Teacher",result.Designation);
  users.Verify(x=>x.RegisterTeacherWithInvitation(It.IsAny<UserAccount>(),It.Is<byte[]>(h=>h.Length==32),It.IsAny<CancellationToken>()),Times.Once);
 }
 [Fact] public async Task StudentRegistrationRejectsInvitationField(){
  clock.SetupGet(x=>x.UtcNow).Returns(DateTime.UtcNow);
  await Assert.ThrowsAsync<DomainException>(()=>Create().Register(new("Asha",new DateOnly(2003,4,12),"Student","asha@example.test","long passphrase 123","unexpected"),default));
 }
 [Fact] public async Task InactiveAccountCannotLogin(){
  var u=new UserAccount(4,"Asha",new DateOnly(2003,4,12),"Student","asha@example.test","unused-hash",false);
  users.Setup(x=>x.FindByEmail("asha@example.test",It.IsAny<CancellationToken>())).ReturnsAsync(u);
  var ex=await Assert.ThrowsAsync<DomainException>(()=>Create().Login(new("asha@example.test","long passphrase"),default));
  Assert.Equal(401,ex.Status);
 }
}
