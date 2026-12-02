using Library.Api.Domain;

namespace Library.Api.Repositories.Interfaces;

public interface IMemberRepository : IBaseRepository<Member>
{
    // Thành viên chưa xoá, kèm số phiếu chưa trả của từng người; sắp theo mã.
    Task<IReadOnlyList<(Member Member, int ActiveLoans)>> SearchAsync(string? search);

    // Email (đã chữ thường) thuộc một thành viên chưa xoá khác excludeMemberId (OQ-03).
    Task<bool> EmailExistsAsync(string email, int? excludeMemberId);

    Task<int> CountActiveLoansAsync(int memberId);
}
