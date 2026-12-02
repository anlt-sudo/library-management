using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class LoanRepository(LibraryDbContext context) : BaseRepository<Loan>(context), ILoanRepository
{
    // Loan không xoá mềm; luôn nạp kèm Member, Book để LoanDto có tên kể cả khi sách/thành viên đã xoá (dd/loan.md §1.3).
    protected override IQueryable<Loan> Active => Set.Include(l => l.Member).Include(l => l.Book);

    public async Task<IReadOnlyList<Loan>> ListAsync() =>
        await Active.OrderByDescending(l => l.LoanDate).ThenByDescending(l => l.Code).ToListAsync();

    public Task<int> CountActiveByMemberAsync(int memberId) =>
        Set.CountAsync(l => l.MemberId == memberId && l.ReturnDate == null);

    public Task<bool> HasOverdueAsync(int memberId, DateOnly today) =>
        Set.AnyAsync(l => l.MemberId == memberId && l.ReturnDate == null && l.DueDate < today);
}
