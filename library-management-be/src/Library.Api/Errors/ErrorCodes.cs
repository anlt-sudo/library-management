namespace Library.Api.Errors;

public static class ErrorCodes
{
    public const string InvalidRequest = "INVALID_REQUEST";
    public const string ValidationRequired = "VALIDATION_REQUIRED";
    public const string ValidationMaxLength = "VALIDATION_MAX_LENGTH";
    public const string CodeExhausted = "CODE_EXHAUSTED";
    public const string InternalError = "INTERNAL_ERROR";

    public const string BookNotFound = "BOOK_NOT_FOUND";
    public const string BookCodeInvalid = "BOOK_CODE_INVALID";
    public const string BookCodeDuplicate = "BOOK_CODE_DUPLICATE";
    public const string BookPublishedYearInvalid = "BOOK_PUBLISHED_YEAR_INVALID";
    public const string BookQuantityInvalid = "BOOK_QUANTITY_INVALID";
    public const string BookQuantityBelowOnLoan = "BOOK_QUANTITY_BELOW_ON_LOAN";
    public const string BookHasActiveLoans = "BOOK_HAS_ACTIVE_LOANS";

    public const string MemberNotFound = "MEMBER_NOT_FOUND";
    public const string MemberCodeInvalid = "MEMBER_CODE_INVALID";
    public const string MemberCodeDuplicate = "MEMBER_CODE_DUPLICATE";
    public const string MemberEmailInvalid = "MEMBER_EMAIL_INVALID";
    public const string MemberEmailDuplicate = "MEMBER_EMAIL_DUPLICATE";
    public const string MemberHasActiveLoans = "MEMBER_HAS_ACTIVE_LOANS";

    public const string LoanNotFound = "LOAN_NOT_FOUND";
    public const string LoanDateInFuture = "LOAN_DATE_IN_FUTURE";
    public const string LoanLimitReached = "LOAN_LIMIT_REACHED";
    public const string LoanMemberHasOverdue = "LOAN_MEMBER_HAS_OVERDUE";
    public const string LoanBookUnavailable = "LOAN_BOOK_UNAVAILABLE";
    public const string LoanAlreadyReturned = "LOAN_ALREADY_RETURNED";
    public const string ReturnDateBeforeLoanDate = "RETURN_DATE_BEFORE_LOAN_DATE";
    public const string ReturnDateInFuture = "RETURN_DATE_IN_FUTURE";
}
