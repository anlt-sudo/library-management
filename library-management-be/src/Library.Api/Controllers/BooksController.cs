using Library.Api.Dtos;
using Library.Api.Dtos.Common;
using Library.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController(IBookService bookService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<BookDto>>>> Search(
        [FromQuery] string? search, [FromQuery] string? category, [FromQuery] string? sort) =>
        Ok(ApiResponse<IReadOnlyList<BookDto>>.Ok(await bookService.SearchAsync(search, category, sort)));

    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<string>>>> GetCategories() =>
        Ok(ApiResponse<IReadOnlyList<string>>.Ok(await bookService.GetCategoriesAsync()));

    [HttpGet("next-code")]
    public async Task<ActionResult<ApiResponse<NextCodeDto>>> GetNextCode() =>
        Ok(ApiResponse<NextCodeDto>.Ok(new NextCodeDto { Code = await bookService.GetNextCodeAsync() }));

    [HttpGet("{code}")]
    public async Task<ActionResult<ApiResponse<BookDto>>> GetByCode(string code) =>
        Ok(ApiResponse<BookDto>.Ok(await bookService.GetByCodeAsync(code)));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BookDto>>> Create(CreateBookRequest request)
    {
        var book = await bookService.CreateAsync(request);
        return CreatedAtAction(nameof(GetByCode), new { code = book.Code }, ApiResponse<BookDto>.Ok(book));
    }

    [HttpPut("{code}")]
    public async Task<ActionResult<ApiResponse<BookDto>>> Update(string code, UpdateBookRequest request) =>
        Ok(ApiResponse<BookDto>.Ok(await bookService.UpdateAsync(code, request)));

    [HttpDelete("{code}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(string code)
    {
        await bookService.DeleteAsync(code);
        return Ok(ApiResponse<object>.Ok(null!));
    }
}
