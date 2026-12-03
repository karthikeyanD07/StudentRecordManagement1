using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using StudentRecords.Application;
namespace StudentRecords.Api.Security;
public sealed class SafeExceptionMiddleware(RequestDelegate next,ILogger<SafeExceptionMiddleware> log) {
 public async Task Invoke(HttpContext context) {
  try { await next(context); }
  catch(Exception ex) {
   var (status,title,detail)=ex switch {
    DomainException d=>(d.Status,d.Status==409?"Conflict":d.Status==401?"Unauthorized":"Request failed",d.Message),
    SqlException=>(503,"Service unavailable","The data service is temporarily unavailable."),
    _=>(500,"Server error","An unexpected error occurred.")
   };
   var trace=context.TraceIdentifier; if(status>=500)log.LogError("Request failed. TraceId={TraceId}; ExceptionType={ExceptionType}",trace,ex.GetType().Name);
   context.Response.StatusCode=status;context.Response.ContentType="application/problem+json";
   await context.Response.WriteAsJsonAsync(new ProblemDetails{Type="about:blank",Title=title,Status=status,Detail=detail,Extensions={["traceId"]=trace}});
  }
 }
}
