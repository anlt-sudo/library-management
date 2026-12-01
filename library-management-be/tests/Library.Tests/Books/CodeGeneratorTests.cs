using Library.Api.Domain;
using Library.Api.Errors;
using Library.Api.Repositories;
using Library.Api.Services;
using Library.Tests.TestSupport;

namespace Library.Tests.Books;

[Collection(PostgresCollection.Name)]
public class CodeGeneratorTests(PostgresFixture postgres)
{
    private readonly CodeGenerator _generator = new();

    [Fact]
    public async Task FR004_first_code_is_B0001_when_no_book_exists()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();

        var code = await _generator.NextAsync(new BaseRepository<Book>(context), 'B', "sách");

        Assert.Equal("B0001", code);
    }

    [Fact]
    public async Task FR004_next_code_counts_soft_deleted_books()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.AddRange(
            NewBook("B0001"),
            NewBook("B0002", isDeleted: true));
        await context.SaveChangesAsync();

        var code = await _generator.NextAsync(new BaseRepository<Book>(context), 'B', "sách");

        Assert.Equal("B0003", code);
    }

    [Fact]
    public async Task FR012_next_member_code_uses_its_own_prefix()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B0007"));
        context.Members.Add(new Member
        {
            Code = "M0002",
            FullName = "Nguyễn Văn A",
            Email = "a@example.com",
            RegisteredDate = new DateOnly(2026, 12, 1),
            IsDeleted = true,
        });
        await context.SaveChangesAsync();

        var code = await _generator.NextAsync(new BaseRepository<Member>(context), 'M', "thành viên");

        Assert.Equal("M0003", code);
    }

    [Fact]
    public async Task FR004_code_exhausted_after_B9999()
    {
        await using var db = await TestDb.CreateAsync(postgres);
        await using var context = db.CreateContext();
        context.Books.Add(NewBook("B9999"));
        await context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            _generator.NextAsync(new BaseRepository<Book>(context), 'B', "sách"));

        Assert.Equal(ErrorCodes.CodeExhausted, error.Code);
        Assert.Equal("Đã hết mã khả dụng cho sách.", error.Message);
    }

    private static Book NewBook(string code, bool isDeleted = false) => new()
    {
        Code = code,
        Title = "Dế Mèn phiêu lưu ký",
        Author = "Tô Hoài",
        Category = "Thiếu nhi",
        Quantity = 3,
        IsDeleted = isDeleted,
    };
}
