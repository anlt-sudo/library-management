using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class LoanRepository(LibraryDbContext context) : BaseRepository<Loan>(context), ILoanRepository
{
    // Loan không xoá mềm; luôn nạp kèm Member, Book để LoanDto có tên kể cả khi sách/thành viên đã xoá (dd/loan.md §1.3).
    protected override IQueryable<Loan> Active => Set.Include(l => l.Member).Include(l => l.Book);

    // Điều kiện lọc là FR-027 viết lại cho SQL; ba điều kiện loại trừ nhau và phủ hết (dd/loan.md §1.3).
    public async Task<IReadOnlyList<Loan>> ListAsync(LoanStatus? status, DateOnly today)
    {
        var query = status switch
        {
            LoanStatus.Returned => Active.Where(l => l.ReturnDate != null),
            LoanStatus.Overdue => Active.Where(l => l.ReturnDate == null && l.DueDate < today),
            LoanStatus.Borrowing => Active.Where(l => l.ReturnDate == null && l.DueDate >= today),
            _ => Active,
        };

        return await query.OrderByDescending(l => l.LoanDate).ThenByDescending(l => l.Code).ToListAsync();
    }

    public Task<int> CountActiveByMemberAsync(int memberId) =>
        Set.CountAsync(l => l.MemberId == memberId && l.ReturnDate == null);

    public Task<bool> HasOverdueAsync(int memberId, DateOnly today) =>
        Set.AnyAsync(l => l.MemberId == memberId && l.ReturnDate == null && l.DueDate < today);
}
