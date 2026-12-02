using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class MemberRepository(LibraryDbContext context) : BaseRepository<Member>(context), IMemberRepository
{
    public async Task<IReadOnlyList<(Member Member, int ActiveLoans)>> SearchAsync(string? search)
    {
        var query = Active;

        if (!string.IsNullOrWhiteSpace(search))
        {
            // ILIKE không phân biệt hoa thường, kể cả chữ có dấu (FR-011).
            var pattern = $"%{EscapeLike(search.Trim())}%";
            query = query.Where(m =>
                EF.Functions.ILike(m.FullName, pattern, LikeEscape) || EF.Functions.ILike(m.Email, pattern, LikeEscape));
        }

        var rows = await query
            .OrderBy(m => m.Code)
            .Select(m => new
            {
                Member = m,
                ActiveLoans = Context.Loans.Count(l => l.MemberId == m.Id && l.ReturnDate == null),
            })
            .ToListAsync();

        return rows.Select(r => (r.Member, r.ActiveLoans)).ToList();
    }

    public Task<bool> EmailExistsAsync(string email, int? excludeMemberId) =>
        Active.AnyAsync(m => m.Email == email && (excludeMemberId == null || m.Id != excludeMemberId));

    public Task<int> CountActiveLoansAsync(int memberId) =>
        Context.Loans.CountAsync(l => l.MemberId == memberId && l.ReturnDate == null);
}
