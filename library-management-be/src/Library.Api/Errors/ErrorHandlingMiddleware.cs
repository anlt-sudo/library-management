using System.Text.Json;
using Library.Api.Dtos.Common;

namespace Library.Api.Errors;

public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    // HTTP status theo architecture.md §5.3.
    private static readonly Dictionary<string, int> StatusByCode = new()
    {
        [ErrorCodes.InvalidRequest] = StatusCodes.Status400BadRequest,
        [ErrorCodes.ValidationRequired] = StatusCodes.Status400BadRequest,
        [ErrorCodes.ValidationMaxLength] = StatusCodes.Status400BadRequest,
        [ErrorCodes.CodeExhausted] = StatusCodes.Status409Conflict,
        [ErrorCodes.InternalError] = StatusCodes.Status500InternalServerError,

        [ErrorCodes.BookNotFound] = StatusCodes.Status404NotFound,
        [ErrorCodes.BookCodeInvalid] = StatusCodes.Status400BadRequest,
        [ErrorCodes.BookCodeDuplicate] = StatusCodes.Status409Conflict,
        [ErrorCodes.BookPublishedYearInvalid] = StatusCodes.Status400BadRequest,
        [ErrorCodes.BookQuantityInvalid] = StatusCodes.Status400BadRequest,
        [ErrorCodes.BookQuantityBelowOnLoan] = StatusCodes.Status409Conflict,
        [ErrorCodes.BookHasActiveLoans] = StatusCodes.Status409Conflict,

        [ErrorCodes.MemberNotFound] = StatusCodes.Status404NotFound,
        [ErrorCodes.MemberCodeInvalid] = StatusCodes.Status400BadRequest,
        [ErrorCodes.MemberCodeDuplicate] = StatusCodes.Status409Conflict,
        [ErrorCodes.MemberEmailInvalid] = StatusCodes.Status400BadRequest,
        [ErrorCodes.MemberEmailDuplicate] = StatusCodes.Status409Conflict,
        [ErrorCodes.MemberHasActiveLoans] = StatusCodes.Status409Conflict,

        [ErrorCodes.LoanNotFound] = StatusCodes.Status404NotFound,
        [ErrorCodes.LoanDateInFuture] = StatusCodes.Status400BadRequest,
        [ErrorCodes.LoanLimitReached] = StatusCodes.Status409Conflict,
        [ErrorCodes.LoanMemberHasOverdue] = StatusCodes.Status409Conflict,
        [ErrorCodes.LoanBookUnavailable] = StatusCodes.Status409Conflict,
        [ErrorCodes.LoanAlreadyReturned] = StatusCodes.Status409Conflict,
        [ErrorCodes.ReturnDateBeforeLoanDate] = StatusCodes.Status400BadRequest,
        [ErrorCodes.ReturnDateInFuture] = StatusCodes.Status400BadRequest,
    };

    public static int StatusFor(string code) => StatusByCode[code];

    public static ApiResponse<object> InvalidRequest() =>
        ApiResponse<object>.Fail(new ApiError
        {
            Code = ErrorCodes.InvalidRequest,
            Message = ErrorMessages.Format(ErrorCodes.InvalidRequest),
        });

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BusinessException ex)
        {
            await WriteAsync(context, StatusFor(ex.Code), new ApiError
            {
                Code = ex.Code,
                Message = ex.Message,
                Field = ex.Field,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Lỗi không lường trước khi xử lý {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteAsync(context, StatusFor(ErrorCodes.InternalError), new ApiError
            {
                Code = ErrorCodes.InternalError,
                Message = ErrorMessages.Format(ErrorCodes.InternalError),
            });
        }
    }

    private static Task WriteAsync(HttpContext context, int status, ApiError error)
    {
        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json; charset=utf-8";
        return context.Response.WriteAsync(JsonSerializer.Serialize(ApiResponse<object>.Fail(error), JsonOptions));
    }
}
