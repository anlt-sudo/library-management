using Library.Api.Dtos;
using Library.Api.Dtos.Common;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/loans")]
public class LoansController(ILoanService loanService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<LoanDto>>>> List([FromQuery] string? status) =>
        Ok(ApiResponse<IReadOnlyList<LoanDto>>.Ok(await loanService.ListAsync(status)));

    // Không có API đọc một phiếu nên trả 201 không kèm Location.
    [HttpPost]
    public async Task<ActionResult<ApiResponse<LoanDto>>> Create(CreateLoanRequest request) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse<LoanDto>.Ok(await loanService.CreateAsync(request)));

    // Cho phép gọi không có body = trả hôm nay (dd/loan.md §3.3).
    [HttpPost("{code}/return")]
    public async Task<ActionResult<ApiResponse<LoanDto>>> Return(
        string code, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ReturnLoanRequest? request) =>
        Ok(ApiResponse<LoanDto>.Ok(await loanService.ReturnAsync(code, request)));
}
