using Library.Api.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Library.Tests.TestSupport;

// Controller chỉ có trong test, để kiểm tra xử lý lỗi khi Phase 2 chưa có API nghiệp vụ.
[ApiController]
[Route("api/probe")]
public class ProbeController : ControllerBase
{
    public class EchoRequest
    {
        public int Count { get; set; }
    }

    [HttpPost("echo")]
    public IActionResult Echo(EchoRequest request) => Ok(request);

    [HttpGet("business")]
    public IActionResult Business() => throw new BusinessException(ErrorCodes.BookNotFound, field: "code");

    [HttpGet("business-with-args")]
    public IActionResult BusinessWithArgs() =>
        throw new BusinessException(
            ErrorCodes.BookQuantityBelowOnLoan,
            field: "quantity",
            args: new Dictionary<string, object?> { ["n"] = 2 });

    [HttpGet("boom")]
    public IActionResult Boom() => throw new InvalidOperationException("chi tiết nội bộ không được lộ");
}
