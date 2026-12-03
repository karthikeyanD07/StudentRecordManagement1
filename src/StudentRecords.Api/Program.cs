using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StudentRecords.Application;
using StudentRecords.Infrastructure;
using StudentRecords.Api.Security;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IClock,SystemClock>();
builder.Services.AddSingleton<IPasswordHasher<UserAccount>,PasswordHasher<UserAccount>>();
builder.Services.AddSingleton<SqlConnectionFactory>();
builder.Services.AddScoped<IUserRepository,SqlUserRepository>();
builder.Services.AddScoped<IStudentRepository,SqlStudentRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddSingleton<ITokenIssuer,JwtTokenIssuer>();
var issuer=builder.Configuration["Jwt:Issuer"]??throw new InvalidOperationException("Jwt:Issuer is required.");
var audience=builder.Configuration["Jwt:Audience"]??throw new InvalidOperationException("Jwt:Audience is required.");
var key=builder.Configuration["Jwt:SigningKey"]??throw new InvalidOperationException("Jwt:SigningKey is required.");
if(Encoding.UTF8.GetByteCount(key)<32)throw new InvalidOperationException("Jwt:SigningKey must contain at least 256 bits.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>{
 o.MapInboundClaims=false;
 o.TokenValidationParameters=new TokenValidationParameters {ValidateIssuer=true,ValidIssuer=issuer,ValidateAudience=true,ValidAudience=audience,ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),ValidateLifetime=true,ClockSkew=TimeSpan.FromSeconds(60),ValidAlgorithms=[SecurityAlgorithms.HmacSha256],NameClaimType="sub",RoleClaimType="role"};
 o.Events=new JwtBearerEvents {
  OnChallenge=async context=>{context.HandleResponse();context.Response.StatusCode=401;context.Response.ContentType="application/problem+json";await context.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title="Unauthorized",Status=401,Detail="Authentication is required or the access token is invalid.",Extensions={["traceId"]=context.HttpContext.TraceIdentifier}});},
  OnForbidden=async context=>{context.Response.StatusCode=403;context.Response.ContentType="application/problem+json";await context.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title="Forbidden",Status=403,Detail="Your account does not have permission to perform this operation.",Extensions={["traceId"]=context.HttpContext.TraceIdentifier}});}
 };
});
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(o=>{
 o.RejectionStatusCode=429;o.OnRejected=async(context,token)=>{
  var response=context.HttpContext.Response;response.Headers["Retry-After"]="60";response.ContentType="application/problem+json";
  await response.WriteAsJsonAsync(new Microsoft.AspNetCore.Mvc.ProblemDetails{Type="about:blank",Title="Too many requests",Status=429,Detail="Please wait before trying again.",Extensions={["traceId"]=context.HttpContext.TraceIdentifier}},token);
 };
 o.AddPolicy("login",ctx=>RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=5,Window=TimeSpan.FromMinutes(1),QueueLimit=0}));
 o.AddPolicy("register",ctx=>RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=10,Window=TimeSpan.FromMinutes(1),QueueLimit=0}));
});
var app=builder.Build();
app.UseMiddleware<SafeExceptionMiddleware>();
if(!app.Environment.IsDevelopment())app.UseHsts();
app.UseHttpsRedirection();
app.Use(async(ctx,next)=>{
 ctx.Response.Headers["X-Content-Type-Options"]="nosniff";
 ctx.Response.Headers["Referrer-Policy"]="strict-origin-when-cross-origin";
 ctx.Response.Headers["X-Frame-Options"]="DENY";
 ctx.Response.Headers["Content-Security-Policy"]="default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; connect-src 'self'; object-src 'none'; base-uri 'self'; frame-ancestors 'none'; form-action 'self'";
 await next();
});
app.UseDefaultFiles();app.UseStaticFiles();app.UseRouting();app.UseRateLimiter();app.UseAuthentication();app.UseAuthorization();
app.Use(async(ctx,next)=>{
 if(ctx.User.Identity?.IsAuthenticated==true){
  var subject=ctx.User.FindFirst("sub")?.Value;
  if(!long.TryParse(subject,out var userId)){ctx.Response.StatusCode=401;ctx.Response.ContentType="application/problem+json";await ctx.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title="Unauthorized",Status=401,Detail="The access token subject is invalid.",Extensions={["traceId"]=ctx.TraceIdentifier}});return;}
  var accounts=ctx.RequestServices.GetRequiredService<IUserRepository>();
  var account=await accounts.FindById(userId,ctx.RequestAborted);
  var role=ctx.User.FindFirst("role")?.Value;
  if(account is null||!account.IsActive||!string.Equals(account.Designation,role,StringComparison.Ordinal)){ctx.Response.StatusCode=401;ctx.Response.ContentType="application/problem+json";await ctx.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title="Unauthorized",Status=401,Detail="The account is inactive or the access token is no longer valid.",Extensions={["traceId"]=ctx.TraceIdentifier}});return;}
 }
 if(ctx.Request.Path.StartsWithSegments("/api/auth"))ctx.Response.Headers["Cache-Control"]="no-store";
 await next();
});
app.MapControllers();
app.MapFallbackToFile("index.html");
app.Run();
public partial class Program { }
