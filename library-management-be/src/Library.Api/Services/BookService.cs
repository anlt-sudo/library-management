using System.Text.Json;
using System.Text.RegularExpressions;
using Library.Api.Domain;
using Library.Api.Dtos;
using Library.Api.Errors;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services.Interfaces;

namespace Library.Api.Services;

// Luật sách theo specs/dd/book.md; thứ tự kiểm tra: tồn tại → từng trường (§2) → luật cần đọc CSDL.
public partial class BookService(IBookRepository repository, CodeGenerator codeGenerator, TimeProvider timeProvider)
    : IBookService
{
    private const int TitleMaxLength = 200;
    private const int AuthorMaxLength = 100;
    private const int CategoryMaxLength = 50;
    private const int QuantityMin = 1;
    private const int QuantityMax = 9999;
    private const int PublishedYearMin = 1900;

    public async Task<IReadOnlyList<BookDto>> SearchAsync(string? search, string? category, string? sort = null)
    {
        var rows = await repository.SearchAsync(search, category, ParseSort(sort));
        return rows.Select(r => ToDto(r.Book, r.ActiveLoans)).ToList();
    }

    public Task<IReadOnlyList<string>> GetCategoriesAsync() => repository.GetCategoriesAsync();

    public async Task<BookDto> GetByCodeAsync(string code)
    {
        var book = await FindAsync(code);
        return ToDto(book, await repository.CountActiveLoansAsync(book.Id));
    }

    public Task<string> GetNextCodeAsync() => codeGenerator.NextAsync(repository, 'B', "sách");

    public async Task<BookDto> CreateAsync(CreateBookRequest request)
    {
        var code = ValidateCode(request.Code);
        var fields = ValidateFields(request.Title, request.Author, request.Category, request.PublishedYear, request.Quantity);

        if (await repository.CodeExistsAsync(code))
        {
            throw new BusinessException(ErrorCodes.BookCodeDuplicate, "code", Args("code", code));
        }

        var book = new Book
        {
            Code = code,
            Title = fields.Title,
            Author = fields.Author,
            Category = fields.Category,
            PublishedYear = fields.PublishedYear,
            Quantity = fields.Quantity,
        };
        await repository.AddAsync(book);
        await repository.SaveChangesAsync();

        return ToDto(book, activeLoans: 0);
    }

    public async Task<BookDto> UpdateAsync(string code, UpdateBookRequest request)
    {
        var book = await FindAsync(code);
        var fields = ValidateFields(request.Title, request.Author, request.Category, request.PublishedYear, request.Quantity);

        var activeLoans = await repository.CountActiveLoansAsync(book.Id);
        if (fields.Quantity < activeLoans)
        {
            throw new BusinessException(ErrorCodes.BookQuantityBelowOnLoan, "quantity", Args("n", activeLoans));
        }

        book.Title = fields.Title;
        book.Author = fields.Author;
        book.Category = fields.Category;
        book.PublishedYear = fields.PublishedYear;
        book.Quantity = fields.Quantity;
        repository.Update(book);
        await repository.SaveChangesAsync();

        return ToDto(book, activeLoans);
    }

    public async Task DeleteAsync(string code)
    {
        var book = await FindAsync(code);

        // BR-04: không xoá sách còn phiếu chưa trả.
        if (await repository.CountActiveLoansAsync(book.Id) > 0)
        {
            throw new BusinessException(ErrorCodes.BookHasActiveLoans);
        }

        // Xoá mềm để phiếu cũ vẫn giữ thông tin sách (FR-009).
        book.IsDeleted = true;
        repository.Update(book);
        await repository.SaveChangesAsync();
    }

    private async Task<Book> FindAsync(string code) =>
        await repository.GetByCodeAsync(code) ?? throw new BusinessException(ErrorCodes.BookNotFound);

    private static string ValidateCode(string? value)
    {
        var code = Required(value, "code", "mã sách");
        if (!CodePattern().IsMatch(code))
        {
            throw new BusinessException(ErrorCodes.BookCodeInvalid, "code");
        }

        return code;
    }

    // Thứ tự trường theo form: title → author → category → publishedYear → quantity (dd/book.md §2).
    private (string Title, string Author, string Category, int? PublishedYear, int Quantity) ValidateFields(
        string? title, string? author, string? category, JsonElement? publishedYear, int? quantity)
    {
        var validTitle = Text(title, "title", "tên sách", "Tên sách", TitleMaxLength);
        var validAuthor = Text(author, "author", "tác giả", "Tác giả", AuthorMaxLength);
        var validCategory = Text(category, "category", "thể loại", "Thể loại", CategoryMaxLength);
        var validYear = PublishedYear(publishedYear);

        if (quantity is null)
        {
            throw new BusinessException(ErrorCodes.ValidationRequired, "quantity", Args("field", "số lượng"));
        }

        if (quantity < QuantityMin || quantity > QuantityMax)
        {
            throw new BusinessException(ErrorCodes.BookQuantityInvalid, "quantity");
        }

        return (validTitle, validAuthor, validCategory, validYear, quantity.Value);
    }

    // FR-033: không bắt buộc; nếu có thì là số nguyên 1900..năm hiện tại. Mọi giá trị sai dùng chung một mã lỗi (OQ-11).
    private int? PublishedYear(JsonElement? value)
    {
        var currentYear = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime).Year;
        int? year = value switch
        {
            null => null,
            { ValueKind: JsonValueKind.Null or JsonValueKind.Undefined } => null,
            { ValueKind: JsonValueKind.Number } number => number.TryGetInt32(out var n) ? n : Invalid(),
            { ValueKind: JsonValueKind.String } text => ParseYearText(text.GetString()),
            _ => Invalid(),
        };

        if (year is < PublishedYearMin || year > currentYear)
        {
            Invalid();
        }

        return year;

        int? ParseYearText(string? raw)
        {
            var trimmed = raw?.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return null;
            }

            return DigitsPattern().IsMatch(trimmed) && int.TryParse(trimmed, out var n) ? n : Invalid();
        }

        int Invalid() => throw new BusinessException(
            ErrorCodes.BookPublishedYearInvalid, "publishedYear", Args("n", currentYear));
    }

    // FR-034: phân biệt hoa thường như status của phiếu (dd/book.md §3.1).
    private static BookSort ParseSort(string? sort) => sort switch
    {
        null or "" => BookSort.Code,
        "year_asc" => BookSort.YearAsc,
        "year_desc" => BookSort.YearDesc,
        _ => throw new BusinessException(ErrorCodes.InvalidRequest),
    };

    private static string Text(string? value, string field, string label, string labelCapitalized, int maxLength)
    {
        var text = Required(value, field, label);
        if (text.Length > maxLength)
        {
            throw new BusinessException(
                ErrorCodes.ValidationMaxLength,
                field,
                new Dictionary<string, object?> { ["field"] = labelCapitalized, ["n"] = maxLength });
        }

        return text;
    }

    private static string Required(string? value, string field, string label)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            throw new BusinessException(ErrorCodes.ValidationRequired, field, Args("field", label));
        }

        return text;
    }

    private static Dictionary<string, object?> Args(string name, object? value) => new() { [name] = value };

    private static BookDto ToDto(Book book, int activeLoans) => new()
    {
        Code = book.Code,
        Title = book.Title,
        Author = book.Author,
        Category = book.Category,
        PublishedYear = book.PublishedYear,
        Quantity = book.Quantity,
        Available = book.Quantity - activeLoans,
    };

    // ^B\d{4}$ (§4); [0-9] vì \d của .NET khớp cả chữ số Unicode khác.
    [GeneratedRegex("^B[0-9]{4}$")]
    private static partial Regex CodePattern();

    [GeneratedRegex("^[0-9]+$")]
    private static partial Regex DigitsPattern();
}
