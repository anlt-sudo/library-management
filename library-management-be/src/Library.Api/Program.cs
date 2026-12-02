using Library.Api.Data;
using Library.Api.Dtos.Common;
using Library.Api.Errors;
using Library.Api.Repositories;
using Library.Api.Repositories.Interfaces;
using Library.Api.Services;
using Library.Api.Services.Interfaces;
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

builder.Services.AddScoped<CodeGenerator>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<ILoanService, LoanService>();

var app = builder.Build();

// Chưa dùng migrations: tạo bảng nếu chưa có, rồi seed dữ liệu mẫu (architecture.md §2, §7).
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    context.Database.EnsureCreated();
    SeedData.Seed(context, scope.ServiceProvider.GetRequiredService<TimeProvider>());
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.MapControllers();

app.Run();

// WebApplicationFactory<Program> cần lớp này công khai.
public partial class Program;
