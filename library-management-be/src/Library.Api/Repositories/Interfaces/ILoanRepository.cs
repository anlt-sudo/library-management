using Library.Api.Domain;

namespace Library.Api.Repositories.Interfaces;

public interface ILoanRepository : IBaseRepository<Loan>
{
    // Phiếu kèm Member, Book (kể cả đã xoá mềm); mới nhất trước. status = null → không lọc (FR-027, FR-028).
    Task<IReadOnlyList<Loan>> ListAsync(LoanStatus? status, DateOnly today);

    // Số phiếu chưa trả của thành viên (BR-01).
    Task<int> CountActiveByMemberAsync(int memberId);

    // Có phiếu chưa trả mà hạn trả trước hôm nay (BR-03).
    Task<bool> HasOverdueAsync(int memberId, DateOnly today);
}
