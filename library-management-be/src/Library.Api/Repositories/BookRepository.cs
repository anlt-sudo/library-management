using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Repositories;

public class BookRepository(LibraryDbContext context) : BaseRepository<Book>(context), IBookRepository
{
    private const string LikeEscape = "\\";

    public async Task<IReadOnlyList<(Book Book, int ActiveLoans)>> SearchAsync(string? search, string? category)
    {
        var query = Active;

        if (!string.IsNullOrWhiteSpace(search))
        {
            // ILIKE không phân biệt hoa thường, kể cả chữ có dấu (FR-002); ký tự đại diện trong từ khoá được hiểu theo nghĩa đen.
            var pattern = $"%{EscapeLike(search.Trim())}%";
            query = query.Where(b =>
                EF.Functions.ILike(b.Title, pattern, LikeEscape) || EF.Functions.ILike(b.Author, pattern, LikeEscape));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var trimmed = category.Trim();
            query = query.Where(b => b.Category == trimmed);
        }

        var rows = await query
            .OrderBy(b => b.Code)
            .Select(b => new
            {
                Book = b,
                ActiveLoans = Context.Loans.Count(l => l.BookId == b.Id && l.ReturnDate == null),
            })
            .ToListAsync();

        return rows.Select(r => (r.Book, r.ActiveLoans)).ToList();
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync() =>
        await Active.Select(b => b.Category).Distinct().OrderBy(c => c).ToListAsync();

    public Task<int> CountActiveLoansAsync(int bookId) =>
        Context.Loans.CountAsync(l => l.BookId == bookId && l.ReturnDate == null);

    private static string EscapeLike(string value) =>
        value.Replace(LikeEscape, LikeEscape + LikeEscape).Replace("%", LikeEscape + "%").Replace("_", LikeEscape + "_");
}
