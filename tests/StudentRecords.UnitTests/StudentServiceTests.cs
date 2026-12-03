using Moq;using StudentRecords.Application;using Xunit;
public sealed class StudentServiceTests {
 readonly Mock<IStudentRepository> repo=new();StudentService S()=>new(repo.Object);
 [Fact] public async Task StudentCannotChooseInvalidEnrollment(){await Assert.ThrowsAsync<DomainException>(()=>S().Create(new(2,"","CSE",1),default));}
 [Fact] public async Task StudentCannotUseNonPositiveYear(){await Assert.ThrowsAsync<DomainException>(()=>S().Create(new(2,"E001","CSE",0),default));}
 [Fact] public async Task UpdateRequiresValidRowVersion(){await Assert.ThrowsAsync<DomainException>(()=>S().Update(1,new("E001","CSE",1,"not-base64"),default));}
 [Fact] public async Task NoRecordStateReturnsFalseAndNull(){repo.Setup(x=>x.GetForUser(7,It.IsAny<CancellationToken>())).ReturnsAsync((StudentRecord?)null);var r=await S().Mine(7,default);Assert.False(r.HasRecord);Assert.Null(r.Record);}
}
