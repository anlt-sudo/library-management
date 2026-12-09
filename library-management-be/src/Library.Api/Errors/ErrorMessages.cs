namespace Library.Api.Errors;

// Thông báo tiếng Việt theo architecture.md §5.3. {tên} được thay bằng giá trị trong args.
public static class ErrorMessages
{
    private static readonly Dictionary<string, string> Templates = new()
    {
        [ErrorCodes.InvalidRequest] = "Dữ liệu gửi lên không hợp lệ.",
        [ErrorCodes.ValidationRequired] = "Vui lòng nhập {field}.",
        [ErrorCodes.ValidationMaxLength] = "{field} không được dài quá {n} ký tự.",
        [ErrorCodes.CodeExhausted] = "Đã hết mã khả dụng cho {kind}.",
        [ErrorCodes.InternalError] = "Hệ thống gặp lỗi, vui lòng thử lại.",

        [ErrorCodes.BookNotFound] = "Không tìm thấy sách.",
        [ErrorCodes.BookCodeInvalid] = "Mã sách phải gồm chữ B và 4 chữ số, ví dụ B0001.",
        [ErrorCodes.BookCodeDuplicate] = "Mã sách {code} đã được sử dụng.",
        [ErrorCodes.BookPublishedYearInvalid] = "Năm xuất bản phải là số nguyên từ 1900 đến {n}.",
        [ErrorCodes.BookQuantityInvalid] = "Số lượng phải là số nguyên từ 1 đến 9999.",
        [ErrorCodes.BookQuantityBelowOnLoan] = "Số lượng không được nhỏ hơn số cuốn đang cho mượn ({n}).",
        [ErrorCodes.BookHasActiveLoans] = "Không thể xoá sách vì còn phiếu mượn chưa trả.",

        [ErrorCodes.MemberNotFound] = "Không tìm thấy thành viên.",
        [ErrorCodes.MemberCodeInvalid] = "Mã thành viên phải gồm chữ M và 4 chữ số, ví dụ M0001.",
        [ErrorCodes.MemberCodeDuplicate] = "Mã thành viên {code} đã được sử dụng.",
        [ErrorCodes.MemberEmailInvalid] = "Email không đúng định dạng.",
        [ErrorCodes.MemberEmailDuplicate] = "Email {email} đã được thành viên khác sử dụng.",
        [ErrorCodes.MemberHasActiveLoans] = "Không thể xoá thành viên vì còn phiếu mượn chưa trả.",

        [ErrorCodes.LoanNotFound] = "Không tìm thấy phiếu mượn.",
        [ErrorCodes.LoanDateInFuture] = "Ngày mượn không được sau ngày hôm nay.",
        [ErrorCodes.LoanLimitReached] = "Thành viên đã mượn đủ 3 cuốn chưa trả, không thể mượn thêm.",
        [ErrorCodes.LoanMemberHasOverdue] = "Thành viên đang có sách quá hạn, không thể mượn thêm.",
        [ErrorCodes.LoanBookUnavailable] = "Sách {title} đã hết, không còn cuốn nào để cho mượn.",
        [ErrorCodes.LoanAlreadyReturned] = "Phiếu mượn này đã được trả.",
        [ErrorCodes.ReturnDateBeforeLoanDate] = "Ngày trả không được trước ngày mượn.",
        [ErrorCodes.ReturnDateInFuture] = "Ngày trả không được sau ngày hôm nay.",
    };

    public static IReadOnlyCollection<string> Codes => Templates.Keys;

    public static string Format(string code, IReadOnlyDictionary<string, object?>? args = null)
    {
        var message = Templates[code];
        if (args is null)
        {
            return message;
        }

        foreach (var (name, value) in args)
        {
            message = message.Replace("{" + name + "}", value?.ToString());
        }

        return message;
    }
}
