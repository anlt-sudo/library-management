using Library.Api.Domain;
using Library.Api.Dtos;
using Library.Api.Errors;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services.Interfaces;

namespace Library.Api.Services;

// Luật phiếu mượn theo specs/dd/loan.md §3. Lập phiếu: bắt buộc → tồn tại → ngày → BR-03 → BR-01 → còn sách.
public class LoanService(
    ILoanRepository loanRepository,
    IMemberRepository memberRepository,
    IBookRepository bookRepository,
    CodeGenerator codeGenerator,
    TimeProvider timeProvider) : ILoanService
{
    // BR-01: tối đa 3 phiếu chưa trả mỗi thành viên.
    private const int MaxActiveLoans = 3;

    public async Task<IReadOnlyList<LoanDto>> ListAsync(string? status)
    {
        var today = Today();
        var loans = await loanRepository.ListAsync(ParseStatus(status), today);
        return loans.Select(l => ToDto(l, today)).ToList();
    }

    public async Task<LoanDto> CreateAsync(CreateLoanRequest request)
    {
        var today = Today();

        var memberCode = Required(request.MemberCode, "memberCode", "thành viên");
        var bookCode = Required(request.BookCode, "bookCode", "sách");

        var member = await memberRepository.GetByCodeAsync(memberCode)
            ?? throw new BusinessException(ErrorCodes.MemberNotFound, "memberCode");
        var book = await bookRepository.GetByCodeAsync(bookCode)
            ?? throw new BusinessException(ErrorCodes.BookNotFound, "bookCode");

        // FR-017, FR-018: mặc định hôm nay, không sau hôm nay. Lùi ngày đã quá hạn vẫn được (OQ-02).
        var loanDate = request.LoanDate ?? today;
        if (loanDate > today)
        {
            throw new BusinessException(ErrorCodes.LoanDateInFuture, "loanDate");
        }

        // BR-03 trước BR-01: phiếu quá hạn là việc thủ thư cần xử lý trước (dd/loan.md §3.2).
        if (await loanRepository.HasOverdueAsync(member.Id, today))
        {
            throw new BusinessException(ErrorCodes.LoanMemberHasOverdue);
        }

        if (await loanRepository.CountActiveByMemberAsync(member.Id) >= MaxActiveLoans)
        {
            throw new BusinessException(ErrorCodes.LoanLimitReached);
        }

        // FR-022; mượn thêm cuốn của cùng sách không bị chặn riêng (FR-023).
        if (book.Quantity - await bookRepository.CountActiveLoansAsync(book.Id) <= 0)
        {
            throw new BusinessException(
                ErrorCodes.LoanBookUnavailable, "bookCode", new Dictionary<string, object?> { ["title"] = book.Title });
        }

        var loan = new Loan
        {
            Code = await codeGenerator.NextAsync(loanRepository, 'L', "phiếu mượn"),
            MemberId = member.Id,
            Member = member,
            BookId = book.Id,
            Book = book,
            LoanDate = loanDate,
            DueDate = loanDate.AddDays(Loan.LoanPeriodDays),
        };
        await loanRepository.AddAsync(loan);
        await loanRepository.SaveChangesAsync();

        return ToDto(loan, today);
    }

    public async Task<LoanDto> ReturnAsync(string code, ReturnLoanRequest? request)
    {
        var today = Today();

        var loan = await loanRepository.GetByCodeAsync(code)
            ?? throw new BusinessException(ErrorCodes.LoanNotFound);

        // FR-025: đã trả thì không xét ngày trả nữa.
        if (loan.ReturnDate is not null)
        {
            throw new BusinessException(ErrorCodes.LoanAlreadyReturned);
        }

        // FR-024: mặc định hôm nay; LoanDate ≤ ngày trả ≤ hôm nay.
        var returnDate = request?.ReturnDate ?? today;
        if (returnDate < loan.LoanDate)
        {
            throw new BusinessException(ErrorCodes.ReturnDateBeforeLoanDate, "returnDate");
        }

        if (returnDate > today)
        {
            throw new BusinessException(ErrorCodes.ReturnDateInFuture, "returnDate");
        }

        loan.ReturnDate = returnDate;
        loanRepository.Update(loan);
        await loanRepository.SaveChangesAsync();

        return ToDto(loan, today);
    }

    // FR-028: rỗng = không lọc; chỉ nhận đúng tên trạng thái, phân biệt hoa thường, không nhận số (dd/loan.md §3.1).
    private static LoanStatus? ParseStatus(string? status)
    {
        if (string.IsNullOrEmpty(status))
        {
            return null;
        }

        return Enum.GetNames<LoanStatus>().Contains(status)
            ? Enum.Parse<LoanStatus>(status)
            : throw new BusinessException(ErrorCodes.InvalidRequest);
    }

    private DateOnly Today() => DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

    private static string Required(string? value, string field, string label)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            throw new BusinessException(
                ErrorCodes.ValidationRequired, field, new Dictionary<string, object?> { ["field"] = label });
        }

        return text;
    }

    private static LoanDto ToDto(Loan loan, DateOnly today) => new()
    {
        Code = loan.Code,
        MemberCode = loan.Member.Code,
        MemberName = loan.Member.FullName,
        BookCode = loan.Book.Code,
        BookTitle = loan.Book.Title,
        LoanDate = loan.LoanDate,
        DueDate = loan.DueDate,
        ReturnDate = loan.ReturnDate,
        Status = loan.StatusOn(today),
    };
}
