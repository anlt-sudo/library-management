using System.Text.Json;
using Library.Api.Dtos.Common;

namespace Library.Api.Dtos;

public class BookDto : BaseDto
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int? PublishedYear { get; set; }
    public int Quantity { get; set; }

    // Quantity − số phiếu chưa trả của sách (FR-001); không lưu.
    public int Available { get; set; }
}

// Mọi trường nullable để service trả VALIDATION_REQUIRED thay vì model binding trả INVALID_REQUEST (dd/book.md §1.1).
public class CreateBookRequest
{
    public string? Code { get; set; }
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Category { get; set; }

    // Số hoặc chuỗi; service tự phân tích để mọi giá trị sai đều trả BOOK_PUBLISHED_YEAR_INVALID kèm field (dd/book.md §1.1).
    public JsonElement? PublishedYear { get; set; }

    public int? Quantity { get; set; }
}

// Không có Code: mã sách không sửa được (FR-006); "code" trong body bị bỏ qua.
public class UpdateBookRequest
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Category { get; set; }
    public JsonElement? PublishedYear { get; set; }
    public int? Quantity { get; set; }
}

public class NextCodeDto
{
    public string Code { get; set; } = string.Empty;
}
