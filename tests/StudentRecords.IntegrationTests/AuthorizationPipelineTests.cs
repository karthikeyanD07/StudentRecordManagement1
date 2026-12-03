using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Xunit;

public sealed class AuthorizationPipelineTests : IClassFixture<SrmsFactory> {
 readonly HttpClient client;
 public AuthorizationPipelineTests(SrmsFactory factory){client=factory.CreateClient(new WebApplicationFactoryClientOptions{BaseAddress=new Uri("https://localhost")});}
 [Fact] public async Task AnonymousCannotListStudentRecords(){var response=await client.GetAsync("/api/students");Assert.Equal(System.Net.HttpStatusCode.Unauthorized,response.StatusCode);}
 [Fact] public async Task StudentCannotCallTeacherListDirectly(){client.DefaultRequestHeaders.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",Token("Student"));var response=await client.GetAsync("/api/students");Assert.Equal(System.Net.HttpStatusCode.Forbidden,response.StatusCode);}
 [Fact] public async Task StudentCannotCallTeacherCreateDirectly(){client.DefaultRequestHeaders.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",Token("Student"));var response=await client.PostAsJsonAsync("/api/students",new{studentUserId=2,enrollmentNumber="E001",department="CSE",yearOfStudy=1});Assert.Equal(System.Net.HttpStatusCode.Forbidden,response.StatusCode);}
 [Fact] public async Task WrongAudienceTokenIsRejected(){client.DefaultRequestHeaders.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",Token("Student","wrong-audience"));var response=await client.GetAsync("/api/auth/me");Assert.Equal(System.Net.HttpStatusCode.Unauthorized,response.StatusCode);}

 [Theory]
 [InlineData("GET","/api/students/eligible-accounts")]
 [InlineData("GET","/api/students/501")]
 [InlineData("PUT","/api/students/501")]
 [InlineData("DELETE","/api/students/501")]
 public async Task StudentCannotCallAnyTeacherCrudOrLookupEndpoint(string method,string path){
  client.DefaultRequestHeaders.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",Token("Student"));
  using var request=new HttpRequestMessage(new HttpMethod(method),path);
  if(method=="PUT")request.Content=JsonContent.Create(new{enrollmentNumber="E001",department="CSE",yearOfStudy=1,rowVersion="AAAAAAAAAAA="});
  var response=await client.SendAsync(request);
  Assert.Equal(System.Net.HttpStatusCode.Forbidden,response.StatusCode);
 }
 static string Token(string role,string audience="StudentRecordsManagement.Web"){
  var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SrmsFactory.SigningKey));
  var claims=new[]{new Claim("sub","123"),new Claim("email","student@example.test"),new Claim("role",role),new Claim("jti",Guid.NewGuid().ToString()),new Claim("iat",DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),ClaimValueTypes.Integer64)};
  var token=new JwtSecurityToken("StudentRecordsManagement",audience,claims,DateTime.UtcNow.AddMinutes(-1),DateTime.UtcNow.AddMinutes(5),new SigningCredentials(key,SecurityAlgorithms.HmacSha256));
  return new JwtSecurityTokenHandler().WriteToken(token);
 }
}
public sealed class SrmsFactory : WebApplicationFactory<Program> {
 public const string SigningKey="local-test-only-key-material-32-bytes-minimum-123456";

 static SrmsFactory() {
  // These variables are scoped to the integration-test process.
  // WebApplication.CreateBuilder reads them before Program.cs validates JWT settings.
  Environment.SetEnvironmentVariable("Jwt__Issuer","StudentRecordsManagement");
  Environment.SetEnvironmentVariable("Jwt__Audience","StudentRecordsManagement.Web");
  Environment.SetEnvironmentVariable("Jwt__SigningKey",SigningKey);
  Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection",
   "Server=localhost;Database=SRMS_TestOnly;Trusted_Connection=True;TrustServerCertificate=True");
 }
}

