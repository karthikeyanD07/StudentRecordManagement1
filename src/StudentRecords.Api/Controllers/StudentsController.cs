using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRecords.Application;
using StudentRecords.Api.Contracts;
namespace StudentRecords.Api.Controllers;
[ApiController,Route("api/students"),Authorize]
public sealed class StudentsController(StudentService students):ControllerBase {
 [HttpGet,Authorize(Roles="Teacher")]
 public async Task<IActionResult> List([FromQuery]int page=1,[FromQuery]int pageSize=20,[FromQuery]string? search=null,CancellationToken ct=default) { ValidatePage(page,pageSize,search);return Ok(ApiResponseMapper.Map(await students.List(page,pageSize,search,ct))); }
 [HttpGet("eligible-accounts"),Authorize(Roles="Teacher")]
 public async Task<IActionResult> Eligible([FromQuery]int page=1,[FromQuery]int pageSize=20,[FromQuery]string? search=null,CancellationToken ct=default) { ValidatePage(page,pageSize,search);return Ok(ApiResponseMapper.Map(await students.Eligible(page,pageSize,search,ct))); }
 [HttpGet("me"),Authorize(Roles="Student")]
 public async Task<IActionResult> Mine(CancellationToken ct) { var x=await students.Mine(CurrentId(),ct);return Ok(new StudentMeResponseDto(x.HasRecord,x.Record is null?null:ApiResponseMapper.Map(x.Record))); }
 [HttpGet("{studentRecordId:long}"),Authorize(Roles="Teacher")]
 public async Task<IActionResult> Get(long studentRecordId,CancellationToken ct)=>Ok(ApiResponseMapper.Map(await students.Get(studentRecordId,ct)));
 [HttpPost,Authorize(Roles="Teacher")]
 public async Task<IActionResult> Create(CreateStudentRequest request,CancellationToken ct) { var result=await students.Create(request,ct);return Created($"/api/students/{result.StudentRecordId}",ApiResponseMapper.Map(result)); }
 [HttpPut("{studentRecordId:long}"),Authorize(Roles="Teacher")]
 public async Task<IActionResult> Update(long studentRecordId,UpdateStudentRequest request,CancellationToken ct)=>Ok(ApiResponseMapper.Map(await students.Update(studentRecordId,request,ct)));
 [HttpDelete("{studentRecordId:long}"),Authorize(Roles="Teacher")]
 public async Task<IActionResult> Delete(long studentRecordId,CancellationToken ct) { await students.Delete(studentRecordId,ct);return NoContent(); }
 long CurrentId()=>long.TryParse(User.FindFirstValue("sub"),out var id)?id:throw new DomainException("Invalid subject claim.",401);
 static void ValidatePage(int page,int size,string? search) { if(page<1||size<1||size>50||(long)(page-1)*size>int.MaxValue||(search?.Length??0)>100)throw new DomainException("Invalid pagination or search parameters."); }
}
