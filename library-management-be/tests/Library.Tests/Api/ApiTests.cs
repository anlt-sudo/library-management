using System.Net;
using System.Text;
using System.Text.Json;
using Library.Api.Errors;
using Library.Tests.TestSupport;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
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
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Library"] = postgres.ConnectionString,
                }));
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

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync());
}
