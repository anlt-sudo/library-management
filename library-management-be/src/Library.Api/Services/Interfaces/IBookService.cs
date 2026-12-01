using Library.Api.Dtos;

namespace Library.Api.Services.Interfaces;

public interface IBookService : IBaseService<BookDto, CreateBookRequest, UpdateBookRequest>
{
    Task<IReadOnlyList<BookDto>> SearchAsync(string? search, string? category);
    Task<IReadOnlyList<string>> GetCategoriesAsync();
}
