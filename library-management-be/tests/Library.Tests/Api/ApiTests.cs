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

        Assert.Equal(25, codes.Count);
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
