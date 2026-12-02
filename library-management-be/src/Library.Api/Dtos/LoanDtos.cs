using System.Text.Json.Serialization;
using Library.Api.Domain;
using Library.Api.Dtos.Common;

namespace Library.Api.Dtos;

public class LoanDto : BaseDto
{
    public string MemberCode { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public string BookCode { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public DateOnly LoanDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }

    // Tính theo FR-027 với "hôm nay"; ra JSON dạng chuỗi Borrowing | Overdue | Returned (architecture.md §5.1).
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public LoanStatus Status { get; set; }
}

// Mã nullable để service trả VALIDATION_REQUIRED (dd/loan.md §1.2). LoanDate null = hôm nay (FR-017).
public class CreateLoanRequest
{
    public string? MemberCode { get; set; }
    public string? BookCode { get; set; }
    public DateOnly? LoanDate { get; set; }
}

// ReturnDate null = hôm nay (FR-024).
public class ReturnLoanRequest
{
    public DateOnly? ReturnDate { get; set; }
}
