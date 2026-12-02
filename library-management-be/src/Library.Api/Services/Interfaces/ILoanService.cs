using Library.Api.Dtos;

namespace Library.Api.Services.Interfaces;

// Không kế thừa IBaseService: phiếu không sửa, không xoá (architecture.md §3.1).
public interface ILoanService
{
    Task<IReadOnlyList<LoanDto>> ListAsync(string? status);

    Task<LoanDto> CreateAsync(CreateLoanRequest request);

    Task<LoanDto> ReturnAsync(string code, ReturnLoanRequest? request);
}
