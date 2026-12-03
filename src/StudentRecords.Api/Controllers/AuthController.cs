using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRecords.Application;
using StudentRecords.Api.Contracts;
namespace StudentRecords.Api.Controllers;
[ApiController,Route("api/auth")]
public sealed class AuthController(AuthService auth):ControllerBase {
 [AllowAnonymous,HttpPost("register"),EnableRateLimiting("register")]
 public async Task<IActionResult> Register(RegisterRequest request,CancellationToken ct) { var x=await auth.Register(request,ct);return Created("/api/auth/me",new RegistrationResponse(x.UserId,x.Name,x.DateOfBirth,x.Designation,x.Email)); }
 [AllowAnonymous,HttpPost("login"),EnableRateLimiting("login")]
 public async Task<IActionResult> Login(LoginRequest request,CancellationToken ct) { var x=await auth.Login(request,ct);return Ok(new LoginResponse(x.AccessToken,x.TokenType,x.ExpiresAtUtc,ApiResponseMapper.Map(x.User))); }
 [Authorize,HttpGet("me")]
 public async Task<IActionResult> Me(CancellationToken ct) {
  if(!long.TryParse(User.FindFirstValue("sub"),out var id))return Unauthorized();
  return Ok(ApiResponseMapper.Map(await auth.Me(id,ct)));
 }
}
