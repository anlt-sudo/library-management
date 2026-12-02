using Library.Api.Dtos;
using Library.Api.Dtos.Common;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController(IMemberService memberService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MemberDto>>>> Search([FromQuery] string? search) =>
        Ok(ApiResponse<IReadOnlyList<MemberDto>>.Ok(await memberService.SearchAsync(search)));

    [HttpGet("next-code")]
    public async Task<ActionResult<ApiResponse<NextCodeDto>>> GetNextCode() =>
        Ok(ApiResponse<NextCodeDto>.Ok(new NextCodeDto { Code = await memberService.GetNextCodeAsync() }));

    [HttpGet("{code}")]
    public async Task<ActionResult<ApiResponse<MemberDto>>> GetByCode(string code) =>
        Ok(ApiResponse<MemberDto>.Ok(await memberService.GetByCodeAsync(code)));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<MemberDto>>> Create(CreateMemberRequest request)
    {
        var member = await memberService.CreateAsync(request);
        return CreatedAtAction(nameof(GetByCode), new { code = member.Code }, ApiResponse<MemberDto>.Ok(member));
    }

    [HttpPut("{code}")]
    public async Task<ActionResult<ApiResponse<MemberDto>>> Update(string code, UpdateMemberRequest request) =>
        Ok(ApiResponse<MemberDto>.Ok(await memberService.UpdateAsync(code, request)));

    [HttpDelete("{code}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(string code)
    {
        await memberService.DeleteAsync(code);
        return Ok(ApiResponse<object>.Ok(null!));
    }
}
