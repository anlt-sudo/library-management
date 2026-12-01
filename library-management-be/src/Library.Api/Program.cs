using Library.Api.Data;
using Library.Api.Dtos.Common;
using Library.Api.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Library")
    ?? throw new InvalidOperationException("Thiếu ConnectionStrings:Library.");

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
        // Model binding / JSON sai kiểu → INVALID_REQUEST theo dạng ApiResponse (FR-030).
        options.InvalidModelStateResponseFactory = _ =>
            new BadRequestObjectResult(ErrorHandlingMiddleware.InvalidRequest()));
builder.Services.AddDbContext<LibraryDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

// Chưa dùng migrations: tạo bảng nếu chưa có (architecture.md §2).
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<LibraryDbContext>().Database.EnsureCreated();
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.MapControllers();

app.Run();

// WebApplicationFactory<Program> cần lớp này công khai.
public partial class Program;
