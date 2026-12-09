using Library.Api.Domain;

namespace Library.Api.Repositories.Interfaces;

public interface IBookRepository : IBaseRepository<Book>
{
    // Sách chưa xoá, kèm số phiếu chưa trả của từng sách; sắp theo sort (FR-034).
    Task<IReadOnlyList<(Book Book, int ActiveLoans)>> SearchAsync(string? search, string? category, BookSort sort);

    // Thể loại đang có trong các sách chưa xoá, sắp A→Z.
    Task<IReadOnlyList<string>> GetCategoriesAsync();

    Task<int> CountActiveLoansAsync(int bookId);
}
