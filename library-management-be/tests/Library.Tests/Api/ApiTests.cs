using System.Net;
using System.Text;
using System.Text.Json;
using Library.Api.Errors;
using Library.Tests.TestSupport;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Tests.Api;

[Collection(PostgresCollection.Name)]
public class ApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiTests(PostgresFixture postgres)
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            // UseSetting, không dùng ConfigureAppConfiguration: Program.cs đọc chuỗi kết nối trước builder.Build(),
            // lúc đó cấu hình thêm bằng ConfigureAppConfiguration chưa có hiệu lực nên test sẽ ghi vào DB dev.
            builder.UseSetting("ConnectionStrings:Library", postgres.ConnectionString);
            builder.ConfigureTestServices(services =>
                services.AddControllers().AddApplicationPart(typeof(ProbeController).Assembly));
        });
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Health_returns_ok_in_api_response_shape()
    {
        var response = await _factory.CreateClient().GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("ok", json.RootElement.GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("error").ValueKind);
    }

    [Fact]
    public async Task FR030_business_error_returns_api_response_with_code_message_and_field()
    {
        var response = await _factory.CreateClient().GetAsync("/api/probe/business");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("data").ValueKind);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.BookNotFound, error.GetProperty("code").GetString());
        Assert.Equal("Không tìm thấy sách.", error.GetProperty("message").GetString());
        Assert.Equal("code", error.GetProperty("field").GetString());
    }

    [Fact]
    public async Task FR030_business_error_message_fills_placeholders()
    {
        var withArgs = await _factory.CreateClient().GetAsync("/api/probe/business-with-args");

        Assert.Equal(HttpStatusCode.Conflict, withArgs.StatusCode);
        using var json = await ReadJsonAsync(withArgs);
        Assert.Equal(
            "Số lượng không được nhỏ hơn số cuốn đang cho mượn (2).",
            json.RootElement.GetProperty("error").GetProperty("message").GetString());
    }

    [Fact]
    public async Task FR030_invalid_json_type_returns_INVALID_REQUEST()
    {
        var content = new StringContent("""{"count":"không phải số"}""", Encoding.UTF8, "application/json");

        var response = await _factory.CreateClient().PostAsync("/api/probe/echo", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.InvalidRequest, error.GetProperty("code").GetString());
        Assert.Equal("Dữ liệu gửi lên không hợp lệ.", error.GetProperty("message").GetString());
    }

    [Fact]
    public async Task FR030_unexpected_exception_returns_INTERNAL_ERROR_without_leaking_details()
    {
        var response = await _factory.CreateClient().GetAsync("/api/probe/boom");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("chi tiết nội bộ", body);
        Assert.DoesNotContain("InvalidOperationException", body);
        using var json = JsonDocument.Parse(body);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.InternalError, error.GetProperty("code").GetString());
        Assert.Equal("Hệ thống gặp lỗi, vui lòng thử lại.", error.GetProperty("message").GetString());
    }

    [Fact]
    public void FR030_every_error_code_has_a_message_and_an_http_status()
    {
        var codes = typeof(ErrorCodes).GetFields()
            .Where(f => f.IsLiteral)
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToList();

        Assert.Equal(26, codes.Count);
        Assert.Equal(codes.Order(), ErrorMessages.Codes.Order());
        foreach (var code in codes)
        {
            Assert.InRange(ErrorHandlingMiddleware.StatusFor(code), 400, 599);
        }
    }

    // ---- Sách (T057). Mọi test API dùng chung một database nên mỗi test dùng mã riêng B09xx. ----

    [Fact]
    public async Task Books_post_returns_201_with_api_response()
    {
        var response = await _factory.CreateClient().PostAsync("/api/books", BookBody("B0901"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        var data = json.RootElement.GetProperty("data");
        Assert.Equal("B0901", data.GetProperty("code").GetString());
        Assert.Equal(2, data.GetProperty("available").GetInt32());
    }

    [Fact]
    public async Task Books_get_unknown_returns_404_book_not_found()
    {
        var response = await _factory.CreateClient().GetAsync("/api/books/B0999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.Equal(ErrorCodes.BookNotFound, json.RootElement.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task Books_post_duplicate_returns_409()
    {
        var client = _factory.CreateClient();
        await client.PostAsync("/api/books", BookBody("B0902"));

        var response = await client.PostAsync("/api/books", BookBody("B0902"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.BookCodeDuplicate, error.GetProperty("code").GetString());
        Assert.Equal("code", error.GetProperty("field").GetString());
    }

    [Fact]
    public async Task Books_post_invalid_returns_400_with_field()
    {
        var response = await _factory.CreateClient().PostAsync("/api/books", BookBody("B0903", title: " "));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.ValidationRequired, error.GetProperty("code").GetString());
        Assert.Equal("title", error.GetProperty("field").GetString());
        Assert.Equal("Vui lòng nhập tên sách.", error.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Books_put_and_delete_return_200()
    {
        var client = _factory.CreateClient();
        await client.PostAsync("/api/books", BookBody("B0904"));

        var put = await client.PutAsync("/api/books/B0904", BookBody("B0000", title: "Tên mới", quantity: 7));
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        using (var json = await ReadJsonAsync(put))
        {
            var data = json.RootElement.GetProperty("data");
            Assert.Equal("B0904", data.GetProperty("code").GetString());
            Assert.Equal("Tên mới", data.GetProperty("title").GetString());
            Assert.Equal(7, data.GetProperty("quantity").GetInt32());
        }

        var delete = await client.DeleteAsync("/api/books/B0904");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        using (var json = await ReadJsonAsync(delete))
        {
            Assert.True(json.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("data").ValueKind);
        }

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/books/B0904")).StatusCode);
    }

    [Fact]
    public async Task Books_list_next_code_and_categories_return_200()
    {
        var client = _factory.CreateClient();

        var nextCode = await client.GetAsync("/api/books/next-code");
        Assert.Equal(HttpStatusCode.OK, nextCode.StatusCode);
        using (var json = await ReadJsonAsync(nextCode))
        {
            Assert.Matches("^B[0-9]{4}$", json.RootElement.GetProperty("data").GetProperty("code").GetString());
        }

        var categories = await client.GetAsync("/api/books/categories");
        Assert.Equal(HttpStatusCode.OK, categories.StatusCode);
        using (var json = await ReadJsonAsync(categories))
        {
            Assert.Equal(JsonValueKind.Array, json.RootElement.GetProperty("data").ValueKind);
        }

        var list = await client.GetAsync("/api/books?search=t%C3%B4%20ho%C3%A0i");
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        using (var json = await ReadJsonAsync(list))
        {
            Assert.Equal(JsonValueKind.Array, json.RootElement.GetProperty("data").ValueKind);
        }
    }

    [Fact]
    public async Task Books_post_quantity_with_wrong_json_type_returns_INVALID_REQUEST()
    {
        var content = new StringContent(
            """{"code":"B0905","title":"A","author":"B","category":"C","quantity":1.5}""",
            Encoding.UTF8,
            "application/json");

        var response = await _factory.CreateClient().PostAsync("/api/books", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.Equal(ErrorCodes.InvalidRequest, json.RootElement.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task Books_post_invalid_year_returns_400_with_field()
    {
        var content = new StringContent(
            """{"code":"B0906","title":"A","author":"B","category":"C","publishedYear":"abc","quantity":1}""",
            Encoding.UTF8,
            "application/json");

        var response = await _factory.CreateClient().PostAsync("/api/books", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.BookPublishedYearInvalid, error.GetProperty("code").GetString());
        Assert.Equal("publishedYear", error.GetProperty("field").GetString());
    }

    [Fact]
    public async Task Books_get_with_sort_returns_ordered()
    {
        var client = _factory.CreateClient();
        var withYear = new StringContent(
            """{"code":"B0907","title":"A","author":"B","category":"C","publishedYear":1901,"quantity":1}""",
            Encoding.UTF8,
            "application/json");
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsync("/api/books", withYear)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsync("/api/books", BookBody("B0908"))).StatusCode);

        var response = await client.GetAsync("/api/books?sort=year_asc");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using (var json = await ReadJsonAsync(response))
        {
            // DB dùng chung giữa các test API nên chỉ kiểm tính chất: năm không giảm, sách không có năm ở cuối.
            var years = json.RootElement.GetProperty("data").EnumerateArray()
                .Select(b => b.GetProperty("publishedYear"))
                .Select(y => y.ValueKind == JsonValueKind.Null ? (int?)null : y.GetInt32())
                .ToList();
            var withYears = years.TakeWhile(y => y is not null).ToList();
            Assert.Contains(1901, withYears);
            Assert.Equal(withYears.Order(), withYears);
            Assert.All(years.Skip(withYears.Count), y => Assert.Null(y));
            Assert.Contains((int?)null, years);
        }

        var unknown = await client.GetAsync("/api/books?sort=abc");
        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
        using var error = await ReadJsonAsync(unknown);
        Assert.Equal(ErrorCodes.InvalidRequest, error.RootElement.GetProperty("error").GetProperty("code").GetString());
    }

    // ---- Thành viên (T076). Mã M09xx và email riêng cho từng test để không đụng seed và nhau. ----

    [Fact]
    public async Task Members_post_returns_201_with_api_response()
    {
        var response = await _factory.CreateClient().PostAsync("/api/members", MemberBody("M0901", "m0901@example.com"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        var data = json.RootElement.GetProperty("data");
        Assert.Equal("M0901", data.GetProperty("code").GetString());
        Assert.Matches("^[0-9]{4}-[0-9]{2}-[0-9]{2}$", data.GetProperty("registeredDate").GetString());
        Assert.Equal(0, data.GetProperty("activeLoanCount").GetInt32());
    }

    [Fact]
    public async Task Members_get_unknown_returns_404_member_not_found()
    {
        var response = await _factory.CreateClient().GetAsync("/api/members/M0999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.Equal(ErrorCodes.MemberNotFound, json.RootElement.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task Members_post_duplicate_email_returns_409()
    {
        var client = _factory.CreateClient();
        await client.PostAsync("/api/members", MemberBody("M0902", "m0902@example.com"));

        var response = await client.PostAsync("/api/members", MemberBody("M0903", "M0902@Example.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.MemberEmailDuplicate, error.GetProperty("code").GetString());
        Assert.Equal("email", error.GetProperty("field").GetString());
    }

    [Fact]
    public async Task Members_post_invalid_email_returns_400_with_field()
    {
        var response = await _factory.CreateClient().PostAsync("/api/members", MemberBody("M0904", "khong-phai-email"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.MemberEmailInvalid, error.GetProperty("code").GetString());
        Assert.Equal("email", error.GetProperty("field").GetString());
        Assert.Equal("Email không đúng định dạng.", error.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Members_put_and_delete_return_200()
    {
        var client = _factory.CreateClient();
        await client.PostAsync("/api/members", MemberBody("M0905", "m0905@example.com"));

        var put = await client.PutAsync(
            "/api/members/M0905", MemberBody("M0000", "m0905.moi@example.com", fullName: "Tên mới"));
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        using (var json = await ReadJsonAsync(put))
        {
            var data = json.RootElement.GetProperty("data");
            Assert.Equal("M0905", data.GetProperty("code").GetString());
            Assert.Equal("Tên mới", data.GetProperty("fullName").GetString());
            Assert.Equal("m0905.moi@example.com", data.GetProperty("email").GetString());
        }

        var delete = await client.DeleteAsync("/api/members/M0905");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        using (var json = await ReadJsonAsync(delete))
        {
            Assert.True(json.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("data").ValueKind);
        }

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/members/M0905")).StatusCode);
    }

    [Fact]
    public async Task Members_list_and_next_code_return_200()
    {
        var client = _factory.CreateClient();

        var nextCode = await client.GetAsync("/api/members/next-code");
        Assert.Equal(HttpStatusCode.OK, nextCode.StatusCode);
        using (var json = await ReadJsonAsync(nextCode))
        {
            Assert.Matches("^M[0-9]{4}$", json.RootElement.GetProperty("data").GetProperty("code").GetString());
        }

        var list = await client.GetAsync("/api/members?search=v%C4%83n%20an");
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        using (var json = await ReadJsonAsync(list))
        {
            Assert.Equal(JsonValueKind.Array, json.RootElement.GetProperty("data").ValueKind);
        }
    }

    // ---- Phiếu mượn (T097). Mỗi test tự tạo thành viên M095x và sách B095x để không phụ thuộc seed. ----

    [Fact]
    public async Task Loans_post_returns_201_with_due_date_and_string_status()
    {
        var client = _factory.CreateClient();
        await CreateMemberAndBookAsync(client, "0951");
        var loanDate = DateOnly.FromDateTime(DateTime.Today).AddDays(-1);

        var response = await client.PostAsync("/api/loans", LoanBody("M0951", "B0951", loanDate.ToString("yyyy-MM-dd")));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        var data = json.RootElement.GetProperty("data");
        Assert.Matches("^L[0-9]{4}$", data.GetProperty("code").GetString());
        Assert.Equal("M0951", data.GetProperty("memberCode").GetString());
        Assert.Equal("B0951", data.GetProperty("bookCode").GetString());
        Assert.Equal(loanDate.ToString("yyyy-MM-dd"), data.GetProperty("loanDate").GetString());
        Assert.Equal(loanDate.AddDays(14).ToString("yyyy-MM-dd"), data.GetProperty("dueDate").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("returnDate").ValueKind);
        Assert.Equal("Borrowing", data.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Loans_post_unknown_member_returns_404_with_field()
    {
        var response = await _factory.CreateClient().PostAsync("/api/loans", LoanBody("M0999", "B0001"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.MemberNotFound, error.GetProperty("code").GetString());
        Assert.Equal("memberCode", error.GetProperty("field").GetString());
    }

    [Fact]
    public async Task Loans_post_future_date_returns_400_with_field()
    {
        var client = _factory.CreateClient();
        await CreateMemberAndBookAsync(client, "0952");
        var tomorrow = DateOnly.FromDateTime(DateTime.Today).AddDays(1).ToString("yyyy-MM-dd");

        var response = await client.PostAsync("/api/loans", LoanBody("M0952", "B0952", tomorrow));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.LoanDateInFuture, error.GetProperty("code").GetString());
        Assert.Equal("loanDate", error.GetProperty("field").GetString());
    }

    [Fact]
    public async Task Loans_post_fourth_loan_returns_409_limit_reached()
    {
        var client = _factory.CreateClient();
        await CreateMemberAndBookAsync(client, "0953");
        for (var i = 0; i < 3; i++)
        {
            Assert.Equal(HttpStatusCode.Created, (await client.PostAsync("/api/loans", LoanBody("M0953", "B0953"))).StatusCode);
        }

        var response = await client.PostAsync("/api/loans", LoanBody("M0953", "B0953"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(ErrorCodes.LoanLimitReached, error.GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.Null, error.GetProperty("field").ValueKind);
    }

    [Fact]
    public async Task Loans_post_invalid_date_returns_400_invalid_request()
    {
        var response = await _factory.CreateClient().PostAsync("/api/loans", LoanBody("M0001", "B0001", "02/12/2026"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.Equal(ErrorCodes.InvalidRequest, json.RootElement.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task Loans_return_without_body_returns_200_then_409()
    {
        var client = _factory.CreateClient();
        await CreateMemberAndBookAsync(client, "0954");
        string code;
        using (var created = await ReadJsonAsync(await client.PostAsync("/api/loans", LoanBody("M0954", "B0954"))))
        {
            code = created.RootElement.GetProperty("data").GetProperty("code").GetString()!;
        }

        var first = await client.PostAsync($"/api/loans/{code}/return", null);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        using (var json = await ReadJsonAsync(first))
        {
            var data = json.RootElement.GetProperty("data");
            Assert.Equal("Returned", data.GetProperty("status").GetString());
            Assert.Equal(DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd"), data.GetProperty("returnDate").GetString());
        }

        var second = await client.PostAsync($"/api/loans/{code}/return", null);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        using (var json = await ReadJsonAsync(second))
        {
            Assert.Equal(ErrorCodes.LoanAlreadyReturned, json.RootElement.GetProperty("error").GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task Loans_return_unknown_returns_404()
    {
        var response = await _factory.CreateClient().PostAsync(
            "/api/loans/L9999/return", new StringContent("{}", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        Assert.Equal(ErrorCodes.LoanNotFound, json.RootElement.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task Loans_get_returns_200_list()
    {
        var client = _factory.CreateClient();
        await CreateMemberAndBookAsync(client, "0955");
        await client.PostAsync("/api/loans", LoanBody("M0955", "B0955"));

        var response = await client.GetAsync("/api/loans");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = await ReadJsonAsync(response);
        var data = json.RootElement.GetProperty("data");
        Assert.Equal(JsonValueKind.Array, data.ValueKind);
        Assert.Contains(data.EnumerateArray(), l => l.GetProperty("memberCode").GetString() == "M0955");
    }

    private static async Task CreateMemberAndBookAsync(HttpClient client, string number)
    {
        var member = await client.PostAsync("/api/members", MemberBody($"M{number}", $"m{number}@example.com"));
        var book = await client.PostAsync("/api/books", BookBody($"B{number}", quantity: 5));
        Assert.Equal(HttpStatusCode.Created, member.StatusCode);
        Assert.Equal(HttpStatusCode.Created, book.StatusCode);
    }

    private static StringContent LoanBody(string memberCode, string bookCode, string? loanDate = null) =>
        new(JsonSerializer.Serialize(new { memberCode, bookCode, loanDate }), Encoding.UTF8, "application/json");

    private static StringContent MemberBody(string code, string email, string fullName = "Nguyễn Văn An") =>
        new(JsonSerializer.Serialize(new { code, fullName, email }), Encoding.UTF8, "application/json");

    private static StringContent BookBody(string code, string title = "Nhà giả kim", int quantity = 2) =>
        new(
            JsonSerializer.Serialize(new
            {
                code,
                title,
                author = "Paulo Coelho",
                category = "Văn học nước ngoài",
                quantity,
            }),
            Encoding.UTF8,
            "application/json");

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync());
}
