using Library.Api.Dtos;

namespace Library.Api.Services.Interfaces;

public interface IBookService : IBaseService<BookDto, CreateBookRequest, UpdateBookRequest>
{
    // sort: null/rỗng = theo mã, "year_asc", "year_desc"; giá trị khác → INVALID_REQUEST (FR-034).
    Task<IReadOnlyList<BookDto>> SearchAsync(string? search, string? category, string? sort = null);
    Task<IReadOnlyList<string>> GetCategoriesAsync();
}
